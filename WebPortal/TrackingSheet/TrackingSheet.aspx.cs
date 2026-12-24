using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.Services;
using WebPortal.App_Code;
using WebPortal.App_Code.BLL;
using WebPortal.App_Code.Class;
using WebPortal.App_Code.DAL;

namespace WebPortal.TrackingSheet
{
    public partial class TrackingSheetPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e) { }
        [WebMethod] public static string GetProjects() { return OLTrackingWeb.Json(new bllOLTracking().GetProjectsByUser(OLTrackingWeb.UserId)); }
        [WebMethod] public static string GetCurrentPseudoName() { return EmployeeInfo.Current == null ? string.Empty : EmployeeInfo.Current.PseudoName; }
        [WebMethod] public static string GetDeals(int projectId) { return OLTrackingWeb.Json(new bllOLTracking().GetSourceDeals(projectId, OLTrackingWeb.UserId)); }
        [WebMethod] public static string GetFlow(int projectId, string dealNumber) { return OLTrackingWeb.Json(new bllOLTracking().GetEffectiveProcessFlow(projectId, dealNumber)); }
        [WebMethod] public static string GetHoldReasons() { return OLTrackingWeb.Json(new bllOLTracking().GetHoldReasons(false)); }
        [WebMethod] public static string GetOverdueProcesses() { return OLTrackingWeb.Json(new bllOLTracking().GetOverdueProcesses(OLTrackingWeb.UserId)); }
        [WebMethod] public static string AcknowledgeOverdueProcesses(long[] assignmentIds) { return OLTrackingWeb.Ok(new bllOLTracking().AcknowledgeOverdueProcesses(assignmentIds, OLTrackingWeb.UserId)); }
        [WebMethod]
        public static CompletionTimeValidationResult ValidateCompletionTime(long assignmentId)
        {
            DataTable table = new bllOLTracking().GetCompletionTimeValidation(assignmentId, OLTrackingWeb.UserId);
            if (table.Rows.Count == 0) return new CompletionTimeValidationResult { Allowed = true };
            DataRow row = table.Rows[0];
            int? minimum = row["MinCompletionMinutes"] == DBNull.Value ? (int?)null : Convert.ToInt32(row["MinCompletionMinutes"]);
            int elapsed = Convert.ToInt32(row["ElapsedMinutes"]), remaining = Convert.ToInt32(row["RemainingMinutes"]);
            return new CompletionTimeValidationResult
            {
                Allowed = !minimum.HasValue || remaining <= 0,
                ProcessName = Convert.ToString(row["ProcessName"]), MinimumMinutes = minimum, ElapsedMinutes = elapsed, RemainingMinutes = remaining,
                Message = !minimum.HasValue || remaining <= 0 ? string.Empty : "Process cannot be completed yet. Minimum processing time for " + Convert.ToString(row["ProcessName"]) + " is " + minimum.Value + " minutes. Elapsed Time: " + elapsed + " minutes. Remaining Time: " + remaining + " minutes."
            };
        }
        [WebMethod]
        public static ProcessEntryMode GetProcessEntryMode(int projectId, string dealNumber, int processId)
        {
            DataTable flow = new bllOLTracking().GetEffectiveProcessFlow(projectId, dealNumber);
            foreach (DataRow row in flow.Rows)
            {
                if (Convert.ToInt32(row["ProcessID"]) != processId) continue;
                return new ProcessEntryMode
                {
                    IsTrackingSheetProcess = Convert.ToBoolean(row["IsTrackingSheetProcess"]),
                    ProductivityType = Convert.ToString(row["ProductivityType"])
                };
            }
            throw new ArgumentException("The selected process is not configured for this Project and Deal.");
        }
        [WebMethod]
        public static AvailableLoanResult GetAvailableLoan(int projectId, string dealNumber, int processId, string processName)
        {
            System.Data.DataTable available = new bllOLTracking().GetAvailableLoan(projectId, dealNumber, processId, processName, OLTrackingWeb.UserId);
            if (available.Rows.Count == 0)
                return new AvailableLoanResult { LoanNumber = string.Empty, DealNumber = dealNumber ?? string.Empty };
            return new AvailableLoanResult
            {
                LoanNumber = Convert.ToString(available.Rows[0]["LoanNumber"]),
                DealNumber = Convert.ToString(available.Rows[0]["DealNumber"])
            };
        }
        [WebMethod]
        public static string GetAvailableLoans(int projectId, string dealNumber, int processId, string processName)
        {
            return OLTrackingWeb.Json(new bllOLTracking().GetAvailableLoans(projectId, dealNumber, processId, processName, OLTrackingWeb.UserId));
        }
        [WebMethod]
        public static TrackingActionResult Allocate(int projectId, int processId, string loanNumber, string dealNumber)
        {
            try
            {
                bllOLTracking tracking = new bllOLTracking();
                if (tracking.IsLoanProcessCurrentlyAllocated(loanNumber, processId))
                    return new TrackingActionResult { Success = false, Message = "This Loan Number + Process combination is already allocated to another user." };
                int assignmentId = tracking.AllocateLoan(projectId, processId, loanNumber, dealNumber, OLTrackingWeb.UserId);
                return new TrackingActionResult { Success = assignmentId > 0, Message = assignmentId > 0 ? "Loan allocated successfully." : "Unable to allocate the selected loan." };
            }
            catch (Exception exception)
            {
                return new TrackingActionResult { Success = false, Message = UserMessage(exception) };
            }
        }
        [WebMethod]
        public static string GetQueue()
        {
            bllOLTracking tracking = new bllOLTracking();
            return OLTrackingWeb.Json(AddProjectNames(tracking.GetTrackingQueue(OLTrackingWeb.UserId), tracking));
        }
        [WebMethod]
        public static string GetNonTrackingPendingLoans(int projectId, string dealNumber, int processId)
        {
            string pseudoName = EmployeeInfo.Current == null ? string.Empty : EmployeeInfo.Current.PseudoName;
            return OLTrackingWeb.Json(new bllOLTracking().GetNonTrackingPendingLoans(projectId, dealNumber, processId,
                OLTrackingWeb.UserId, pseudoName));
        }
        [WebMethod]
        public static TrackingActionResult StartNonTrackingLoan(int projectId, int processId, string loanNumber, string dealNumber, long assignmentId)
        {
            try
            {
                bllOLTracking tracking = new bllOLTracking();
                assignmentId = tracking.StartNonTrackingLoan(projectId, processId, loanNumber, dealNumber,
                    assignmentId, OLTrackingWeb.UserId);
                return new TrackingActionResult { Success = true, Message = "Loan started successfully.", AssignmentID = assignmentId };
            }
            catch (Exception exception)
            {
                return new TrackingActionResult { Success = false, Message = UserMessage(exception) };
            }
        }
        [WebMethod]
        public static TrackingActionResult SubmitHourlyProductivity(int projectId, int processId, string dealNumber, int hours, int minutes)
        {
            try
            {
                if (hours < 0 || hours > 24 || minutes < 0 || minutes > 59 || hours * 60 + minutes < 1 || (hours == 24 && minutes > 0))
                    return new TrackingActionResult { Success = false, Message = "Enter a duration between 00:01 and 24:00." };
                long assignmentId = new bllOLTracking().SubmitHourlyProductivity(projectId, processId, dealNumber,
                    hours * 60 + minutes, OLTrackingWeb.UserId);
                return new TrackingActionResult { Success = assignmentId > 0, AssignmentID = assignmentId, Message = "Hourly productivity submitted successfully." };
            }
            catch (Exception exception)
            {
                return new TrackingActionResult { Success = false, Message = UserMessage(exception) };
            }
        }
        [WebMethod] public static string GetDailyProcesses() { return OLTrackingWeb.Json(new bllOLTracking().GetUserDailyProcesses(OLTrackingWeb.UserId)); }
        [WebMethod]
        public static TrackingActionResult StartLoan(long assignmentId)
        {
            try
            {
                new bllOLTracking().StartLoan(assignmentId, OLTrackingWeb.UserId);
                return new TrackingActionResult { Success = true, Message = "Loan marked In Process." };
            }
            catch (Exception exception)
            {
                return new TrackingActionResult { Success = false, Message = UserMessage(exception) };
            }
        }
        [WebMethod]
        public static TrackingActionResult HoldLoan(long assignmentId, string holdReason)
        {
            try
            {
                if (!new bllOLTracking().IsActiveHoldReason(holdReason))
                    return new TrackingActionResult { Success = false, Message = "Please select a valid hold reason." };
                new bllOLTracking().HoldLoan(assignmentId, holdReason, OLTrackingWeb.UserId);
                return new TrackingActionResult { Success = true, Message = "Loan placed on hold successfully." };
            }
            catch (Exception exception)
            {
                return new TrackingActionResult { Success = false, Message = UserMessage(exception) };
            }
        }
        [WebMethod]
        public static TrackingActionResult ResumeLoan(long assignmentId)
        {
            try
            {
                new bllOLTracking().ResumeLoan(assignmentId, OLTrackingWeb.UserId);
                return new TrackingActionResult { Success = true, Message = "Loan resumed successfully." };
            }
            catch (Exception exception)
            {
                return new TrackingActionResult { Success = false, Message = UserMessage(exception) };
            }
        }
        [WebMethod]
        public static TrackingActionResult CompleteLoan(long assignmentId, string remark, string[] feedbacks)
        {
            try
            {
                new bllOLTracking().CompleteLoan(assignmentId, remark, feedbacks, OLTrackingWeb.UserId);
                return new TrackingActionResult { Success = true, Message = "Loan completed successfully." };
            }
            catch (Exception exception)
            {
                return new TrackingActionResult { Success = false, Message = UserMessage(exception) };
            }
        }
        [WebMethod]
        public static TrackingActionResult SkipLoan(long assignmentId, string remark)
        {
            try
            {
                new bllOLTracking().SkipLoan(assignmentId, remark, OLTrackingWeb.UserId);
                return new TrackingActionResult { Success = true, Message = "Process skipped successfully." };
            }
            catch (Exception exception)
            {
                return new TrackingActionResult { Success = false, Message = UserMessage(exception) };
            }
        }
        [WebMethod]
        public static string GetFeedbackDefaults(long assignmentId)
        {
            return OLTrackingWeb.Json(new bllOLTracking().GetFeedbackDefaults(assignmentId, OLTrackingWeb.UserId, EmployeeInfo.Current.PseudoName));
        }
        [WebMethod]
        public static bool GetCompletionFeedbackRequirement(long assignmentId)
        {
            return new bllOLTracking().GetCompletionFeedbackRequirement(assignmentId, OLTrackingWeb.UserId);
        }
        [WebMethod]
        public static List<FeedbackListItem> GetFeedbackCategories()
        {
            return FeedbackList("usp_WBT_TrackingSheet_ErrorCategory", null, "ErrorId", "Type");
        }
        [WebMethod]
        public static List<FeedbackListItem> GetFeedbackSubcategories(int categoryId)
        {
            SqlParameter parameter = new SqlParameter("@Id", SqlDbType.BigInt) { Value = categoryId };
            return FeedbackList("usp_WBT_TrackingSheet_ErrorSuvCategory", parameter, "ErrorSubId", "SubType");
        }
        [WebMethod]
        public static FeedbackSaveResult SaveFeedback(TrackingFeedbackModel model)
        {
            try
            {
                int userId = OLTrackingWeb.UserId;
                string validation = ValidateFeedback(model, userId);
                if (validation.Length > 0) return new FeedbackSaveResult { Success = false, Message = validation };

                DataTable saved = new bllOLTracking().SaveFeedbackForTargets(model.AssignmentID, model.TargetAssignmentIDs,
                    model.FeedbackBy, model.ErrorType, model.CategoryID, model.Category, model.SubcategoryID,
                    model.Subcategory, model.Severity, model.ErrorField, model.Screen, model.FeedbackType, model.Error,
                    model.ShouldBe, model.Remark, userId);
                int savedTargetCount = saved.Rows.Count == 0 ? 0 : Convert.ToInt32(saved.Rows[0]["SavedTargetCount"]);
                return new FeedbackSaveResult
                {
                    Success = saved.Rows.Count > 0,
                    Message = savedTargetCount == 1 ? "Feedback added against the selected process user." :
                        "Feedback added against " + savedTargetCount + " selected process users.",
                    FeedbackID = saved.Rows.Count == 0 ? 0 : Convert.ToInt64(saved.Rows[0]["FeedbackID"]),
                    FeedbackCount = saved.Rows.Count == 0 ? 0 : Convert.ToInt32(saved.Rows[0]["FeedbackCount"]),
                    SavedTargetCount = savedTargetCount
                };
            }
            catch (Exception exception)
            {
                return new FeedbackSaveResult { Success = false, Message = UserMessage(exception) };
            }
        }
        [WebMethod] public static string GetDailyStatus(int processId, string fromDate, string toDate)
        {
            DateTime parsed; DateTime? from = DateTime.TryParseExact(fromDate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out parsed) ? parsed : (DateTime?)null;
            DateTime? to = DateTime.TryParseExact(toDate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out parsed) ? parsed : (DateTime?)null;
            bllOLTracking tracking = new bllOLTracking();
            return OLTrackingWeb.Json(AddProjectNames(tracking.GetUserDailyStatus(OLTrackingWeb.UserId, processId, from, to), tracking));
        }

        private static DataTable AddProjectNames(DataTable rows, bllOLTracking tracking)
        {
            if (rows == null || !rows.Columns.Contains("ProjectID")) return rows;

            if (!rows.Columns.Contains("ProjectName"))
                rows.Columns.Add("ProjectName", typeof(string));

            DataTable projects = tracking.GetProjectsByUser(OLTrackingWeb.UserId);
            Dictionary<int, string> names = new Dictionary<int, string>();
            if (projects.Columns.Contains("ProjectID") && projects.Columns.Contains("ProjectName"))
            {
                foreach (DataRow project in projects.Rows)
                {
                    int projectId;
                    if (int.TryParse(Convert.ToString(project["ProjectID"]), out projectId))
                        names[projectId] = Convert.ToString(project["ProjectName"]);
                }
            }

            foreach (DataRow row in rows.Rows)
            {
                int projectId;
                string projectName;
                if (int.TryParse(Convert.ToString(row["ProjectID"]), out projectId) && names.TryGetValue(projectId, out projectName))
                    row["ProjectName"] = projectName;
                else
                    row["ProjectName"] = Convert.ToString(row["ProjectID"]);
            }
            return rows;
        }

        private static string UserMessage(Exception exception)
        {
            SqlException sqlException = FindSqlException(exception);
            if (sqlException == null)
                return "The requested action could not be completed. Please try again.";

            switch (sqlException.Number)
            {
                case 2812: return "The completion service is not installed. Please contact the administrator.";
                case 50110: return "You already have two Pending/In Process loans. Complete or place one on hold before allocating another.";
                case 50111: return "The selected process is no longer available in this project's process flow.";
                case 50112: return "This Loan Number + Process combination is already allocated to another user or has already been completed.";
                case 50113: return "The required previous process has not been completed for this loan.";
                case 50120: return "This loan is no longer available in your Pending queue.";
                case 50121: return "A completion remark is required.";
                case 50122: return "This assignment is no longer available in your queue.";
                case 50123: return "Feedback is mandatory before completing this process.";
                case 50124: return "Feedback cannot be added because this loan is no longer in your queue.";
                case 50125: return "This loan is not currently on hold.";
                case 50126: return "Please select an active Hold Reason.";
                case 50127: return "Resume the loan before completing it.";
                case 50128: return "One or more selected loans are no longer eligible.";
                case 50129: return "You already have two Pending/In Process loans. Complete or hold one before resuming this loan.";
                case 50130: return "Select one or two loans.";
                case 50131: return "The selected user is not configured for this project.";
                case 50132: return "Another loan is already In Process. Place it on Hold or complete it before starting another loan.";
                case 50137: return "This process is mandatory and cannot be skipped.";
                case 50138: return "The selected process uses the standard Tracking Sheet workflow.";
                case 50143: return "All configured Eligible After Process(es) must be completed before this loan can be allocated.";
                case 50147: return "Please select at least one Previous Process.";
                case 50148: return "One or more selected Previous Processes are not completed or are not allowed by the feedback routing configuration. Refresh and try again.";
                case 50149: return "Feedback must be added against every configured Previous Process user before completing the loan.";
                case 50150: return sqlException.Message;
                case 50160: return "This loan is on manager hold and cannot be processed until it is resumed.";
                case 50151: return "Min and Max Completion Minutes must be 0 or greater.";
                case 50152: return "Maximum completion time cannot be less than the minimum completion time.";
                case 2601:
                case 2627:
                    if (sqlException.Message.IndexOf("UX_OLTracking_Assignment_LoanProcess", StringComparison.OrdinalIgnoreCase) >= 0)
                        return "This Loan Number + Process combination is already allocated to another user.";
                    if (sqlException.Message.IndexOf("UX_OLTracking_Assignment_OneInProcessPerUser", StringComparison.OrdinalIgnoreCase) >= 0)
                        return "Another loan is already In Process. Place it on Hold or complete it before starting another loan.";
                    return "The selected record already exists and cannot be added again.";
                default:
                    // SQL errors raised by the Tracking Sheet procedures use custom
                    // error numbers and contain messages intended for the user.  Do
                    // not hide a newly added validation rule behind the generic
                    // refresh-page banner.
                    if (sqlException.Number >= 50000 && !string.IsNullOrWhiteSpace(sqlException.Message))
                        return sqlException.Message;
                    return "The requested action could not be completed. Please refresh the page and try again.";
            }
        }

        private static SqlException FindSqlException(Exception exception)
        {
            while (exception != null)
            {
                SqlException sqlException = exception as SqlException;
                if (sqlException != null) return sqlException;
                exception = exception.InnerException;
            }
            return null;
        }

        private static List<FeedbackListItem> FeedbackList(string procedure, SqlParameter parameter, string valueColumn, string textColumn)
        {
            SqlCommand command = SQLHelper.GetCommand(CommandType.StoredProcedure, procedure);
            if (parameter != null) command.Parameters.Add(parameter);
            DataTable table = SQLHelper.ExecuteDataTableCmd(command);
            List<FeedbackListItem> result = new List<FeedbackListItem>();
            foreach (DataRow row in table.Rows)
                result.Add(new FeedbackListItem { Value = Convert.ToString(row[valueColumn]), Text = Convert.ToString(row[textColumn]) });
            return result;
        }

        private static string ValidateFeedback(TrackingFeedbackModel model, int userId)
        {
            if (model == null) return "Invalid feedback data.";
            if (model.TargetAssignmentIDs == null || model.TargetAssignmentIDs.Length == 0) return "Please select at least one Previous Process.";
            if (string.IsNullOrWhiteSpace(model.ErrorType)) return "Please enter Error Type.";
            if (model.CategoryID <= 0 || string.IsNullOrWhiteSpace(model.Category)) return "Please select Category.";
            if (model.SubcategoryID <= 0 || string.IsNullOrWhiteSpace(model.Subcategory)) return "Please select Subcategory.";
            if (string.IsNullOrWhiteSpace(model.Severity)) return "Please select Severity.";
            if (!model.Severity.Equals("No Error", StringComparison.OrdinalIgnoreCase) &&
                !model.Severity.Equals("Critical", StringComparison.OrdinalIgnoreCase) &&
                !model.Severity.Equals("Non-Critical", StringComparison.OrdinalIgnoreCase)) return "Please select a valid Severity.";
            if (string.IsNullOrWhiteSpace(model.ErrorField)) return "Please enter Error Field.";
            if (string.IsNullOrWhiteSpace(model.Screen)) return "Please enter Screen.";
            if (string.IsNullOrWhiteSpace(model.FeedbackType)) return "Please enter Feedback Type.";
            if (string.IsNullOrWhiteSpace(model.Error)) return "Please enter Finding.";
            if (string.IsNullOrWhiteSpace(model.ShouldBe)) return "Please enter RCA.";
            if (model.Severity.Equals("No Error", StringComparison.OrdinalIgnoreCase))
            {
                string configuredCategory = GetConfiguredNoErrorCategory(model.AssignmentID, userId);
                if (!string.IsNullOrEmpty(configuredCategory) &&
                    (!model.Category.Equals(configuredCategory, StringComparison.OrdinalIgnoreCase) ||
                     !model.Subcategory.Equals(configuredCategory, StringComparison.OrdinalIgnoreCase)))
                    return "No Error feedback must use the configured " + configuredCategory + " defaults.";

                if (model.ErrorField != "NA" || model.Screen != "NA" || model.ErrorType != "NA" ||
                    model.FeedbackType != "NA" || model.Error != "No Error" || model.ShouldBe != "No Error")
                    return "No Error feedback must use the configured default values.";
            }
            return string.Empty;
        }

        private static string GetConfiguredNoErrorCategory(long assignmentId, int userId)
        {
            DataSet defaults = new bllOLTracking().GetFeedbackDefaults(assignmentId, userId, string.Empty);
            if (defaults.Tables.Count <= 4 || defaults.Tables[4].Rows.Count == 0) return string.Empty;

            string configuredCategory = string.Empty;
            foreach (DataRow row in defaults.Tables[4].Rows)
            {
                string processCategory = GetNoErrorCategoryForProcess(Convert.ToString(row["ProcessName"]));
                if (string.IsNullOrEmpty(processCategory) ||
                    (!string.IsNullOrEmpty(configuredCategory) &&
                     !configuredCategory.Equals(processCategory, StringComparison.OrdinalIgnoreCase)))
                    return string.Empty;
                configuredCategory = processCategory;
            }
            return configuredCategory;
        }

        private static string GetNoErrorCategoryForProcess(string processName)
        {
            string code = (processName ?? string.Empty).ToUpperInvariant()
                .Replace("&", "N").Replace(" ", string.Empty).Replace("-", string.Empty).Replace("_", string.Empty);
            if (code == "SSREVIEW" || code == "SSQC" || code == "SSREVIEWANDSSQC") return "Servicing";
            if (code == "CNCREVIEW" || code == "CNCQC" || code == "CNCREVIEWANDCNCQC") return "Compliance";
            return string.Empty;
        }
    }

    public sealed class AvailableLoanResult
    {
        public string LoanNumber { get; set; }
        public string DealNumber { get; set; }
    }
    public sealed class ProcessEntryMode
    {
        public bool IsTrackingSheetProcess { get; set; }
        public string ProductivityType { get; set; }
    }
    public sealed class CompletionTimeValidationResult
    {
        public bool Allowed { get; set; }
        public string ProcessName { get; set; }
        public int? MinimumMinutes { get; set; }
        public int ElapsedMinutes { get; set; }
        public int RemainingMinutes { get; set; }
        public string Message { get; set; }
    }

    public class TrackingActionResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public long AssignmentID { get; set; }
    }

    public sealed class FeedbackListItem { public string Value { get; set; } public string Text { get; set; } }
    public sealed class FeedbackSaveResult : TrackingActionResult
    {
        public long FeedbackID { get; set; }
        public int FeedbackCount { get; set; }
        public int SavedTargetCount { get; set; }
    }
    public sealed class TrackingFeedbackModel
    {
        public long AssignmentID { get; set; }
        public long[] TargetAssignmentIDs { get; set; }
        public string MarkedTo { get; set; }
        public string ErrorBy { get; set; }
        public string FeedbackBy { get; set; }
        public string ErrorType { get; set; }
        public int CategoryID { get; set; }
        public string Category { get; set; }
        public int SubcategoryID { get; set; }
        public string Subcategory { get; set; }
        public string Severity { get; set; }
        public string ErrorField { get; set; }
        public string Screen { get; set; }
        public string FeedbackType { get; set; }
        public string Error { get; set; }
        public string ShouldBe { get; set; }
        public string Remark { get; set; }
        public string DateReviewed { get; set; }
    }
}
