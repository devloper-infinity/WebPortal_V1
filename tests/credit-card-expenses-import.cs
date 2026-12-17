using ClosedXML.Excel;
using System;
using System.Data;
using System.IO;
using System.Reflection;
using WebPortal.Accounts;

internal static class CreditCardExpensesImportCheck
{
    private static readonly MethodInfo Parse = typeof(CreditCardExpences).GetMethod(
        "ParseWorkbook", BindingFlags.Static | BindingFlags.NonPublic);
    private static readonly MethodInfo Mask = typeof(CreditCardExpences).GetMethod(
        "MaskCard", BindingFlags.Static | BindingFlags.NonPublic);

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }

    private static DataTable Read(string template, Action<IXLWorksheet> change)
    {
        using (var book = new XLWorkbook(template))
        using (var stream = new MemoryStream())
        {
            var sheet = book.Worksheet(1);
            sheet.Cell("C3").Value = "Travel";
            sheet.Cell("E3").Value = new DateTime(2026, 12, 10);
            sheet.Cell("F3").Value = "Taxi";
            sheet.Cell("G3").Value = 123.45;
            sheet.Cell("H3").Value = "00001234";
            change(sheet);
            book.SaveAs(stream);
            try
            {
                return (DataTable)Parse.Invoke(null, new object[] {
                    "expenses.xlsx", Convert.ToBase64String(stream.ToArray()), "December", 2026, 42L
                });
            }
            catch (TargetInvocationException ex) when (ex.InnerException is ArgumentException)
            {
                throw ex.InnerException;
            }
        }
    }

    private static void Reject(string template, Action<IXLWorksheet> change, string message)
    {
        try { using (Read(template, change)) { } }
        catch (ArgumentException ex)
        {
            Check(ex.Message.Contains(message), "Unexpected validation message: " + ex.Message);
            return;
        }
        throw new InvalidOperationException("Expected rejection: " + message);
    }

    private static void Main(string[] args)
    {
        string template = args[0];
        using (var rows = Read(template, sheet => { }))
        {
            Check(rows.Rows.Count == 1, "Blank rows must be skipped.");
            var row = rows.Rows[0];
            Check((string)row["CardNo"] == "00001234", "Card numbers must retain leading zeros.");
            Check((decimal)row["Amount"] == 123.45m, "Amount must remain decimal.");
            Check((long)row["AddedBy"] == 42 && row.IsNull("IsApproved"), "Ownership and approval defaults are incorrect.");
            Check(row.IsNull("CurrencyType"), "The standard template leaves currency empty.");
        }
        using (var rows = Read(template, sheet =>
        {
            sheet.Cell("J1").Value = "CurrencyType";
            sheet.Cell("J3").Value = "USD";
        }))
            Check((string)rows.Rows[0]["CurrencyType"] == "USD", "Optional currency must be mapped.");

        Reject(template, sheet => sheet.Cell("H3").Value = 1234, "Excel row 3");
        Reject(template, sheet => sheet.Cell("G3").Value = "invalid", "Excel row 3");
        using (var rows = Read(template, sheet => sheet.Cell("E3").Value = new DateTime(2026, 11, 30)))
            Check((string)rows.Rows[0]["TransactionDate"] == "30-Nov-2026" && (string)rows.Rows[0]["Month"] == "December",
                "Statement month and transaction date must remain independent.");
        Reject(template, sheet => sheet.Cell("A1").Value = "Work Month", "Excel row 1");
        Check((string)Mask.Invoke(null, new object[] { "00001234" }) == "**** 1234", "Only the final four digits may be shown.");
        Console.WriteLine("Credit card expense import checks passed.");
    }
}
