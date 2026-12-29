using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using WebPortal.App_Code.DAL;

namespace WebPortal.Accounts
{
    public partial class CreditCardExpences : Page
    {
        private const string TableName = "dbo.PersonalCCExpence";
      
        private const int MaxUpload = 2 * 1024 * 1024;
       
        private static readonly CultureInfo ExpenseCulture = CultureInfo.InvariantCulture;
      
        private static readonly string[] RequiredHeaders =
        {
            "Header", "SubHeader", "TransactionDate", "Description", "Amount", "CardNumber", "Remark"
        };

        [WebMethod]
        public static object ListExpenses(int month, int year)
        {
            return Execute(() =>
            {
                long user = CurrentUser();
                string period = Period(month, year);
                var rows = new List<object>();
                using (var db = OpenConnection())
                using (var cmd = new SqlCommand("dbo.usp_GetCCExpence_MonthWise", db))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    AddScope(cmd, period, year, user);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // Protect the page even while the procedure migration is pending.
                            if (Convert.ToInt64(reader["AddedBy"]) != user) continue;
                            rows.Add(new
                            {
                                Id = Text(reader["ExpenceID"]),
                                Header = Text(reader["Header"]),
                                SubHeader = Text(reader["SubHeader"]),
                                TransactionDate = DisplayDate(reader["TransactionDate"], false),
                                Description = Text(reader["Description"]),
                                CurrencyType = Text(reader["CurrencyType"]),
                                Amount = reader["Amount"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(reader["Amount"]),
                                CardNo = Text(reader["CardNo"]), //MaskCard(Text(reader["CardNo"])),
                                Remark = Text(reader["Remark"]),
                                AddedBy = Text(reader["AddedByName"]),
                                AddedDate = DisplayDate(reader["AddedDate"], true),
                                ApprovalStatus = reader["IsApproved"] == DBNull.Value ? "Pending" : Convert.ToBoolean(reader["IsApproved"]) ? "Approved" : "Rejected",
                                ApprovedBy = Text(reader["ApprovedByName"]),
                                ApprovedDate = DisplayDate(reader["ApprovedDate"], true),
                                ApprovalRemark = Text(reader["ApprovalRemark"])
                            });
                        }
                    }
                }
                return new { Success = true, Rows = rows };
            });
        }

        [WebMethod]
        public static object ImportExpenses(int month, int year, string fileName, string workbook, bool confirmed)
        {
            return Execute(() =>
            {
                long user = CurrentUser();
                string period = Period(month, year);
                using (var rows = ParseWorkbook(fileName, workbook, period, year, user))
                {
                    if (!confirmed) return new { Success = true, Count = rows.Rows.Count };
                    using (var db = OpenConnection())
                    using (var transaction = db.BeginTransaction())
                    {
                        InsertAndApprove(db, transaction, rows, user, "Auto Approed");
                        transaction.Commit();
                    }
                    return new { Success = true, Count = rows.Rows.Count };
                }
            });
        }

        internal static void InsertAndApprove(SqlConnection db, SqlTransaction transaction, DataTable rows, long user, string remark)
        {
            const string columns = "[Month], [Year], [Header], SubHeader, TransactionDate, Description, " +
                "CurrencyType, Amount, CardNo, Remark, AddedBy, AddedDate, IsApproved, ApprovedBy, ApprovedDate, ApprovalRemark";
            using (var stage = new SqlCommand("SELECT TOP (0) " + columns + " INTO #CreditCardExpenseImport FROM " + TableName, db, transaction))
                stage.ExecuteNonQuery();

            using (var bulk = new SqlBulkCopy(db, SqlBulkCopyOptions.KeepNulls, transaction))
            {
                bulk.DestinationTableName = "#CreditCardExpenseImport";
                foreach (DataColumn column in rows.Columns)
                    bulk.ColumnMappings.Add(column.ColumnName, column.ColumnName);
                bulk.WriteToServer(rows);
            }

            var ids = new List<long>();
            using (var insert = new SqlCommand("DECLARE @NewExpenses TABLE (ExpenceID bigint); " +
                "INSERT INTO " + TableName + " (" + columns + ") " +
                "OUTPUT inserted.ExpenceID INTO @NewExpenses SELECT " + columns + " FROM #CreditCardExpenseImport; " +
                "DROP TABLE #CreditCardExpenseImport; SELECT ExpenceID FROM @NewExpenses;", db, transaction))
            using (var reader = insert.ExecuteReader())
                while (reader.Read()) ids.Add(reader.GetInt64(0));

            if (ids.Count != rows.Rows.Count)
                throw new InvalidOperationException("Unexpected number of imported expense IDs.");

            using (var approve = new SqlCommand("dbo.usp_UpdatePersonalCCExpenceApproval", db, transaction))
            {
                approve.CommandType = CommandType.StoredProcedure;
                var id = approve.Parameters.Add("@ExpenceID", SqlDbType.BigInt);
                approve.Parameters.Add("@IsApproved", SqlDbType.Bit).Value = true;
                approve.Parameters.Add("@ApprovedBy", SqlDbType.BigInt).Value = user;
                approve.Parameters.Add("@ApprovalRemark", SqlDbType.NVarChar, -1).Value =
                    string.IsNullOrWhiteSpace(remark) ? (object)DBNull.Value : remark.Trim();

                foreach (long expenseId in ids)
                {
                    id.Value = expenseId;
                    using (var reader = approve.ExecuteReader())
                    {
                        if (!reader.Read())
                            throw new InvalidOperationException("The expense approval procedure returned no result.");
                        if (Convert.ToInt32(reader["Status"]) != 1)
                            throw new InvalidOperationException("Expense approval failed: " + Text(reader["Message"]));
                    }
                }
            }
        }

        internal static DataTable ParseWorkbook(string fileName, string encoded, string month, int year, long user)
        {
            if (!string.Equals(Path.GetExtension(fileName), ".xlsx", StringComparison.OrdinalIgnoreCase) ||
                string.IsNullOrEmpty(encoded) || encoded.Length > ((MaxUpload + 2) / 3) * 4)
                throw new ArgumentException("Choose an .xlsx file up to 2 MB.");
            byte[] bytes;
            try { bytes = Convert.FromBase64String(encoded); }
            catch (FormatException) { throw new ArgumentException("The Excel upload could not be read."); }
            if (bytes.Length > MaxUpload) throw new ArgumentException("Choose an .xlsx file up to 2 MB.");

            var data = new DataTable();
            foreach (string column in new[] { "Month", "Header", "SubHeader", "TransactionDate", "Description", "CurrencyType", "CardNo", "Remark", "ApprovalRemark" })
                data.Columns.Add(column, typeof(string));
            data.Columns.Add("Year", typeof(int));
            data.Columns.Add("Amount", typeof(decimal));
            data.Columns.Add("AddedBy", typeof(long));
            data.Columns.Add("AddedDate", typeof(DateTime));
            data.Columns.Add("IsApproved", typeof(bool));
            data.Columns.Add("ApprovedBy", typeof(long));
            data.Columns.Add("ApprovedDate", typeof(DateTime));

            DateTime addedDate = DateTime.Now;
            using (var stream = new MemoryStream(bytes))
            using (var workbook = OpenWorkbook(stream))
            {
                var sheet = workbook.Worksheet(1);
                var header = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                int lastColumn = sheet.LastColumnUsed()?.ColumnNumber() ?? 0;
                if (lastColumn < RequiredHeaders.Length || lastColumn > RequiredHeaders.Length + 1)
                    throw new ArgumentException("Excel row 1 must match the standard template.");
                for (int column = 1; column <= lastColumn; column++)
                {
                    string name = sheet.Cell(1, column).GetString().Trim();
                    if (name.Equals("Sub-Header", StringComparison.OrdinalIgnoreCase))
                        name = "SubHeader";
                    if (header.ContainsKey(name) || (!RequiredHeaders.Contains(name, StringComparer.OrdinalIgnoreCase) &&
                        !name.Equals("CurrencyType", StringComparison.OrdinalIgnoreCase)))
                        throw new ArgumentException("Excel row 1 contains an unexpected or duplicate column.");
                    header.Add(name, column);
                }
                if (RequiredHeaders.Any(name => !header.ContainsKey(name)))
                    throw new ArgumentException("Excel row 1 is missing a standard template column.");
                foreach (var row in sheet.RowsUsed().Where(row => row.RowNumber() > 1))
                {
                    int number = row.RowNumber();
                    var formulaCell = row.CellsUsed().FirstOrDefault(cell => cell.HasFormula);
                    if (formulaCell != null)
                    {
                        string field = sheet.Cell(1, formulaCell.Address.ColumnNumber).GetString();
                        throw new ArgumentException("Excel row " + number + ", " + field +
                            " (" + formulaCell.Address + "): enter the intended value in place of the formula.");
                    }
                    if (row.CellsUsed().All(cell => string.IsNullOrWhiteSpace(cell.GetString()))) continue;
                    if (data.Rows.Count >= 5000) throw new ArgumentException("Import up to 5,000 expenses at a time.");
                    string title = Required(row.Cell(header["Header"]), number, "Header");
                    string description = Required(row.Cell(header["Description"]), number, "Description");
                    var dateCell = row.Cell(header["TransactionDate"]);
                    DateTime date;
                    if (!dateCell.TryGetValue(out date) && !DateTime.TryParseExact(dateCell.GetString().Trim(),
                        new[] { "yyyy-MM-dd", "dd-MMM-yyyy", "d-MMM-yyyy", "d/M/yyyy", "d-M-yyyy", "M/d/yyyy" }, ExpenseCulture, DateTimeStyles.None, out date))
                        throw new ArgumentException("Excel row " + number + ": enter a valid transaction date.");
                    var amountCell = row.Cell(header["Amount"]);
                    decimal amount;
                    bool validAmount = amountCell.DataType == XLDataType.Number
                        ? amountCell.TryGetValue(out amount)
                        : decimal.TryParse(amountCell.GetString().Trim(), NumberStyles.Number, ExpenseCulture, out amount);
                    if (!validAmount || Math.Abs(amount) >= 10000000000000000m || decimal.Round(amount, 2) != amount)
                        throw new ArgumentException("Excel row " + number + ": enter a valid amount with up to two decimal places.");
                    var cardCell = row.Cell(header["CardNumber"]);
                    if (cardCell.DataType != XLDataType.Text)
                        throw new ArgumentException("Excel row " + number + ": enter CardNumber as text to preserve every digit.");
                    string card = Required(cardCell, number, "CardNumber");
                    string currency = header.ContainsKey("CurrencyType") ? row.Cell(header["CurrencyType"]).GetString().Trim() : "";
                    if (card.Length > 50 || currency.Length > 50)
                        throw new ArgumentException("Excel row " + number + ": CardNumber and CurrencyType must each fit within 50 characters.");
                    var item = data.NewRow();
                    item["Month"] = month;
                    item["Year"] = year;
                    item["Header"] = title;
                    item["SubHeader"] = row.Cell(header["SubHeader"]).GetString().Trim();
                    item["TransactionDate"] = date.ToString("dd-MMM-yyyy", ExpenseCulture);
                    item["Description"] = description;
                    item["CurrencyType"] = string.IsNullOrEmpty(currency) ? (object)DBNull.Value : currency;
                    item["Amount"] = amount;
                    item["CardNo"] = card;
                    item["Remark"] = row.Cell(header["Remark"]).GetString().Trim();
                    item["AddedBy"] = user;
                    item["AddedDate"] = addedDate;
                    data.Rows.Add(item);
                }
            }
            if (data.Rows.Count == 0) throw new ArgumentException("The workbook has no expense rows.");
            return data;
        }

        private static XLWorkbook OpenWorkbook(Stream stream)
        {
            try { return new XLWorkbook(stream); }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceWarning("Credit card workbook could not be opened: {0}", ex.GetType().Name);
                throw new ArgumentException("The file is not a readable Excel workbook.");
            }
        }

        private static string Required(IXLCell cell, int row, string label)
        {
            string value = cell.GetString().Trim();
            if (value.Length == 0) throw new ArgumentException("Excel row " + row + ": " + label + " is required.");
            return value;
        }

        private static long CurrentUser()
        {
            var identity = HttpContext.Current.User?.Identity;
            long id;
            if (identity == null || !identity.IsAuthenticated || !long.TryParse(identity.Name, out id) || id <= 0)
                throw new ArgumentException("Sign in again to continue.");
            // The ERP authorization module checks this page permission for every WebMethod.
            return id;
        }

        private static string Period(int month, int year)
        {
            if (month < 1 || month > 12 || year < 2000 || year > DateTime.Today.Year + 1)
                throw new ArgumentException("Select a valid month and year.");
            return ExpenseCulture.DateTimeFormat.GetMonthName(month);
        }

        private static SqlConnection OpenConnection()
        {
            var connection = new SqlConnection(SQLHelper.ConnectionString);
            try { connection.Open(); return connection; }
            catch { connection.Dispose(); throw; }
        }

        private static void AddScope(SqlCommand cmd, string month, int year, long user)
        {
            cmd.Parameters.Add("@Month", SqlDbType.NVarChar, 50).Value = month;
            cmd.Parameters.Add("@Year", SqlDbType.Int).Value = year;
            cmd.Parameters.Add("@AddedBy", SqlDbType.BigInt).Value = user;
        }

        private static string Text(object value) { return Convert.ToString(value, ExpenseCulture); }

        internal static string MaskCard(string value)
        {
            string digits = new string(value.Where(char.IsDigit).ToArray());
            return digits.Length > 4 ? "**** " + digits.Substring(digits.Length - 4) : digits.Length == 4 ? "**** " + digits : "";
        }

        private static string DisplayDate(object value, bool includeTime)
        {
            DateTime date;
            return DateTime.TryParse(Text(value), ExpenseCulture, DateTimeStyles.None, out date)
                ? date.ToString(includeTime ? "dd-MMM-yyyy hh:mm tt" : "dd-MMM-yyyy", ExpenseCulture)
                : "";
        }

        private static object Execute(Func<object> operation)
        {
            try { return operation(); }
            catch (ArgumentException ex) { return new { Success = false, Message = ex.Message }; }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Credit card expenses operation failed: {0}", ex);
                return new { Success = false, Message = "The expense operation could not be completed." };
            }
        }
    }
}
