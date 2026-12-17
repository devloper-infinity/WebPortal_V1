using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Services;
using System.Web.UI;
using WebPortal.App_Code.BLL;
using WebPortal.App_Code.Class;

namespace WebPortal.Admin
{
    public partial class UserFeedbackStatus : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            long feedbackId;
            string subdomain = NormalizeSubdomain(Request.QueryString["s"]);
            if (!long.TryParse(Request.QueryString["FID"], NumberStyles.None, CultureInfo.InvariantCulture, out feedbackId) || feedbackId <= 0 || subdomain == null)
            {
                RedirectToFeedbackList();
                return;
            }

            try
            {
                DataTable details = new bllMaster().GetFeedbackDetailsByID_NewFormat(checked((int)feedbackId), subdomain);
                if (details == null || details.Rows.Count != 1)
                {
                    RedirectToFeedbackList();
                    return;
                }

                hfFeedbackID.Value = feedbackId.ToString(CultureInfo.InvariantCulture);
                hfSubdomain.Value = subdomain;
                hfFeedbackRecord.Value = SerializeRows(details);
                hfIsOnshoreReviewer.Value = EmployeeInfo.Current != null && EmployeeInfo.Current.EmployeeID == 10313 ? "1" : "0";
            }
            catch (Exception exception)
            {
                System.Diagnostics.Trace.TraceError("UserFeedbackStatus page load failed: {0}", exception);
                RedirectToFeedbackList();
            }
        }

        private void RedirectToFeedbackList()
        {
            Response.Redirect(ResolveUrl("~/Admin/UserFeedback.aspx"), false);
            Context.ApplicationInstance.CompleteRequest();
        }

        [WebMethod]
        public static string GetFeedbackHistory(int feedbackId, string subdomain)
        {
            string normalizedSubdomain = NormalizeSubdomain(subdomain);
            if (feedbackId <= 0 || normalizedSubdomain == null)
                throw new ArgumentException("Invalid feedback reference.");

            DataTable history = new bllMaster().GetCreditAndServicingFeedbackHistory(feedbackId, normalizedSubdomain);
            return SerializeRows(history);
        }

        [WebMethod]
        public static SubmitFeedbackResult SubmitFeedback(int feedbackId, string subdomain, string feedbackStatus, string remark)
        {
            string normalizedSubdomain = NormalizeSubdomain(subdomain);
            if (feedbackId <= 0 || normalizedSubdomain == null)
                return SubmitFeedbackResult.Fail("The feedback reference is invalid. Reload the feedback and try again.");
            if (normalizedSubdomain != "C")
                return SubmitFeedbackResult.Fail("Saving feedback status is currently available only for Credit records.");

            string userIdText = HttpContext.Current != null && HttpContext.Current.User != null && HttpContext.Current.User.Identity != null
                ? HttpContext.Current.User.Identity.Name : null;
            int userId;
            if (!int.TryParse(userIdText, NumberStyles.Integer, CultureInfo.InvariantCulture, out userId) || userId <= 0)
                return SubmitFeedbackResult.Fail("Your login could not be verified. Sign in again and retry.");

            feedbackStatus = (feedbackStatus ?? String.Empty).Trim();
            if (!String.Equals(feedbackStatus, "Agree", StringComparison.Ordinal) && !String.Equals(feedbackStatus, "Disagree", StringComparison.Ordinal))
                return SubmitFeedbackResult.Fail("Select Agree or Disagree for Feedback Status.");
            try
            {
                // Re-read immutable values on the server. Never accept loan/reviewer/quality-control values from the browser.
                DataTable details = new bllMaster().GetFeedbackDetailsByID_NewFormat(feedbackId, normalizedSubdomain);
                if (details == null || details.Rows.Count != 1)
                    return SubmitFeedbackResult.Fail("This feedback record no longer exists. Return to the feedback list and reload it.");

                DataRow current = details.Rows[0];
                string severity = Value(current, "Severity");
                if (!String.Equals(severity, "No Error", StringComparison.OrdinalIgnoreCase) && String.IsNullOrWhiteSpace(remark))
                    return SubmitFeedbackResult.Fail("Enter Remark.");

                Hashtable values = new Hashtable();
                values["FeedbackID"] = feedbackId;
                values["Remark"] = Clean(remark);
                values["FeedbackStatus"] = feedbackStatus;
                values["UpdatedBy"] = userId;

                int savedId = new bllMaster().UpdateImportedFeedback_UserFeedbackStatus(values);
                return savedId > 0
                    ? SubmitFeedbackResult.Ok("Feedback status saved successfully.")
                    : SubmitFeedbackResult.Fail("The feedback was not saved. Your entries are still available; please retry.");
            }
            catch (Exception exception)
            {
                System.Diagnostics.Trace.TraceError("UserFeedbackStatus submit failed for FeedbackID {0}: {1}", feedbackId, exception);
                return SubmitFeedbackResult.Fail("Unable to save feedback right now. Your entries are still available; please retry.");
            }
        }

        private static string NormalizeSubdomain(string value)
        {
            if (String.Equals(value, "C", StringComparison.OrdinalIgnoreCase) || String.Equals(value, "Credit", StringComparison.OrdinalIgnoreCase)) return "C";
            if (String.Equals(value, "S", StringComparison.OrdinalIgnoreCase) || String.Equals(value, "Servicing", StringComparison.OrdinalIgnoreCase)) return "S";
            return null;
        }

        private static string Value(DataRow row, string name)
        {
            return row.Table.Columns.Contains(name) && row[name] != DBNull.Value ? Convert.ToString(row[name], CultureInfo.InvariantCulture) : String.Empty;
        }

        private static string Clean(string value) { return String.IsNullOrWhiteSpace(value) ? null : value.Trim(); }

        private static string SerializeRows(DataTable table)
        {
            var rows = new List<Dictionary<string, object>>();
            if (table != null)
                foreach (DataRow row in table.Rows)
                {
                    var values = new Dictionary<string, object>();
                    foreach (DataColumn column in table.Columns)
                        values[column.ColumnName] = row[column] == DBNull.Value ? null : row[column];
                    rows.Add(values);
                }
            var serializer = new JavaScriptSerializer { MaxJsonLength = Int32.MaxValue };
            return serializer.Serialize(rows);
        }

        public sealed class SubmitFeedbackResult
        {
            public bool Success { get; set; }
            public string Message { get; set; }
            public static SubmitFeedbackResult Ok(string message) { return new SubmitFeedbackResult { Success = true, Message = message }; }
            public static SubmitFeedbackResult Fail(string message) { return new SubmitFeedbackResult { Success = false, Message = message }; }
        }
    }
}
