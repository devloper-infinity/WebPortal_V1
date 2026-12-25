using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Services;
using System.Web.UI;
using WebPortal.App_Code.BLL;
using WebPortal.App_Code.DAL;
using WebPortal.IT;

namespace WebPortal.Admin
{
    public partial class CreditCardReconcillation2 : Page
    {
        private static readonly CultureInfo Culture = CultureInfo.InvariantCulture;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.HttpMethod == "POST" && Request.QueryString["action"] == "save")
            {
                Response.ContentType = "application/json";
                Response.Write(new JavaScriptSerializer().Serialize(Execute(Save)));
                Response.End();
            }
        }

        [WebMethod]
        public static object GetProductOptions(string billingDate)
        {
            return Execute(() =>
            {
                var master = new bllMaster();
                var domains = master.GetInvoiceDomains();
                if (domains == null) throw new InvalidOperationException("Unable to load product domains.");
                return new
                {
                    success = true,
                    headers = SelectableProducts(master, Date(billingDate, "Billing Date"))
                        .Select(row => Text(row, "SubHeader")).Distinct().ToArray(),
                    domains = domains.AsEnumerable().Select(row => Text(row, "DomainName"))
                        .Where(value => value.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(value => value).ToArray()
                };
            });
        }

        [WebMethod]
        public static object AddProduct(string header, bool createHeader, string domain, string subHeader, string product, string payTo, string paymentFreq,
            string costType, string effectiveFrom, string effectiveTo, string quantity, string unitCost, string chargeableAmount, string usage)
        {
            return Execute(() =>
            {
                header = RequiredProductText(header, createHeader ? "New Header" : "Header", 255);
                if (header.Equals("__add_new__", StringComparison.OrdinalIgnoreCase))
                    throw new ArgumentException("Enter or select a valid Header.");
                domain = RequiredProductText(domain, "Domain", 255);
                subHeader = (subHeader ?? "").Trim();
                if (subHeader.Length > 500) throw new ArgumentException("Enter a Sub-Header up to 500 characters.");
                product = RequiredProductText(product, "Product", 255);
                payTo = RequiredProductText(payTo, "Pay To", 100);
                if (paymentFreq != "OneTime" && paymentFreq != "Monthly" && paymentFreq != "Yearly")
                    throw new ArgumentException("Select a valid Payment Frequency.");
                if (costType != "Fixed" && costType != "Variable")
                    throw new ArgumentException("Select a valid Cost Type.");

                DateTime from = Date(effectiveFrom, "Effective From");
                DateTime? to = string.IsNullOrWhiteSpace(effectiveTo) ? (DateTime?)null : Date(effectiveTo, "Effective To");
                if (to.HasValue && to.Value < from)
                    throw new ArgumentException("Effective To must be on or after Effective From.");
                int user;
                if (!int.TryParse(HttpContext.Current.User.Identity.Name, out user) || user <= 0)
                    throw new ArgumentException("Sign in again to add a product.");

                var values = new Hashtable
                {
                    { "Header", header }, { "Domain", domain }, { "Product", product }, { "PayTo", payTo },
                    { "SubHeader1", subHeader.Length == 0 ? (object)DBNull.Value : subHeader },
                    { "Subscription", paymentFreq }, { "CostType", costType }, { "AddedBy", user },
                    { "EffectiveDate", from.ToString("yyyy-MM-dd", Culture) },
                    { "ContQuantity", Integer(quantity, "Contractual Quantity") },
                    { "ContPerUnitCost", Number(unitCost, "Contractual Per Unit Cost", false) },
                    { "ChargeableAmt", Number(chargeableAmount, "Chargeable Amount", false) },
                    { "ContractualUsage", Number(usage, "Contractual Usage", false).ToString(Culture) }
                };
                if (new bllMaster().SaveReconciliationProduct(values, createHeader, to) <= 0)
                    return new { success = false, message = "The product could not be added. Check whether it already exists." };
                return new { success = true, message = "Product added." };
            });
        }

        private static string RequiredProductText(string value, string label, int maximumLength)
        {
            value = (value ?? "").Trim();
            if (value.Length == 0 || value.Length > maximumLength)
                throw new ArgumentException("Enter " + label + " using up to " + maximumLength + " characters.");
            return value;
        }

        [WebMethod]
        public static object GetOptions(string billingDate)
        {
            return Execute(() =>
            {
                DateTime date = Date(billingDate, "Billing Date");
                var master = new bllMaster();
                var products = new DataTable();
                var savedInvoices = new System.Collections.Generic.Dictionary<int, object>();
                using (var db = new SqlConnection(SQLHelper.ConnectionString))
                {
                    db.Open();
                    // Product availability is independent of the requested statement period.
                    using (var cmd = new SqlCommand(@"SELECT H.HeaderID, H.SubHeader, H.SubHeader1, H.DomainName, H.Product,
H.PayTo, H.Subscription, H.CostType, H.ContractualQuantity, H.PerUnit,
P.InvoiceAmount AS PrevMonthContCost, P.Quantity AS PrevMonthQuantity
FROM dbo.CCInvoiceHeaders H
OUTER APPLY (
    SELECT TOP (1) COALESCE(CONVERT(nvarchar(100), TotalInvoiceAmount), InvoiceAmount) AS InvoiceAmount, Quantity
    FROM dbo.CCInvoiceMonthlyData
    WHERE HeaderID=H.HeaderID AND [Month]=@PreviousMonth AND [Year]=@PreviousYear ORDER BY DataID DESC
) P
WHERE NULLIF(LTRIM(RTRIM(H.SubHeader)), '') IS NOT NULL
  AND NULLIF(LTRIM(RTRIM(H.DomainName)), '') IS NOT NULL
  AND NULLIF(LTRIM(RTRIM(H.Product)), '') IS NOT NULL
ORDER BY H.SubHeader, H.DomainName, H.Product, H.HeaderID;", db))
                    {
                        DateTime previous = new DateTime(date.Year, date.Month, 1).AddMonths(-1);
                        cmd.Parameters.Add("@PreviousMonth", SqlDbType.NVarChar, 100).Value = previous.ToString("MMMM", Culture);
                        cmd.Parameters.Add("@PreviousYear", SqlDbType.NVarChar, 100).Value = previous.ToString("yyyy", Culture);
                        using (var reader = cmd.ExecuteReader()) products.Load(reader);
                    }

                    using (var cmd = new SqlCommand(@"SELECT HeaderID, InvoiceHeader, ContractRate, TaxPerc, TaxAmount,
TotalInvoiceAmount, CollectiveInvoiceAmount, InvoiceAmount, InvoiceNo, CreditCard, BillingDate, Quantity, Utilization, Remark,
CAST(CASE WHEN NULLIF(LTRIM(RTRIM(Attachment)), '') IS NULL THEN 0 ELSE 1 END AS bit) AS HasAttachment
FROM dbo.CCInvoiceMonthlyData WHERE [Month]=@Month AND [Year]=@Year ORDER BY DataID DESC;", db))
                    {
                        cmd.Parameters.Add("@Month", SqlDbType.NVarChar, 100).Value = date.ToString("MMMM", Culture);
                        cmd.Parameters.Add("@Year", SqlDbType.NVarChar, 100).Value = date.ToString("yyyy", Culture);
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                if (reader["HeaderID"] == DBNull.Value) continue;
                                int id = Convert.ToInt32(reader["HeaderID"]);
                                if (savedInvoices.ContainsKey(id)) continue;
                                decimal total;
                                decimal tax = reader["TaxAmount"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["TaxAmount"]);
                                object totalValue = reader["TotalInvoiceAmount"] == DBNull.Value ? reader["InvoiceAmount"] : reader["TotalInvoiceAmount"];
                                bool hasTotal = decimal.TryParse(Convert.ToString(totalValue, Culture), NumberStyles.Number, Culture, out total) && total >= tax;
                                decimal actual;
                                bool hasActual = decimal.TryParse(Convert.ToString(reader["InvoiceAmount"], Culture),
                                    NumberStyles.Number, Culture, out actual);
                                savedInvoices.Add(id, new
                                {
                                    InvoiceHeader = Convert.ToString(reader["InvoiceHeader"], Culture),
                                    ContractRate = Convert.ToString(reader["ContractRate"], Culture),
                                    TaxPercent = reader["TaxPerc"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(reader["TaxPerc"]),
                                    TaxAmount = tax,
                                    TotalInvoiceAmount = hasTotal ? (decimal?)total : null,
                                    ActualInvoiceAmount = hasActual ? (decimal?)actual : null,
                                    CollectiveInvoiceAmount = reader["CollectiveInvoiceAmount"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(reader["CollectiveInvoiceAmount"]),
                                    InvoiceNo = Convert.ToString(reader["InvoiceNo"], Culture),
                                    CreditCard = Convert.ToString(reader["CreditCard"], Culture),
                                    BillingDate = reader["BillingDate"] == DBNull.Value ? "" : Convert.ToDateTime(reader["BillingDate"]).ToString("yyyy-MM-dd", Culture),
                                    Quantity = Convert.ToString(reader["Quantity"], Culture),
                                    Utilization = Convert.ToString(reader["Utilization"], Culture),
                                    Remark = Convert.ToString(reader["Remark"], Culture),
                                    HasAttachment = Convert.ToBoolean(reader["HasAttachment"])
                                });
                            }
                        }
                    }
                }
                var rows = products.AsEnumerable()
                    .Select(row => new
                    {
                        Id = Convert.ToInt32(row["HeaderID"]), Header = Text(row, "SubHeader"),
                        Domain = Text(row, "DomainName"), Product = Text(row, "Product"), SubHeader = Text(row, "SubHeader"),
                        ProductSubHeader = Text(row, "SubHeader1"),
                        PayTo = Text(row, "PayTo"), Frequency = Text(row, "Subscription"),
                        CostType = Text(row, "CostType"), ContractQuantity = Text(row, "ContractualQuantity"),
                        UnitCost = Text(row, "PerUnit"), PreviousAmount = Text(row, "PrevMonthContCost"),
                        PreviousQuantity = Text(row, "PrevMonthQuantity"),
                        SavedInvoice = savedInvoices.TryGetValue(Convert.ToInt32(row["HeaderID"]), out var savedInvoice) ? savedInvoice : null
                    }).ToArray();
                return new { success = true, rows = rows, cards = Cards(master) };
            });
        }

        [WebMethod]
        public static object GetResourcesEngagedCount(int headerId)
        {
            return Execute(() =>
            {
                DetailsUser();
                if (headerId <= 0) throw new ArgumentException("Select a valid product.");
                DataTable employees = new bllMaster().GetMappedUsers_ByProduct(headerId);
                return new { success = true, count = employees.Rows.Count };
            });
        }

        private static readonly string[] DetailMonths = Culture.DateTimeFormat.MonthNames.Take(12).ToArray();
        private static readonly string[] StatementColumns =
        {
            "EmailFlag1", "SystemRemark", "Header", "Product", "StatementHeader", "InvoiceNo",
            "ContractualCost", "StatementAmount", "InvoiceAmount", "Difference", "AccountsRemark"
        };

        [WebMethod]
        public static object GetCreditCardStatement(string month, string year)
        {
            return Execute(() =>
            {
                DetailsUser();
                ValidateDetailsPeriod(month, year, true);
                var data = new bllMaster().GetCCDataForVerification(month, year);
                var rows = data == null ? Enumerable.Empty<DataRow>() : data.AsEnumerable();
                return new
                {
                    success = true,
                    rows = rows.Select(row => StatementColumns.ToDictionary(key => key, key => DetailsValue(row, key))).ToArray()
                };
            });
        }

        private static readonly string[] DetailsColumns =
        {
            "SubHeader", "DomainName", "Product", "PayTo", "Subscription", "CostType", "ContractualQuantity",
            "PerUnit", "ContractualCost", "PrevMonthContCost", "PrevMonthQuantity", "CurrentQuantity",
            "ContractualUsage", "EffectiveFrom", "EffectiveTo", "ContractualCost1", "Diff", "Remark",
            "InvoiceNo", "BillingDate", "Utilization", "CreditCard", "CreditCardNumber", "HeaderStatus"
        };

        [WebMethod]
        public static object GetDetailsFilters()
        {
            return Execute(() => new
            {
                success = true, months = DetailMonths,
                years = Enumerable.Range(DateTime.Today.Year - 4, 5).Reverse().ToArray()
            });
        }

        [WebMethod]
        public static object GetAllProductDetails()
        {
            return Execute(() =>
            {
                int user = DetailsUser();
                var products = new bllMaster().GetAllProducts();
                var fields = DetailsColumns.TakeWhile(key => key != "ContractualCost1").ToArray();
                var rows = new System.Collections.Generic.List<System.Collections.Generic.Dictionary<string, object>>();
                // Period-aware row actions use the current month when opened from the product catalog.
                DateTime today = DateTime.Today;
                string month = today.ToString("MMMM", Culture);
                string year = today.ToString("yyyy", Culture);
                foreach (DataRow product in products.Rows)
                {
                    var row = fields.ToDictionary(key => key, key => DetailsValue(product, key));
                    row["EffectiveFrom"] = row["EffectiveFrom"] ?? DetailsValue(product, "EffectiveDate");
                    row["ProductStatus"] = DetailsValue(product, "ProductStatus");
                    row["SubHeader1"] = DetailsValue(product, "SubHeader1");
                    row["HeaderID"] = Convert.ToInt32(product["HeaderID"]);
                    row["Month"] = month;
                    row["Year"] = year;
                    rows.Add(row);
                }
                return new { success = true, rows = rows, canSetStatus = CanSetDetailsStatus(user) };
            });
        }

        [WebMethod]
        public static object GetReconciliationDetails(string month, string year)
        {
            return Execute(() =>
            {
                int user = DetailsUser();
                ValidateDetailsPeriod(month, year, true);
                var master = new bllMaster();
                var rows = new System.Collections.Generic.List<System.Collections.Generic.Dictionary<string, object>>();
                foreach (string period in month == "All" ? DetailMonths : new[] { month })
                {
                    foreach (DataRow source in master.GetAllReconcileInvoice(period, year).Rows)
                    {
                        var row = DetailsColumns.ToDictionary(key => key, key => DetailsValue(source, key));
                        row["CurrentQuantity"] = row["CurrentQuantity"] ?? DetailsValue(source, "Quantity");
                        row["ContractualCost1"] = DetailsValue(source, "TotalInvoiceAmount") ?? row["ContractualCost1"]
                            ?? DetailsValue(source, "InvoiceAmount");
                        row["Diff"] = row["Diff"] ?? DetailsValue(source, "Difference");
                        row["HeaderID"] = Convert.ToInt32(source["HeaderID"]);
                        row["Month"] = period;
                        row["Year"] = year;
                        rows.Add(row);
                    }
                }
                return new { success = true, rows = rows, canSetStatus = CanSetDetailsStatus(user) };
            });
        }

        private static object DetailsValue(DataRow row, string column)
        {
            if (!row.Table.Columns.Contains(column) || row.IsNull(column)) return null;
            object value = row[column];
            return value is DateTime ? ((DateTime)value).ToString("yyyy-MM-dd", Culture) : value;
        }

        [WebMethod]
        public static object ReviseDetailsRate(string headerId, string previousRate, string revisedRate, string month, string year)
        {
            return InvoiceVerification.SaveRevisedRate(headerId, previousRate, revisedRate, month, year);
        }

        [WebMethod]
        public static object SetDetailsStatus(int headerId, bool disable, string remark)
        {
            return Execute(() =>
            {
                if (!CanSetDetailsStatus(DetailsUser())) throw new ArgumentException("You cannot change invoice status.");
                RequireDetailsHeader(headerId);
                remark = RequiredProductText(remark, "Remark", 5000);
                int result = InvoiceVerification.DisabledCCHeader(headerId, disable ? "true" : "false", remark);
                return new { success = result > 0, message = result > 0 ? "Invoice status updated." : "The invoice status could not be updated." };
            });
        }

        [WebMethod]
        public static object GetLegacyAssignments(int headerId, string month, string year)
        {
            return Execute(() =>
            {
                ValidateDetailsPeriod(month, year, false);
                RequireDetailsHeader(headerId);
                var serializer = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };
                var employees = new bllMaster().GetAllUsers_1();
                if (employees == null) throw new InvalidOperationException("Unable to load employees.");
                return new
                {
                    success = true,
                    assignments = serializer.DeserializeObject(InvoiceVerification.GetHeaderwiseDetailsRevised(headerId, month, year)),
                    employees = employees.AsEnumerable().Select(row => new { Code = Text(row, "Code"), Name = Text(row, "FullName") })
                        .Where(row => row.Code.Length > 0).ToArray()
                };
            });
        }

        [WebMethod]
        public static object AddLegacyAssignment(int headerId, string code, string other, string effectiveDate)
        {
            return Execute(() =>
            {
                RequireDetailsHeader(headerId);
                code = RequiredProductText(code, "Employee", 100);
                if (code == "Other")
                    other = RequiredProductText(other, "Other employee", 255);
                else
                {
                    var employees = new bllMaster().GetAllUsers_1();
                    if (employees == null || !employees.AsEnumerable().Any(row => Text(row, "Code") == code))
                        throw new ArgumentException("Select a valid employee.");
                    other = "";
                }
                var date = Date(effectiveDate, "Effective Date").ToString("yyyy-MM-dd", Culture);
                int result = InvoiceVerification.InsertCCDetails(headerId, code, other, date);
                return new { success = result > 0, message = result > 0 ? "Employee added." : "The employee could not be added." };
            });
        }

        [WebMethod]
        public static object RemoveLegacyAssignment(int headerId, int assignmentId, string month, string year, string effectiveDate)
        {
            return Execute(() =>
            {
                ValidateDetailsPeriod(month, year, false);
                RequireDetailsHeader(headerId);
                var assignments = new bllMaster().GetHeaderwiseDetailsRevised(headerId, month, year);
                if (assignmentId <= 0 || assignments == null || !assignments.AsEnumerable().Any(row => Text(row, "InvID") == assignmentId.ToString(Culture)))
                    throw new ArgumentException("The assignment is no longer available.");
                int result = InvoiceVerification.RemoveCCUser(assignmentId, Date(effectiveDate, "Effective Date").ToString("yyyy-MM-dd", Culture));
                return new { success = result > 0, message = result > 0 ? "Employee removed." : "The employee could not be removed." };
            });
        }

        private static void ValidateDetailsPeriod(string month, string year, bool allowAll)
        {
            int parsed;
            int currentYear = DateTime.Today.Year;
            if (!DetailMonths.Contains(month) && !(allowAll && month == "All"))
                throw new ArgumentException("Select a valid month.");
            if (!int.TryParse(year, NumberStyles.None, Culture, out parsed) || parsed < currentYear - 4 || parsed > currentYear)
                throw new ArgumentException("Select a valid year.");
        }

        private static void RequireDetailsHeader(int id)
        {
            DetailsUser();
            if (id <= 0 || string.IsNullOrWhiteSpace(new bllMaster().GetInvoiceHeaderName(id)))
                throw new ArgumentException("The selected invoice header could not be found.");
        }

        private static int DetailsUser()
        {
            int user;
            if (!int.TryParse(HttpContext.Current.User.Identity.Name, out user) || user <= 0)
                throw new ArgumentException("Sign in again to continue.");
            return user;
        }

        private static bool CanSetDetailsStatus(int user)
        {
            return user == 9858 || user == 7910 || user == 9528;
        }

        private object Save()
        {
            var origin = Request.Headers["Origin"];
            if (string.IsNullOrEmpty(origin) && Request.UrlReferrer != null)
                origin = Request.UrlReferrer.GetLeftPart(UriPartial.Authority);
            if (!string.Equals(origin, Request.Url.GetLeftPart(UriPartial.Authority), StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Request rejected.");

            int user;
            if (!int.TryParse(User.Identity.Name, out user) || user <= 0)
                throw new ArgumentException("Sign in again to submit.");
            int id = Integer(Request.Form["HeaderID"], "Product");
            int quantity = Integer(Request.Form["Quantity"], "Resources Engaged Count");
            string usage = RequiredProductText(Request.Form["Utilization"], "Users/Accounts", 5000);
            decimal actual = Number(Request.Form["ActualInvoiceAmount"], "Actual Invoice Amount", false);
            decimal rate = Number(Request.Form["ContractRate"], "Contract Rate", false);
            decimal? taxPercent = OptionalNumber(Request.Form["TaxPercent"], "Tax %");
            decimal tax = Math.Round(actual * ((taxPercent ?? 0m) / 100m), 2, MidpointRounding.AwayFromZero);
            decimal? collective = OptionalNumber(Request.Form["CollectiveInvoiceAmount"], "Collective Invoice Amount");
            decimal total = actual + tax;
            if (total >= 10000000000000000m)
                throw new ArgumentException("Total Invoice Amount is too large.");
            DateTime billing = Date(Request.Form["BillingDate"], "Billing Date");
            DateTime period;
            if (!DateTime.TryParseExact(Request.Form["StatementYear"] + "-" + Request.Form["StatementMonth"] + "-01",
                "yyyy-MM-dd", Culture, DateTimeStyles.None, out period) || period.Year < 1753)
                throw new ArgumentException("Select a valid Statement Month and Year.");
            string invoice = (Request.Form["InvoiceNo"] ?? "").Trim();
            string invoiceHeader = (Request.Form["InvoiceHeader"] ?? "").Trim();
            if (invoiceHeader.Length > 500)
                throw new ArgumentException("Enter an Invoice Header up to 500 characters.");
            string remark = (Request.Form["Remark"] ?? "").Trim();
            string card = (Request.Form["CreditCard"] ?? "").Trim();
            if (invoice.Length == 0 || invoice.Length > 100 || remark.Length > 5000)
                throw new ArgumentException("Enter an invoice number up to 100 characters and a remark up to 5,000 characters.");
            HttpPostedFile file = Request.Files["InvoiceFile"];
            bool hasNewFile = file != null && !string.IsNullOrEmpty(file.FileName);
            if (hasNewFile && (file.ContentLength <= 0 || file.ContentLength > 10 * 1024 * 1024 ||
                !Regex.IsMatch(file.FileName, @"\.(pdf|png|jpe?g|docx?|xlsx?)$", RegexOptions.IgnoreCase)))
                throw new ArgumentException("Choose a PDF, image, Word, or Excel file up to 10 MB.");

            var master = new bllMaster();
            if (!Cards(master).Contains(card, StringComparer.OrdinalIgnoreCase))
                throw new ArgumentException("Select a valid credit card.");
            string savedPath = null;
            bool committed = false;
            try
            {
                var htParam = new Hashtable
                {
                    { "HeaderID", id },
                    { "Month", period.ToString("MMMM", Culture) },
                    { "Year", period.ToString("yyyy", Culture) },
                    { "Remark", remark },
                    { "InvoiceNo", invoice },
                    { "InvoiceAmount", actual.ToString(Culture) },
                    { "Attachment", "" }, { "Utilization", usage },
                    { "CreditCard", card },
                    { "BillingDate", billing }, { "AddedBy", user }
                };
                using (var db = new SqlConnection(SQLHelper.ConnectionString))
                {
                    db.Open();
                    using (var tx = db.BeginTransaction(IsolationLevel.Serializable))
                    {
                        // Lock the header before the existing monthly upsert checks whether the month exists.
                        using (var cmd = new SqlCommand(@"SELECT ISNULL(LTRIM(RTRIM(SubHeader1)), '') FROM dbo.CCInvoiceHeaders WITH (UPDLOCK,HOLDLOCK)
WHERE HeaderID=@ID AND LTRIM(RTRIM(SubHeader))=@Header AND LTRIM(RTRIM(DomainName))=@Domain
AND NULLIF(LTRIM(RTRIM(Product)), '') IS NOT NULL;", db, tx))
                        {
                            cmd.Parameters.Add("@ID", SqlDbType.Int).Value = id;
                            cmd.Parameters.Add("@Header", SqlDbType.NVarChar, 500).Value =
                                RequiredProductText(Request.Form["Header"], "Service Provider", 500);
                            cmd.Parameters.Add("@Domain", SqlDbType.NVarChar, 255).Value =
                                RequiredProductText(Request.Form["Domain"], "Domain", 255);
                            var productSubHeader = cmd.ExecuteScalar() as string;
                            if (productSubHeader == null || Request.Form["SubHeader"] != "s:" + productSubHeader)
                                throw new ArgumentException("Select a valid Sub-Header and Product.");
                        }
                        // The legacy procedure overwrites Difference, so carry forward the saved value.
                        bool hasStoredAttachment = false;
                        using (var cmd = new SqlCommand(@"SELECT [Difference], Attachment FROM dbo.CCInvoiceMonthlyData WITH (UPDLOCK,HOLDLOCK)
WHERE HeaderID=@ID AND [Month]=@Month AND [Year]=@Year", db, tx))
                        {
                            cmd.Parameters.Add("@ID", SqlDbType.Int).Value = id;
                            cmd.Parameters.Add("@Month", SqlDbType.NVarChar, 100).Value = htParam["Month"];
                            cmd.Parameters.Add("@Year", SqlDbType.NVarChar, 100).Value = htParam["Year"];
                            htParam["Difference"] = DBNull.Value;
                            using (var reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    htParam["Difference"] = reader["Difference"];
                                    hasStoredAttachment = !string.IsNullOrWhiteSpace(Convert.ToString(reader["Attachment"], Culture));
                                }
                            }
                        }
                        if (hasNewFile)
                        {
                            try { htParam["Attachment"] = InvoiceVerification.StoreInvoiceFile(Context, file, period, id, out savedPath); }
                            catch (InvalidOperationException ex) { throw new ArgumentException(ex.Message, ex); }
                        }
                        else if (!hasStoredAttachment)
                        {
                            throw new ArgumentException("Choose an invoice attachment.");
                        }
                        if (master.InsertCCInvoiceMonthlyData(htParam, tx) <= 0)
                            throw new InvalidOperationException("The monthly invoice procedure did not save the invoice.");
                        SaveInvoiceAmounts(tx, htParam, quantity, invoiceHeader, rate, taxPercent, tax, total, collective);
                        tx.Commit();
                        committed = true;
                    }
                }
                return new { success = true, message = "Reconciliation saved." };
            }
            finally
            {
                if (!committed && savedPath != null)
                {
                    try { File.Delete(savedPath); }
                    catch (IOException ex) { System.Diagnostics.Trace.TraceError(ex.ToString()); }
                    catch (UnauthorizedAccessException ex) { System.Diagnostics.Trace.TraceError(ex.ToString()); }
                }
            }
        }

        internal static void SaveInvoiceAmounts(SqlTransaction transaction, Hashtable key, int quantity, string invoiceHeader,
            decimal rate, decimal? taxPercent, decimal tax, decimal total, decimal? collective)
        {
            using (var cmd = new SqlCommand(@"UPDATE dbo.CCInvoiceMonthlyData SET Quantity=@Quantity, InvoiceHeader=@InvoiceHeader,
ContractRate=@Rate, TaxPerc=@TaxPercent, TaxAmount=@Tax, TotalInvoiceAmount=@Total,
CollectiveInvoiceAmount=@Collective
WHERE HeaderID=@ID AND [Month]=@Month AND [Year]=@Year", transaction.Connection, transaction))
            {
                cmd.Parameters.Add("@ID", SqlDbType.Int).Value = key["HeaderID"];
                cmd.Parameters.Add("@Month", SqlDbType.NVarChar, 100).Value = key["Month"];
                cmd.Parameters.Add("@Year", SqlDbType.NVarChar, 100).Value = key["Year"];
                cmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = quantity;
                cmd.Parameters.Add("@InvoiceHeader", SqlDbType.NVarChar, 500).Value = invoiceHeader;
                cmd.Parameters.Add("@Rate", SqlDbType.NVarChar, 50).Value = rate.ToString("0.00", Culture);
                AddInvoiceDecimal(cmd, "@TaxPercent", taxPercent);
                AddInvoiceDecimal(cmd, "@Tax", tax);
                AddInvoiceDecimal(cmd, "@Total", total);
                AddInvoiceDecimal(cmd, "@Collective", collective);
                if (cmd.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException("The monthly invoice record is missing or duplicated.");
            }
        }

        private static decimal? OptionalNumber(string value, string label)
        {
            return string.IsNullOrWhiteSpace(value) ? (decimal?)null : Number(value, label, false);
        }

        private static void AddInvoiceDecimal(SqlCommand cmd, string name, decimal? value)
        {
            var parameter = cmd.Parameters.Add(name, SqlDbType.Decimal);
            parameter.Precision = 18;
            parameter.Scale = 2;
            parameter.Value = value.HasValue ? (object)value.Value : DBNull.Value;
        }

        private static DataTable LoadProducts(bllMaster master, DateTime date)
        {
            return master.GetAllInvoiceHeaders(date.ToString("MMMM", Culture), date.ToString("yyyy", Culture));
        }

        private static System.Collections.Generic.IEnumerable<DataRow> SelectableProducts(bllMaster master, DateTime date)
        {
            return LoadProducts(master, date).AsEnumerable()
                .Where(row => Text(row, "SubHeader") != "" && Text(row, "DomainName") != "" && Text(row, "Product") != "")
                .GroupBy(row => Convert.ToInt32(row["HeaderID"])).Select(group => group.First());
        }

        private static string[] Cards(bllMaster master)
        {
            var cards = master.GetAllCreditCards();
            if (cards == null || !cards.Columns.Contains("CardName1"))
                throw new InvalidOperationException("Unable to load credit cards.");
            return cards.AsEnumerable().Select(row => Text(row, "CardName1")).Where(value => value.Length > 0 && value.Length <= 100)
                .Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(value => value).ToArray();
        }

        private static string Text(DataRow row, string name)
        {
            return Convert.ToString(row[name], Culture).Trim();
        }

        private static int Integer(string text, string label)
        {
            int result;
            if (!int.TryParse(text, NumberStyles.None, Culture, out result))
                throw new ArgumentException("Enter a valid whole number for " + label + ".");
            return result;
        }

        private static decimal Number(string text, string label, bool signed)
        {
            decimal result;
            if (!decimal.TryParse(text, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, Culture, out result) ||
                (!signed && result < 0) || Math.Abs(result) >= 10000000000000000m || decimal.Round(result, 2) != result)
                throw new ArgumentException("Enter a valid " + label + " with up to two decimal places.");
            return result;
        }

        private static DateTime Date(string text, string label)
        {
            DateTime result;
            if (!DateTime.TryParseExact(text, "yyyy-MM-dd", Culture, DateTimeStyles.None, out result) || result.Year < 1753)
                throw new ArgumentException("Enter a valid " + label + ".");
            return result;
        }

        private static object Execute(Func<object> action)
        {
            try
            {
                var identity = HttpContext.Current.User?.Identity;
                if (identity == null || !identity.IsAuthenticated)
                    throw new ArgumentException("Sign in again to continue.");
                return action();
            }
            catch (ArgumentException ex) { return new { success = false, message = ex.Message }; }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Credit card reconciliation failed: {0}", ex);
                return new { success = false, message = "The reconciliation request could not be completed." };
            }
        }
    }
}
