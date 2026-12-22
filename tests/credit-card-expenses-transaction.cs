using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using WebPortal.Accounts;

internal static class CreditCardExpensesTransactionCheck
{
    private static readonly MethodInfo Import = typeof(CreditCardExpences).GetMethod(
        "InsertAndApprove", BindingFlags.Static | BindingFlags.NonPublic);

    private static object Sql(SqlConnection db, string sql)
    {
        using (var command = new SqlCommand(sql, db))
            return command.ExecuteScalar();
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }

    private static void Append(SqlConnection db, DataTable rows, string remark)
    {
        using (var transaction = db.BeginTransaction())
        {
            try { Import.Invoke(null, new object[] { db, transaction, rows, 42L, remark }); }
            catch (TargetInvocationException ex) { throw ex.InnerException; }
            transaction.Commit();
        }
    }

    private static void Main(string[] args)
    {
        var name = "CreditCardExpensesTest_" + Guid.NewGuid().ToString("N");
        const string local = @"Data Source=(localdb)\MSSQLLocalDB;Integrated Security=True;Pooling=False;Connect Timeout=10;";
        using (var master = new SqlConnection(local + "Initial Catalog=master"))
        {
            master.Open();
            Sql(master, "CREATE DATABASE [" + name + "]");
            try
            {
                using (var db = new SqlConnection(local + "Initial Catalog=" + name))
                {
                    db.Open();
                    Sql(db, @"CREATE TABLE dbo.EmployeeInfo (EmployeeID bigint, Code nvarchar(20), FirstName nvarchar(100), LastName nvarchar(100));
                        CREATE TABLE dbo.PersonalCCExpence (
                        ExpenceID bigint IDENTITY PRIMARY KEY, [Month] nvarchar(50), [Year] int, [Header] nvarchar(max),
                        SubHeader nvarchar(max), TransactionDate nvarchar(50), Description nvarchar(max), CurrencyType nvarchar(50),
                        Amount decimal(18,2), CardNo nvarchar(50), Remark nvarchar(max), AddedBy bigint, AddedDate datetime,
                        IsApproved bit, ApprovedBy bigint, ApprovedDate datetime, ApprovalRemark nvarchar(max));
                        EXEC('CREATE PROCEDURE dbo.usp_GetCCExpence_MonthWise AS SELECT 0');
                        EXEC('CREATE PROCEDURE dbo.usp_UpdatePersonalCCExpenceApproval AS SELECT 0');
                        INSERT dbo.PersonalCCExpence ([Month], [Year], Description, AddedBy, IsApproved, ApprovalRemark)
                        VALUES ('December', 2026, 'Existing approved', 42, 1, 'Original approval'),
                               ('December', 2026, 'Existing pending', 42, NULL, NULL),
                               ('December', 2026, 'Other owner', 43, NULL, NULL);");
                    foreach (string batch in Regex.Split(File.ReadAllText(args[0]), @"^GO\s*$", RegexOptions.Multiline))
                        if (!string.IsNullOrWhiteSpace(batch)) Sql(db, batch);

                    var rows = new DataTable();
                    foreach (string column in new[] { "Month", "Header", "SubHeader", "TransactionDate", "Description", "CurrencyType", "CardNo", "Remark", "ApprovalRemark" })
                        rows.Columns.Add(column, typeof(string));
                    rows.Columns.Add("Year", typeof(int));
                    rows.Columns.Add("Amount", typeof(decimal));
                    rows.Columns.Add("AddedBy", typeof(long));
                    rows.Columns.Add("AddedDate", typeof(DateTime));
                    rows.Columns.Add("IsApproved", typeof(bool));
                    rows.Columns.Add("ApprovedBy", typeof(long));
                    rows.Columns.Add("ApprovedDate", typeof(DateTime));
                    foreach (string description in new[] { "First row", "Second row" })
                    {
                        var row = rows.NewRow();
                        row["Month"] = "December";
                        row["Year"] = 2026;
                        row["Description"] = description;
                        row["AddedBy"] = 42L;
                        rows.Rows.Add(row);
                    }

                    Append(db, rows, "First batch");
                    Append(db, rows, "Second batch");
                    Check((int)Sql(db, @"SELECT COUNT(*) FROM dbo.PersonalCCExpence
                        WHERE ExpenceID > 3 AND IsApproved = 1 AND ApprovedBy = 42 AND AddedBy = 42") == 4,
                        "Both batches must append approved rows for the same period.");
                    Check((int)Sql(db, "SELECT COUNT(*) FROM dbo.PersonalCCExpence WHERE ApprovalRemark = 'First batch'") == 2 &&
                          (int)Sql(db, "SELECT COUNT(*) FROM dbo.PersonalCCExpence WHERE ApprovalRemark = 'Second batch'") == 2,
                        "Approval remarks must stay with their own batches.");
                    Check((int)Sql(db, @"SELECT COUNT(*) FROM dbo.PersonalCCExpence
                        WHERE (ExpenceID = 1 AND IsApproved = 1 AND ApprovalRemark = 'Original approval')
                           OR (ExpenceID IN (2,3) AND IsApproved IS NULL AND ApprovalRemark IS NULL)") == 3,
                        "Existing expenses must stay unchanged.");

                    using (var command = new SqlCommand("dbo.usp_GetCCExpence_MonthWise", db))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@Month", "December");
                        command.Parameters.AddWithValue("@Year", 2026);
                        command.Parameters.AddWithValue("@AddedBy", 42L);
                        using (var reader = command.ExecuteReader())
                        {
                            int displayed = 0;
                            while (reader.Read()) displayed++;
                            Check(displayed == 6, "Listing must include all the owner's previous and newly imported rows.");
                        }
                    }

                    Sql(db, @"ALTER PROCEDURE dbo.usp_UpdatePersonalCCExpenceApproval @ExpenceID bigint, @IsApproved bit, @ApprovedBy bigint, @ApprovalRemark nvarchar(max)
                        AS BEGIN SET NOCOUNT ON;
                        IF EXISTS (SELECT 1 FROM dbo.PersonalCCExpence WHERE ExpenceID=@ExpenceID AND Description='Second row')
                            SELECT 0 AS Status, 'Test failure' AS Message;
                        ELSE BEGIN UPDATE dbo.PersonalCCExpence SET IsApproved=1 WHERE ExpenceID=@ExpenceID;
                            SELECT 1 AS Status, 'Approved' AS Message; END END;");
                    bool rejected = false;
                    try { Append(db, rows, "Failed batch"); }
                    catch (InvalidOperationException ex) { rejected = ex.Message.Contains("Test failure"); }
                    Check(rejected && (int)Sql(db, "SELECT COUNT(*) FROM dbo.PersonalCCExpence") == 7,
                        "A failed approval must roll back the entire import.");
                }
            }
            finally { Sql(master, "DROP DATABASE [" + name + "]"); }
        }
        Console.WriteLine("Repeated import, scoped approval, period listing and rollback checks passed.");
    }
}
