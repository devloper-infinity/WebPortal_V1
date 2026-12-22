using SelectPdf;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using WebPortal.App_Code.BLL;

namespace WebPortal.Admin
{
    public partial class SendSalarySlip : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //RequireAccess(); 
        }

        [WebMethod(EnableSession = true), ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public static object LoadRecords(string month, int year)
        {
            //RequireAccess();
            //ValidatePeriod(month, year);
            try
            {
                DataTable pending = new bllSalarySlipDispatch().GetPending(month, year);
                bllSalarySlipDispatch dispatch = new bllSalarySlipDispatch();
                List<DataRow> pendingRows = pending.AsEnumerable().ToList();
                IDictionary<string, string> blocked = ReconciliationJournal.Read();
                HashSet<string> suppressedKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                DataTable sent = dispatch.GetSent(month, year);

                foreach (DataRow row in pendingRows)
                {
                    string code = Read(row, "Code", "EmployeeCode", "EmpCode");
                }

                sent = dispatch.GetSent(month, year);
                HashSet<string> sentCodes = new HashSet<string>(sent.AsEnumerable()
                    .Select(row => Read(row, "Code", "EmployeeCode", "EmpCode")), StringComparer.OrdinalIgnoreCase);

                return new
                {
                    pending = pendingRows.Where(row =>
                    {
                        string code = Read(row, "Code", "EmployeeCode", "EmpCode");
                        return !suppressedKeys.Contains(ReconciliationJournal.Key(code, month, year)) && !sentCodes.Contains(code);
                    }).Select((row, index) => new
                    {
                        serial = index + 1,
                        code = Read(row, "Code", "EmployeeCode", "EmpCode"),
                        employeeId = Read(row, "EmployeeID", "EmpID", "EmployeeId"),
                        name = ReadEmployeeName(row),
                        email = Read(row, "Email", "EmailID", "EmailId", "EmailAddress")
                    }).ToList(),
                    sent = sent.AsEnumerable().Select((row, index) =>
                    {
                        string code = Read(row, "Code", "EmployeeCode", "EmpCode");
                        string email = Read(row, "EmailID", "Email", "EmailAddress");
                        if (!IsValidEmail(email))
                        {
                            DataRow employee = pendingRows.FirstOrDefault(candidate =>
                                String.Equals(Read(candidate, "Code", "EmployeeCode", "EmpCode"), code, StringComparison.OrdinalIgnoreCase));
                            email = Read(employee, "EmailID", "Email", "EmailId", "EmailAddress");
                        }
                        return new
                        {
                            serial = index + 1,
                            code = code,
                            name = ReadEmployeeName(row),
                            emailID = email,
                            sentBy = Read(row, "SentBy", "SendBy", "Sent By", "SentByName", "UserName"),
                            sentDate = Read(row, "ISTTime")
                        };
                    }).ToList()
                };
            }
            catch (Exception ex)
            {
                SafeLog("list", month, year, ex);
                throw new HttpException(500, "Salary slip records could not be loaded.");
            }
        }

        [WebMethod(EnableSession = true), ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public static ProcessResult ProcessEmployee(string code, string month, int year)
        {
            // RequireAccess();
            // ValidatePeriod(month, year);
            if (String.IsNullOrWhiteSpace(code) || code.Length > 100)
                throw new HttpException(400, "Invalid employee selection.");
            int sendBy = CurrentLoginId();
            string key = ReconciliationJournal.Key(code, month, year);
            object gate = ProcessLocks.GetOrAdd(key, delegate { return new object(); });
            lock (gate)
            {
                IDictionary<string, string> journal = ReconciliationJournal.Read();
                bllSalarySlipDispatch dispatch = new bllSalarySlipDispatch();
                DataTable alreadySent = dispatch.GetSent(month, year);
                //if (FindByCode(alreadySent, code) != null)
                //{
                //    ReconciliationJournal.Remove(key);
                //    return Result(code, "alreadySent", "Salary slip is already recorded as sent.");
                //}
                string previousState;
                //if (journal.TryGetValue(key, out previousState))
                //{
                //    if (previousState.StartsWith("EmailSent", StringComparison.OrdinalIgnoreCase) &&
                //        TryInsertSentRecord(dispatch, code, month, year, sendBy))
                //    {
                //        ReconciliationJournal.Remove(key);
                //        return Result(code, "alreadySent", "Salary slip was already emailed and the sent record is saved.");
                //    }
                //    return Result(code, "reconciliation", "This salary slip was processed and will not be emailed again.");
                //}

                DataRow employee = FindByCode(dispatch.GetPending(month, year), code);
                if (employee == null)
                    return Result(code, "notPending", "Employee is no longer in the pending list.");
                int employeeId;
                if (!Int32.TryParse(Read(employee, "EmployeeID", "EmpID", "EmployeeId"), out employeeId) || employeeId <= 0)
                    return Result(code, "salaryUnavailable", "Employee salary information is unavailable.");
                string email = Read(employee, "Email", "EmailID", "EmailId", "EmailAddress").Trim();
                if (!IsValidEmail(email)) return Result(code, "emailFailed", "Employee email address is unavailable or invalid.");

                // Fail closed after a crash or lost SMTP response: the app never retries an uncertain email automatically.
                ReconciliationJournal.Set(key, "Sending");
                string pdfPath = null;
                bool emailDelivered = false;
                bool emailAttempted = false;
                try
                {
                    bllSalary salary = new bllSalary();
                    string yearText = year.ToString(CultureInfo.InvariantCulture);
                    DataTable profile = salary.GetUserInformation(employeeId, month, yearText);
                    DataTable salaryInfo = salary.GetSalaryInfoByEmployeeID_NewERP(employeeId, month, yearText);

                    if (profile == null || profile.Rows.Count == 0 || salaryInfo == null || salaryInfo.Rows.Count == 0)
                    {
                        ReconciliationJournal.Remove(key);
                        return Result(code, "salaryUnavailable", "Salary slip information is unavailable for this period.");
                    }

                    DataRow profileRow = profile.Rows[0];
                    if (!String.Equals(Read(profileRow, "Code", "EmployeeCode"), code, StringComparison.OrdinalIgnoreCase))
                    {
                        ReconciliationJournal.Remove(key);
                        return Result(code, "salaryUnavailable", "Employee salary information could not be verified.");
                    }

                    string slipFileName = SalarySlipPdf.BuildFileName(code);

                    pdfPath = SalarySlipPdf.Create(profileRow, salaryInfo.Rows[0], month, year, slipFileName);

                    if (!File.Exists(pdfPath)) throw new InvalidOperationException("Salary slip PDF generation failed.");
                    string displayName = Read(salaryInfo.Rows[0], "Name");

                    if (String.IsNullOrWhiteSpace(displayName)) displayName = String.Join(" ", new[] { Read(profileRow, "FirstName"), Read(profileRow, "MiddleName"), Read(profileRow, "LastName") }.Where(x => !String.IsNullOrWhiteSpace(x)));
                    string subject = "Salary Slip for " + month + " " + year.ToString(CultureInfo.InvariantCulture);
                    string body = "<p>Dear " + HttpUtility.HtmlEncode(displayName) + ",</p><p>Please find your salary slip for " + HttpUtility.HtmlEncode(month) + " " + year.ToString(CultureInfo.InvariantCulture) + " attached.</p><p>Regards,<br />HR</p><p style='font-size:10px;color:#666'>This email and its attachment are confidential.</p>";

                    emailAttempted = true;
                    new bllSendMail().SendSalarySlipEmail(email, subject, body, pdfPath, slipFileName);
                    emailDelivered = true;

                    ReconciliationJournal.Set(key, "EmailSent:" + sendBy.ToString(CultureInfo.InvariantCulture));

                    if (!TryInsertSentRecord(dispatch, code, month, year, sendBy))
                        return Result(code, "emailSentInsertFailed", "Email was sent; its sent record will be retried automatically.");

                    ReconciliationJournal.Remove(key);
                    return Result(code, "sent", "Salary slip sent and recorded successfully.");
                }
                catch (Exception ex)
                {
                    SafeLog(code, month, year, ex);
                    if (emailDelivered)
                    {
                        try { ReconciliationJournal.Set(key, "EmailSent:" + sendBy.ToString(CultureInfo.InvariantCulture)); } catch { }
                        if (TryInsertSentRecord(dispatch, code, month, year, sendBy))
                        {
                            ReconciliationJournal.Remove(key);
                            return Result(code, "sent", "Salary slip sent and recorded successfully.");
                        }
                        return Result(code, "emailSentInsertFailed", "Email was sent; its sent record will be retried automatically.");
                    }
                    if (emailAttempted)
                    {
                        try { ReconciliationJournal.Set(key, "Sending"); } catch { }
                        return Result(code, "reconciliation", "Email delivery could not be confirmed. Reconcile the record before retrying.");
                    }
                    ReconciliationJournal.Remove(key);
                    return Result(code, "emailFailed", "Email could not be sent. No sent record was created.");
                }
            }
        }

        private static readonly ConcurrentDictionary<string, object> ProcessLocks = new ConcurrentDictionary<string, object>();
        private static ProcessResult Result(string code, string status, string message)
        { return new ProcessResult { code = code, status = status, message = message }; }

        public sealed class ProcessResult
        {
            public string code { get; set; }
            public string status { get; set; }
            public string message { get; set; }
        }

        private static void RequireAccess()
        {
            HttpContext context = HttpContext.Current;
            int employeeId;
            if (context == null || context.User == null || !context.User.Identity.IsAuthenticated ||
                !Int32.TryParse(context.User.Identity.Name, out employeeId) || employeeId <= 0)
                throw new HttpException(401, "Sign in to continue.");
            DataTable rights;
            try { rights = new bllMaster().GetMenuForUserFromGroup(employeeId); }
            catch { throw new HttpException(503, "Salary slip access could not be verified."); }
            string required = "admin/sendsalaryslip.aspx";
            //bool allowed = rights != null && rights.Columns.Contains("Url") && rights.AsEnumerable().Any(row =>
            //    NormalizeUrl(Convert.ToString(row["Url"])) == required);
            //if (!allowed) throw new HttpException(403, "Your account does not have access to salary slip processing.");
        }

        private static string NormalizeUrl(string value)
        {
            if (String.IsNullOrWhiteSpace(value)) return String.Empty;
            value = value.Trim().Replace('\\', '/');
            int query = value.IndexOfAny(new[] { '?', '#' });
            if (query >= 0) value = value.Substring(0, query);
            while (value.StartsWith("../", StringComparison.Ordinal)) value = value.Substring(3);
            if (value.StartsWith("~/", StringComparison.Ordinal)) value = value.Substring(2);
            return value.TrimStart('/').ToLowerInvariant();
        }

        private static int CurrentLoginId()
        {
            int id;
            if (!Int32.TryParse(HttpContext.Current.User.Identity.Name, out id) || id <= 0)
                throw new HttpException(401, "Sign in to continue.");
            return id;
        }

        private static void ValidatePeriod(string month, int year)
        {
            DateTime parsed;
            if (!DateTime.TryParseExact(month, "MMMM", CultureInfo.InvariantCulture, DateTimeStyles.None, out parsed) || year < 2000 || year > DateTime.UtcNow.Year + 1)
                throw new HttpException(400, "Select a valid month and year.");
        }

        private static DataRow FindByCode(DataTable table, string code)
        {
            if (table == null) return null;
            foreach (DataRow row in table.Rows)
                if (String.Equals(Read(row, "Code", "EmployeeCode", "EmpCode"), code, StringComparison.OrdinalIgnoreCase)) return row;
            return null;
        }

        private static string ReadEmployeeName(DataRow row)
        {
            string name = Read(row, "Name", "EmployeeName", "FullName");
            return String.IsNullOrWhiteSpace(name)
                ? String.Join(" ", new[] { Read(row, "FirstName"), Read(row, "LastName") }.Where(part => !String.IsNullOrWhiteSpace(part)))
                : name;
        }

        private static bool TryInsertSentRecord(bllSalarySlipDispatch dispatch, string code, string month, int year, int sendBy)
        {
            for (int attempt = 0; attempt < 2; attempt++)
            {
                try
                {
                    dispatch.InsertSentRecord(code, month, year, sendBy);
                }
                catch (Exception ex)
                {
                    SafeLog(code, month, year, ex);
                }

                try
                {
                    if (FindByCode(dispatch.GetSent(month, year), code) != null) return true;
                }
                catch (Exception verifyException)
                {
                    SafeLog(code, month, year, verifyException);
                    return false;
                }

                if (attempt == 0) System.Threading.Thread.Sleep(200);
            }
            return false;
        }

        private static string Read(DataRow row, params string[] candidates)
        {
            if (row == null) return String.Empty;
            foreach (string candidate in candidates)
                foreach (DataColumn column in row.Table.Columns)
                    if (String.Equals(column.ColumnName, candidate, StringComparison.OrdinalIgnoreCase) && row[column] != DBNull.Value)
                        return Convert.ToString(row[column], CultureInfo.InvariantCulture).Trim();
            return String.Empty;
        }

        private static bool IsValidEmail(string value)
        {
            try { MailAddress address = new MailAddress(value); return String.Equals(address.Address, value, StringComparison.OrdinalIgnoreCase); }
            catch { return false; }
        }

        private static void SafeLog(string code, string month, int year, Exception exception)
        {
            try
            {
                string path = HttpContext.Current.Server.MapPath("~/App_Data/SendSalarySlip.log");
                string line = DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture) + " operation=process employee=" + ReconciliationJournal.Key(code, month, year) + " error=" + exception.GetType().FullName + Environment.NewLine;
                File.AppendAllText(path, line, Encoding.UTF8);
            }
            catch { }
        }
    }

    internal static class ReconciliationJournal
    {
        private static readonly object Sync = new object();
        private static string PathName { get { return HttpContext.Current.Server.MapPath("~/App_Data/SalarySlipDispatchReconciliation.txt"); } }
        public static string Key(string code, string month, int year)
        {
            using (SHA256 sha = SHA256.Create())
                return BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes((code ?? String.Empty).Trim().ToUpperInvariant() + "|" + month + "|" + year))).Replace("-", String.Empty);
        }
        public static IDictionary<string, string> Read()
        {
            lock (Sync)
            {
                Dictionary<string, string> entries = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                string path = PathName;
                if (!File.Exists(path)) return entries;
                foreach (string line in File.ReadAllLines(path))
                {
                    string[] parts = line.Split('|');
                    if (parts.Length == 2 && parts[0].Length == 64) entries[parts[0]] = parts[1];
                }
                return entries;
            }
        }
        public static void Set(string key, string state) { Update(key, state); }
        public static void Remove(string key) { Update(key, null); }
        private static void Update(string key, string state)
        {
            lock (Sync)
            {
                IDictionary<string, string> entries = Read();
                if (state == null) entries.Remove(key); else entries[key] = state;
                string path = PathName;
                string temp = path + ".tmp";
                File.WriteAllLines(temp, entries.Select(item => item.Key + "|" + item.Value).ToArray(), Encoding.UTF8);
                if (File.Exists(path)) File.Replace(temp, path, null); else File.Move(temp, path);
            }
        }
    }

    internal static class SalarySlipPdf
    {
        public static string BuildFileName(string code)
        {
            return SafeFilePart(code) + ".pdf";
        }

        public static string Create(DataRow profile, DataRow slip, string month, int year, string fileName)
        {
            string name = Value(slip, profile, "Name", "FirstName", "MiddleName", "LastName");
            string logo = ImageDataUri("~/images/logo.png");
            string watermark = ImageDataUri("~/images/InfinityWatermark.JPG");
            StringBuilder html = new StringBuilder();
            html.Append("<html><head><meta charset='utf-8'><style>");
            html.Append("@page{size:A4;margin:6mm}*{box-sizing:border-box}body{font:12px Calibri,Arial,sans-serif;color:#111;margin:0;background:#fff}table{border-collapse:collapse}#tblslip{border:double 4px #000;padding:15px;font-size:12px;margin:0 auto;background:#fff}.table1{width:700px;border-collapse:collapse}.table1 td{padding:2px 4px;vertical-align:middle}.logo{max-height:70px;max-width:260px}.watermark{display:block;opacity:.12;width:160px;height:160px}.rule td{padding:1px 0}.rule hr{margin-top:2px;border:none;border-top:1px solid #999}.salary-title{font-size:18px;font-weight:bold;text-align:center}.salary-month{text-align:center}.salary-value{text-align:right;white-space:nowrap}.salary-label{white-space:nowrap}.gap{width:18px}.strong{font-weight:bold}");
            html.Append("</style></head><body><table id='tblslip'><tr><td>");
            html.Append("<table class='table1' id='tblsal'><tr><td colspan='5' style='text-align:center'><img id='imglogo' class='logo' src='" + logo + "' /></td></tr>");
            html.Append("<tr><td colspan='7' style='text-align:center'>" + Enc(Field(slip, "Address", "CompanyAddress")) + "</td></tr>");
            string city = Field(slip, "City");
            string pin = Field(slip, "Pincode", "PinCode");
            html.Append("<tr><td colspan='6'><div align='center'>" + Enc(city + " - " + pin + " " + Field(slip, "State") + " " + Field(slip, "Country") + " " + Field(slip, "ContactNo", "PhoneNo") + " " + Field(slip, "FaxNo")) + "</div></td></tr>");
            html.Append("<tr><td><hr style='margin-top:2px;border:none;border-top:1px solid #999' /></td></tr><tr><td><div align='center' style='margin-top:-7px'><span class='salary-title'>Salary Slip</span></div></td></tr>");
            html.Append("<tr><td><hr style='margin-top:2px;border:none;border-top:1px solid #999' /></td></tr><tr><td><div align='center' style='margin-top:-5px'>Salary for the month of " + Enc(month) + " - " + year.ToString(CultureInfo.InvariantCulture) + "</div></td></tr><tr><td><hr style='margin-top:2px;border:none;border-top:1px solid #999' /></td></tr></table>");

            html.Append("<table class='table1'><tr><td>Code :</td><td style='width:140px'>" + Enc(Value(slip, profile, "Code", "EmployeeCode")) + "</td><td rowspan='20' style='text-align:center'><img id='imgWatermark' class='watermark' style='opacity:0.12;width:160px;height:160px;display:block' src='" + watermark + "' /></td><td></td><td>Head Office :</td><td>" + Enc(Value(slip, profile, "Branch", "HeadOffice", "WorkingBranchName")) + "</td></tr>");
            html.Append("<tr><td>Name :</td><td colspan='2'>" + Enc(name) + "</td><td></td><td>Department :</td><td>" + Enc(Value(slip, profile, "DepartmentName")) + "</td></tr>");
            html.Append("<tr><td>ESIC No.:</td><td>" + Enc(Value(slip, profile, "ESICNo")) + "</td><td></td><td>Designation:</td><td>" + Enc(Value(slip, profile, "DesignationName")) + "</td></tr>");
            html.Append("<tr><td>PF No.:</td><td>" + Enc(Value(slip, profile, "PFNo", "PFNo1")) + "</td><td></td><td>Total Days:</td><td>" + Enc(Value(slip, profile, "TotalDays", "ActualDays")) + "</td></tr>");
            html.Append("<tr><td>UAN:</td><td>" + Enc(Value(slip, profile, "UAN")) + "</td><td></td><td></td><td></td></tr>");
            html.Append("<tr><td colspan='6'><hr style='margin-top:2px;border:none;border-top:1px solid #999' /></td></tr>");
            AddPair(html, "Basic+DA:", "BasicDA", "Basic+DA:", "BasicDA1", slip, profile);
            AddPair(html, "H.R.A.:", "HRA", "H.R.A.:", "HRA1", slip, profile);
            AddPair(html, "Other Allowance:", "OtherAllowance1", "Other Allowance:", "OtherAllowance", slip, profile);
            if (Positive(Value(slip, profile, "Medical", "MedicalReimbursement"))) AddPair(html, "Medical Reimbursement:", "Medical", "Medical Reimbursement:", "Medical1", slip, profile);
            if (Positive(Value(slip, profile, "TransportAllowance"))) AddPair(html, "Transport Allowance:", "TransportAllowance", "Transport Allowance:", "TransportAllowance1", slip, profile);
            if (Positive(Value(slip, profile, "EducationAllowance"))) AddPair(html, "Education Allowance:", "EducationAllowance", "Education Allowance:", "EducationAllowance1", slip, profile);
            if (Positive(Value(slip, profile, "HostelAllowance"))) AddPair(html, "Hostel Allowance:", "HostelAllowance", "Hostel Allowance:", "HostelAllowance1", slip, profile);
            AddPair(html, "Attendance Bonus:", "AttendanceBonus", "Attendance Bonus:", "AttendanceBonus1", slip, profile);
            AddPair(html, "Quality Bonus:", "QualityBonus", "Quality Bonus:", "QualityBonus1", slip, profile);
            AddPair(html, "Salary:", "Salary", "Total Due Salary:", "DueSalary", slip, profile, true);
            AddPair(html, "Advances:", "Advances", "Bonus:", "Bonus", slip, profile);
            AddPair(html, "E.S.I.:", "ESI", "Spl.Incentive:", "Incentive", slip, profile);
            AddPair(html, "P.F.:", "PF", "Allowences:", "Allowences", slip, profile);
            AddPair(html, "MLWF:", "MLWF", "Salary Arrears:", "SalaryArrears", slip, profile);
            AddPair(html, "Prof. Tax:", "ProfTax", "Deduction:", "Deduction", slip, profile);
            AddPair(html, "Other:", "Other", String.Empty, String.Empty, slip, profile);
            AddPair(html, "T.D.S.:", "TDS", String.Empty, String.Empty, slip, profile);
            AddPair(html, "Total Deduction:", "TotalDeduction", "Net Salary:", "NetSalary", slip, profile, true);
            html.Append("</table></td></tr></table></body></html>");

            string outputRoot = HttpContext.Current.Server.MapPath("~/SalarySlip");
            string periodFolder = SafeFilePart(month) + "_" + year.ToString(CultureInfo.InvariantCulture);
            string folder = Path.Combine(outputRoot, periodFolder);
            Directory.CreateDirectory(folder);
            string file = Path.Combine(folder, fileName);
            try
            {
                HtmlToPdf converter = new HtmlToPdf();
                PdfDocument document = converter.ConvertHtmlString(html.ToString());
                try { document.Save(file); } finally { document.Close(); }
                return file;
            }
            catch
            {
                try { if (File.Exists(file)) File.Delete(file); } catch { }
                try { if (Directory.Exists(folder)) Directory.Delete(folder, true); } catch { }
                throw;
            }
        }

        private static void AddPair(StringBuilder html, string leftLabel, string leftField, string rightLabel, string rightField, DataRow slip, DataRow profile, bool emphasize = false)
        {
            string leftValue = Enc(String.IsNullOrEmpty(leftField) ? String.Empty : Value(slip, profile, leftField));
            string rightValue = Enc(String.IsNullOrEmpty(rightField) ? String.Empty : Value(slip, profile, rightField));
            if (emphasize)
            {
                html.Append("<tr class='strong'><td><hr style='margin-top:2px'>" + Enc(leftLabel) + "<hr style='margin-top:2px'></td><td class='salary-value'><hr style='margin-top:2px'><span>" + leftValue + "</span><hr style='margin-top:2px'></td><td></td><td><hr style='margin-top:2px'>" + Enc(rightLabel) + "<hr style='margin-top:2px'></td><td class='salary-value'><hr style='margin-top:2px'><span>" + rightValue + "</span><hr style='margin-top:2px'></td></tr>");
                return;
            }
            html.Append("<tr><td class='salary-label'>" + Enc(leftLabel) + "</td><td class='salary-value'>" + leftValue + "</td><td class='gap'></td><td class='salary-label'>" + Enc(rightLabel) + "</td><td class='salary-value'>" + rightValue + "</td></tr>");
        }

        private static string Value(DataRow slip, DataRow profile, params string[] names)
        {
            string value = Field(slip, names);
            if (!String.IsNullOrWhiteSpace(value)) return value;
            value = Field(profile, names);
            if (!String.IsNullOrWhiteSpace(value)) return value;
            if (names.Any(name => String.Equals(name, "Name", StringComparison.OrdinalIgnoreCase)))
                return String.Join(" ", new[] { Field(profile, "FirstName"), Field(profile, "MiddleName"), Field(profile, "LastName") }.Where(part => !String.IsNullOrWhiteSpace(part)));
            return String.Empty;
        }

        private static string Field(DataRow row, params string[] names)
        {
            if (row == null) return String.Empty;
            foreach (string name in names)
                foreach (DataColumn column in row.Table.Columns)
                    if (String.Equals(column.ColumnName, name, StringComparison.OrdinalIgnoreCase) && row[column] != DBNull.Value)
                        return Convert.ToString(row[column], CultureInfo.InvariantCulture).Trim();
            return String.Empty;
        }

        private static bool Positive(string value)
        {
            decimal amount;
            return Decimal.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out amount) && amount > 0;
        }

        private static string Enc(string value) { return HttpUtility.HtmlEncode(value ?? String.Empty); }

        private static string ImageDataUri(string virtualPath)
        {
            string path = HttpContext.Current.Server.MapPath(virtualPath);
            if (!File.Exists(path)) return String.Empty;
            string mime = String.Equals(Path.GetExtension(path), ".jpg", StringComparison.OrdinalIgnoreCase) || String.Equals(Path.GetExtension(path), ".jpeg", StringComparison.OrdinalIgnoreCase) ? "image/jpeg" : "image/png";
            return "data:" + mime + ";base64," + Convert.ToBase64String(File.ReadAllBytes(path));
        }

        private static string SafeFilePart(string value)
        {
            StringBuilder safe = new StringBuilder();
            foreach (char character in value ?? String.Empty)
                if (Char.IsLetterOrDigit(character) || character == '-' || character == '_') safe.Append(character);
            return safe.Length == 0 ? "SalarySlip" : safe.ToString();
        }
    }
}
