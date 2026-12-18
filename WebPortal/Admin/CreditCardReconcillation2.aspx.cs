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
        public static object GetOptions(string billingDate)
        {
            return Execute(() =>
            {
                DateTime date = Date(billingDate, "Billing Date");
                var master = new bllMaster();
                var rows = LoadProducts(master, date).AsEnumerable()
                    .Where(row => Text(row, "Header") != "" && Text(row, "DomainName") != "" && Text(row, "Product") != "")
                    .Select(row => new
                    {
                        Id = Convert.ToInt32(row["HeaderID"]), Header = Text(row, "Header"),
                        Domain = Text(row, "DomainName"), Product = Text(row, "Product"), SubHeader = Text(row, "SubHeader"),
                        PayTo = Text(row, "PayTo"), Frequency = Text(row, "Subscription"),
                        CostType = Text(row, "CostType"), ContractQuantity = Text(row, "ContractualQuantity"),
                        UnitCost = Text(row, "PerUnit"), PreviousAmount = Text(row, "PrevMonthContCost"),
                        PreviousQuantity = Text(row, "PrevMonthQuantity")
                    }).GroupBy(row => row.Id).Select(group => group.First()).ToArray();
                return new { success = true, rows = rows, cards = Cards(master) };
            });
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
            int quantity = Integer(Request.Form["Quantity"], "Current Quantity");
            decimal usage = Number(Request.Form["Utilization"], "Contractual Usage", false);
            decimal amount = Number(Request.Form["InvoiceAmount"], "Amount Charge + Tax", false);
            decimal difference = Number(Request.Form["Difference"], "Difference", true);
            DateTime billing = Date(Request.Form["BillingDate"], "Billing Date");
            DateTime from = Date(Request.Form["EffectiveFrom"], "Effective From");
            DateTime to = Date(Request.Form["EffectiveTo"], "Effective To");
            if (from > to) throw new ArgumentException("Effective To must be on or after Effective From.");
            string invoice = (Request.Form["InvoiceNo"] ?? "").Trim();
            string remark = (Request.Form["Remark"] ?? "").Trim();
            string card = (Request.Form["CreditCard"] ?? "").Trim();
            if (invoice.Length == 0 || invoice.Length > 100 || remark.Length > 5000)
                throw new ArgumentException("Enter an invoice number up to 100 characters and a remark up to 5,000 characters.");
            HttpPostedFile file = Request.Files["InvoiceFile"];
            if (file == null || string.IsNullOrEmpty(file.FileName) || file.ContentLength <= 0)
                throw new ArgumentException("Choose an invoice attachment.");
            if (file.ContentLength > 10 * 1024 * 1024 || !Regex.IsMatch(file.FileName, @"\.(pdf|png|jpe?g|docx?|xlsx?)$", RegexOptions.IgnoreCase))
                throw new ArgumentException("Choose a PDF, image, Word, or Excel file up to 10 MB.");

            var master = new bllMaster();
            if (!Cards(master).Contains(card, StringComparer.OrdinalIgnoreCase))
                throw new ArgumentException("Select a valid credit card.");
            if (!LoadProducts(master, billing).AsEnumerable().Any(row => Convert.ToInt32(row["HeaderID"]) == id &&
                Text(row, "Header") == Request.Form["Header"] && Text(row, "DomainName") == Request.Form["Domain"] &&
                Text(row, "Product") != ""))
                throw new ArgumentException("Select a valid Header, Domain, and Product for the billing month.");

            string savedPath = null;
            bool committed = false;
            try
            {
                string attachment;
                try { attachment = InvoiceVerification.StoreInvoiceFile(Context, file, billing, id, out savedPath); }
                catch (InvalidOperationException ex) { throw new ArgumentException(ex.Message, ex); }
                var htParam = new Hashtable
                {
                    { "HeaderID", id }, { "Month", billing.ToString("MMMM", Culture) },
                    { "Year", billing.ToString("yyyy", Culture) }, { "Remark", remark },
                    { "InvoiceNo", invoice }, { "InvoiceAmount", amount.ToString(Culture) },
                    { "Attachment", attachment }, { "Utilization", usage.ToString(Culture) },
                    { "Difference", difference.ToString(Culture) }, { "CreditCard", card },
                    { "BillingDate", billing }, { "AddedBy", user }
                };
                using (var db = new SqlConnection(SQLHelper.ConnectionString))
                {
                    db.Open();
                    using (var tx = db.BeginTransaction(IsolationLevel.Serializable))
                    {
                        // Lock the header before the existing monthly upsert checks whether the month exists.
                        using (var cmd = new SqlCommand("SELECT HeaderID FROM dbo.CCInvoiceHeaders WITH (UPDLOCK,HOLDLOCK) WHERE HeaderID=@ID", db, tx))
                        {
                            cmd.Parameters.Add("@ID", SqlDbType.Int).Value = id;
                            if (cmd.ExecuteScalar() == null) throw new ArgumentException("The selected product is no longer available.");
                        }
                        if (master.InsertCCInvoiceMonthlyData(htParam, tx) <= 0)
                            throw new InvalidOperationException("The monthly invoice procedure did not save the invoice.");
                        using (var cmd = new SqlCommand(@"UPDATE dbo.CCInvoiceMonthlyData SET Quantity=@Quantity,
ReconciliationEffectiveFrom=@EffectiveFrom, ReconciliationEffectiveTo=@EffectiveTo
WHERE HeaderID=@ID AND [Month]=@Month AND [Year]=@Year", db, tx))
                        {
                            cmd.Parameters.Add("@ID", SqlDbType.Int).Value = id;
                            cmd.Parameters.Add("@Month", SqlDbType.NVarChar, 100).Value = htParam["Month"];
                            cmd.Parameters.Add("@Year", SqlDbType.NVarChar, 100).Value = htParam["Year"];
                            cmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = quantity;
                            cmd.Parameters.Add("@EffectiveFrom", SqlDbType.Date).Value = from;
                            cmd.Parameters.Add("@EffectiveTo", SqlDbType.Date).Value = to;
                            if (cmd.ExecuteNonQuery() != 1)
                                throw new InvalidOperationException("The monthly invoice record is missing or duplicated.");
                        }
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

        private static DataTable LoadProducts(bllMaster master, DateTime date)
        {
            return master.GetAllInvoiceHeaders(date.ToString("MMMM", Culture), date.ToString("yyyy", Culture));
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
