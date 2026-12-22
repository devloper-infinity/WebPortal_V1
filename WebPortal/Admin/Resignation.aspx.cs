using AjaxControlToolkit.HTMLEditor.ToolbarButton;
using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using DocumentFormat.OpenXml.Spreadsheet;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Reflection;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using WebPortal.App_Code;
using WebPortal.App_Code.BLL;
using WebPortal.App_Code.Class;
using static WebPortal.Admin.ResponsibilityDelegation;
using DataTable = System.Data.DataTable;

namespace WebPortal.Admin
{
    public partial class Resignation : System.Web.UI.Page
    {
        bllMaster bllMaster = new bllMaster();
        static string NewFileName = "";

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                ShowTabsByRights();
                HttpContext postedContext = HttpContext.Current;
                HttpPostedFile file = postedContext.Request.Files[0];

                string name = file.FileName;
                byte[] binaryWriteArray = new byte[file.InputStream.Length];
                file.InputStream.Read(binaryWriteArray, 0,
                (int)file.InputStream.Length);

                FileInfo file_Info = new FileInfo(file.FileName);
                string ext = file_Info.Extension;


                string file_Name = Guid.NewGuid().ToString() + "_" + DateTime.Now.Day + DateTime.Now.Month + DateTime.Now.Year + ext;
                NewFileName = Server.MapPath("..//Images//" + file_Name);
                FileStream objfilestream = new FileStream(NewFileName, FileMode.Create, FileAccess.ReadWrite);
                objfilestream.Write(binaryWriteArray, 0,
                binaryWriteArray.Length);
                objfilestream.Close();
                string filename = Convert.ToString(Request.Files["fpAttachment"].FileName);
            }
            catch { }
            if (!IsPostBack)
            {
            }
            BindStep2Grid();

           // DeleteUserEmail_PendingEmails();
        }

        public void ShowTabsByRights()
        {
            int LogId = int.Parse(HttpContext.Current.User.Identity.Name.ToString());
            if (LogId == 7036)
            {
                nav2.Style.Add("display", "");
                nav3.Style.Add("display", "");
                nav4.Style.Add("display", "");
                nav5.Style.Add("display", "");
            }
            else if (LogId == 12 || LogId == 216 || LogId == 285 || LogId == 9858 || LogId == 291)
            {
                nav2.Style.Add("display", "");
                nav3.Style.Add("display", "none");
                nav4.Style.Add("display", "");
                nav5.Style.Add("display", "none");
            }
            else if (LogId == 255 || LogId == 291)
            {
                nav2.Style.Add("display", "");
                nav3.Style.Add("display", "none");
                nav4.Style.Add("display", "none");
                nav5.Style.Add("display", "none");
            }
            else if (LogId == 8082 || LogId == 8938)
            {
                nav2.Style.Add("display", "none");
                nav3.Style.Add("display", "");
                nav4.Style.Add("display", "none");
                nav5.Style.Add("display", "");
            }
            else if (LogId == 9738)
            {
                nav2.Style.Add("display", "");
                nav3.Style.Add("display", "none");
                nav4.Style.Add("display", "none");
                nav5.Style.Add("display", "none");
            }
            else
            {
                nav2.Style.Add("display", "none");
                nav3.Style.Add("display", "none");
                nav4.Style.Add("display", "none");
                nav5.Style.Add("display", "none");
            }
        }

        private static List<T> ConvertDataTable<T>(DataTable dt)
        {
            List<T> data = new List<T>();
            foreach (DataRow row in dt.Rows)
            {
                T item = GetItem<T>(row);
                data.Add(item);
            }
            return data;
        }

        private static T GetItem<T>(DataRow dr)
        {
            Type temp = typeof(T);
            T obj = Activator.CreateInstance<T>();

            foreach (DataColumn column in dr.Table.Columns)
            {
                foreach (PropertyInfo pro in temp.GetProperties())
                {
                    if (pro.Name == column.ColumnName)
                        pro.SetValue(obj, dr[column.ColumnName], null);
                    else
                        continue;
                }
            }
            return obj;
        }

        #region Step 1 - Initiate Resignation


        [WebMethod]
        public static List<Project> GetProjects()
        {
            DataTable dtProjects = new bllMaster().GetAllProject();

            List<Project> prj = new List<Project>();
            prj = ConvertDataTable<Project>(dtProjects);
            return prj;
        }

        [WebMethod]
        public static List<Process> GetProcess(int ProjectID)
        {
            DataTable dtProcess = new bllMaster().getProcess(ProjectID);
            List<Process> prc = new List<Process>();
            prc = ConvertDataTable<Process>(dtProcess);
            return prc;
        }

        [WebMethod]
        public static string GetLastWorkingDate(string FormDate, string LastWorkinDate, string ResignationType)
        {
            return new CodeGeneration().getlastdate(FormDate, LastWorkinDate, ResignationType);
        }

        [WebMethod]
        public static string GetLastLoginDate1(string Code)
        {
            return new CodeGeneration().GetLastLoginDate(Code);
        }

        [WebMethod]
        public static string getDetailsOnCheckList(string UserCode)
        {
            return new CodeGeneration().getDetailsOnCheckList(UserCode);
        }

        [WebMethod]
        public static List<Dictionary<string, object>> GetEmployeeCodes()
        {
            int EmpId = int.Parse(HttpContext.Current.User.Identity.Name.ToString());
            DataTable dt = new bllLogin().GetUserInformation(EmpId);
            DataTable dtgrd = new DataTable();
            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();

            if (dt != null && dt.Rows.Count > 0)
            {
                int isPM = new bllMaster().CheckIfPM(EmpId);
                if (isPM == 1)
                {
                    dtgrd = new bllMaster().GetAllEmployeeDetailsbyPMForInitiate(EmpId);
                }
                else
                {
                    if (Convert.ToInt32(dt.Rows[0]["WorkingBranch"]) == 5 || Convert.ToInt32(dt.Rows[0]["WorkingBranch"]) == 6)
                        dtgrd = new bllMaster().GetAllEmployeeDetailsSolForInitiate();
                    else
                        dtgrd = new bllMaster().GetAllEmployeeDetailsForInitiate();
                }
            }

            if (dtgrd != null)
            {
                foreach (DataRow dr in dtgrd.Rows)
                {
                    Dictionary<string, object> row = new Dictionary<string, object>();
                    row.Add("EmployeeID", dr["EMPID"]);
                    row.Add("Code", dr["Code"]);
                    row.Add("Name", dr["NAME"]);
                    row.Add("Text", Convert.ToString(dr["Code"]) + " : " + Convert.ToString(dr["NAME"]));
                    rows.Add(row);
                }
            }

            return rows;
        }

        [WebMethod]
        public static int InitiateResignation(int EmployeeID, string Code, string ContactNo, string Project, string Process, string ResignationType, string ResignationDate, string LastWorkingDate, string ReasonToTerminate, string Remark, string LastLoginDate, string NoOfDays)
        {
            //string filename = fpAttachment.PostedFile.FileName;
            string file = NewFileName;
            Hashtable htParam = new Hashtable();
            htParam.Add("Code", Code);
            htParam.Add("EmployeeId", EmployeeID);
            htParam.Add("ContactNo", ContactNo);
            htParam.Add("Project", Project);
            htParam.Add("Process", Process);
            htParam.Add("ResignationType", ResignationType);
            htParam.Add("ResignationDate", ResignationDate);
            if (ResignationType == "Absconding" || ResignationType == "Termination")
                htParam.Add("LastWorkingDate", LastLoginDate);
            else
                htParam.Add("LastWorkingDate", LastWorkingDate);
            htParam.Add("LastLoginDate", new CodeGeneration().GetLastLoginDate(Code));
            htParam.Add("Reasontoterminate", ReasonToTerminate);
            if (ResignationType == "Termination")
                htParam.Add("Subject", "Termination");
            else if (ResignationType == "Absconding")
                htParam.Add("Subject", "Absconding");
            else
                htParam.Add("Subject", "Resignation");
            if (file != "")
            {
                htParam.Add("Attachment", file);
            }
            else
                htParam.Add("Attachment", "");
            htParam.Add("NoofDays", NoOfDays == "" ? "0" : NoOfDays);
            htParam.Add("AddedBy", int.Parse(HttpContext.Current.User.Identity.Name.ToString()));
            string PM = new bllMaster().GetCodeFromEmployeeId(int.Parse(HttpContext.Current.User.Identity.Name.ToString()));
            htParam.Add("Remark", PM + " :: " + DateTime.Now.ToString("dd-MMM-yyyy hh:mm tt") + " :: " + Remark);
            htParam.Add("status", "Select");
            htParam.Add("UnitHeadRemark", "");
            htParam.Add("UnitHead", int.Parse("0"));
            int returnvalue = 0;
            returnvalue = new bllMaster().InitiateResignation(htParam);
            if (returnvalue > 0)
            {
                SendStep1Email(EmployeeID, Code, ResignationType, ResignationDate, LastWorkingDate, ReasonToTerminate, Remark, LastLoginDate, NoOfDays);
            }

            return returnvalue;
        }

        [WebMethod]
        public static int SendStep1Email(int EmployeeID, string Code, string ResignationType, string ResignationDate, string LastWorkingDate, string ReasonToTerminate, string Remark, string LastLoginDate, string NoOfDays)
        {
            int ReturnValue = 1;
            StringBuilder head = new StringBuilder();
            StringBuilder body = new StringBuilder();
            StringBuilder footer = new StringBuilder();

            string LocationHeadEmail = string.Empty;
            string DomainHeadEmail = string.Empty;
            string ToAddress = string.Empty;
            string ToCC = string.Empty;
            string ToBCC = string.Empty;

            DataTable dtInit = new bllLogin().GetUserInformation(int.Parse(HttpContext.Current.User.Identity.Name.ToString()));
            if (dtInit != null)
            {
                DataTable dt = new bllLogin().GetUserInformation(EmployeeID);
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        DataTable dtEmail = new bllLogin().GetUserPmDomainLocationEmailInfo(EmployeeID, "Resignation");
                        ToAddress = Convert.ToString(dtEmail.Rows[0]["ToResignation"]);
                        ToCC = Convert.ToString(dtEmail.Rows[0]["CC"]);
                        ToBCC = Convert.ToString(dtEmail.Rows[0]["BCC"]);

                        //ToAddress = "b.shubhangi@infinityinternationals.us";
                        //ToCC = "b.shubhangi@infinityinternationals.us";
                        //ToBCC = "b.shubhangi@infinityinternationals.us";

                        string locationHead = Convert.ToString(dtEmail.Rows[0]["LocationHeadName"]);
                        string domainHead = Convert.ToString(dtEmail.Rows[0]["DomainHeadName"]);
                        if (locationHead == "")
                            locationHead = domainHead;

                        string contentHeader = "";
                        if (ResignationType == "Immediate" || ResignationType == "Normal" || ResignationType == "Special")
                            contentHeader = "Resignation";
                        else
                            contentHeader = ResignationType;

                        head.Append("<!doctype html><html><head><meta charset=\"utf-8\"><meta name=\"viewport\" content=\"width=device-width,initial-scale=1\"></head><body style=\"margin:0;padding:0;background-color:#f1f5f9;color:#1e293b;text-align:left;\">");
                        body.Append("<table role=\"presentation\" width=\"100%\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" style=\"width:100%;background-color:#f1f5f9;font-family:Arial,'Helvetica Neue',sans-serif;color:#1e293b;text-align:left;\"><tr><td align=\"left\" style=\"padding:20px 16px;text-align:left;\">" +
                            "<table role=\"presentation\" width=\"680\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" style=\"width:100%;max-width:680px;background-color:#ffffff;border:1px solid #e2e8f0;border-radius:16px;overflow:hidden;\">" +
                            "<tr><td bgcolor=\"#173b70\" style=\"padding:15px 24px;background-color:#173b70;border-bottom:3px solid #2f80ed;text-align:left;\"><table role=\"presentation\" width=\"100%\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" style=\"width:100%;background-color:#173b70;\"><tr><td bgcolor=\"#173b70\" style=\"color:#bfdbfe;font-size:10px;font-weight:700;line-height:14px;letter-spacing:1.2px;text-transform:uppercase;mso-line-height-rule:exactly;\">INFINITY IPS &nbsp;/&nbsp; HRMS</td></tr><tr><td height=\"4\" bgcolor=\"#173b70\" style=\"height:4px;font-size:0;line-height:4px;mso-line-height-rule:exactly;\">&nbsp;</td></tr><tr><td bgcolor=\"#173b70\" style=\"color:#ffffff;font-size:22px;font-weight:700;line-height:27px;mso-line-height-rule:exactly;\">Resignation</td></tr></table></td></tr>" +
                            "<tr><td style=\"padding:24px 24px 18px;\"><h1 style=\"margin:0 0 10px 0;font-size:23px;line-height:31px;color:#172b4d;font-weight:600;\">" + Convert.ToString(contentHeader) + " initiated</h1><p style=\"margin:0;font-size:15px;line-height:24px;color:#52637a;\">Dear Sir/Madam,</p><p style=\"margin:8px 0 0 0;font-size:15px;line-height:24px;color:#52637a;\">The " + Convert.ToString(contentHeader).ToLower() + " process for <strong style=\"color:#25324b;\">" + Convert.ToString(dt.Rows[0]["FullName"]) + "</strong> has been initiated. The relevant employee and request details are provided below for your review.</p></td></tr>" +
                            "<tr><td style=\"padding:10px 24px 24px;\"><table role=\"presentation\" width=\"100%\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" style=\"width:100%;border:1px solid #e2e8f0;border-radius:10px;border-collapse:separate;overflow:hidden;\">" +
                            "<tr><td colspan=\"2\" style=\"padding:13px 16px;background-color:#edf4fb;border-bottom:1px solid #dfe6ef;font-size:14px;line-height:20px;font-weight:bold;color:#174a7e;\">Employee Information</td></tr>" +
                            "<tr><td width=\"38%\" style=\"padding:11px 16px;background-color:#f8fafc;border-bottom:1px solid #e6ebf1;font-size:13px;font-weight:bold;color:#52637a;\">Employee</td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;color:#25324b;\">" + Convert.ToString(Code) + " &nbsp;|&nbsp; " + Convert.ToString(dt.Rows[0]["FullName"]) + "</td></tr>" +
                            "<tr><td style=\"padding:11px 16px;background-color:#f8fafc;border-bottom:1px solid #e6ebf1;font-size:13px;font-weight:bold;color:#52637a;\">Working Branch</td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;color:#25324b;\">" + Convert.ToString(dt.Rows[0]["WorkingBranchName"]) + "</td></tr>" +
                            "<tr><td style=\"padding:11px 16px;background-color:#f8fafc;border-bottom:1px solid #e6ebf1;font-size:13px;font-weight:bold;color:#52637a;\">Joining Date</td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;color:#25324b;\">" + Convert.ToString(dt.Rows[0]["JoiningDate"]) + "</td></tr>" +
                            "<tr><td style=\"padding:11px 16px;background-color:#f8fafc;border-bottom:1px solid #e6ebf1;font-size:13px;font-weight:bold;color:#52637a;\">Job Type</td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;color:#25324b;\">" + Convert.ToString(dt.Rows[0]["JobType"]) + "</td></tr>" +
                            "<tr><td style=\"padding:11px 16px;background-color:#f8fafc;border-bottom:1px solid #e6ebf1;font-size:13px;font-weight:bold;color:#52637a;\">Domain</td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;color:#25324b;\">" + Convert.ToString(dt.Rows[0]["DomainName"]) + "</td></tr>" +
                            "<tr><td style=\"padding:11px 16px;background-color:#f8fafc;border-bottom:1px solid #e6ebf1;font-size:13px;font-weight:bold;color:#52637a;\">Department</td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;color:#25324b;\">" + Convert.ToString(dt.Rows[0]["DepartmentName"]) + "</td></tr>" +
                            "<tr><td style=\"padding:11px 16px;background-color:#f8fafc;border-bottom:1px solid #e6ebf1;font-size:13px;font-weight:bold;color:#52637a;\">Designation</td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;color:#25324b;\">" + Convert.ToString(dt.Rows[0]["DesignationName"]) + "</td></tr>" +
                            "<tr><td style=\"padding:11px 16px;background-color:#f8fafc;border-bottom:1px solid #e6ebf1;font-size:13px;font-weight:bold;color:#52637a;\">Reporting Manager</td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;color:#25324b;\">" + Convert.ToString(dt.Rows[0]["ReportingManager"]) + "</td></tr>" +
                            "<tr><td style=\"padding:11px 16px;background-color:#f8fafc;border-bottom:1px solid #e6ebf1;font-size:13px;font-weight:bold;color:#52637a;\">Domain Head</td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;color:#25324b;\">" + domainHead + "</td></tr>" +
                            "<tr><td style=\"padding:11px 16px;background-color:#f8fafc;border-bottom:1px solid #e6ebf1;font-size:13px;font-weight:bold;color:#52637a;\">Location Head</td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;color:#25324b;\">" + locationHead + "</td></tr>" +
                            "<tr><td colspan=\"2\" style=\"padding:13px 16px;background-color:#edf4fb;border-bottom:1px solid #dfe6ef;font-size:14px;line-height:20px;font-weight:bold;color:#174a7e;\">Request Details</td></tr>" +
                            "<tr><td style=\"padding:11px 16px;background-color:#f8fafc;border-bottom:1px solid #e6ebf1;font-size:13px;font-weight:bold;color:#52637a;\">Resignation Type</td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;color:#25324b;\">" + Convert.ToString(ResignationType) + "</td></tr>");
                        if (ResignationType == "Termination")
                        {
                            body.Append("<tr><td style=\"padding:11px 16px;background-color:#f8fafc;border-bottom:1px solid #e6ebf1;font-size:13px;font-weight:bold;color:#52637a;\">Notice Period</td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;color:#25324b;\"><strong>From:</strong> " + Convert.ToString(dt.Rows[0]["LastLoginDate"]) + " &nbsp;&nbsp; <strong>To:</strong> " + Convert.ToString(dt.Rows[0]["LastLoginDate"]) + " &nbsp;&nbsp; <strong>Days:</strong> " + Convert.ToString(0) + "</td></tr>");
                            body.Append("<tr><td style=\"padding:11px 16px;background-color:#f8fafc;border-bottom:1px solid #e6ebf1;font-size:13px;font-weight:bold;color:#52637a;\">Reason for Termination</td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(ReasonToTerminate) + "</td></tr>");
                            body.Append("<tr><td style=\"padding:11px 16px;background-color:#f8fafc;border-bottom:1px solid #e6ebf1;font-size:13px;font-weight:bold;color:#52637a;\">Step 1 Remark</td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dtInit.Rows[0]["Code"]) + " &nbsp;|&nbsp; " + DateTime.Now.ToString("dd-MMM-yyyy hh:mm tt") + "<br />" + Convert.ToString(Remark) + "</td></tr>");
                        }
                        else if (ResignationType == "Absconding")
                        {
                            body.Append("<tr><td style=\"padding:11px 16px;background-color:#f8fafc;border-bottom:1px solid #e6ebf1;font-size:13px;font-weight:bold;color:#52637a;\">Notice Period</td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;color:#25324b;\"><strong>From:</strong> " + Convert.ToString(dt.Rows[0]["LastLoginDate"]) + " &nbsp;&nbsp; <strong>To:</strong> " + Convert.ToString(dt.Rows[0]["LastLoginDate"]) + " &nbsp;&nbsp; <strong>Days:</strong> " + Convert.ToString(0) + "</td></tr>");
                            body.Append("<tr><td style=\"padding:11px 16px;background-color:#f8fafc;border-bottom:1px solid #e6ebf1;font-size:13px;font-weight:bold;color:#52637a;\">Step 1 Remark</td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dtInit.Rows[0]["Code"]) + " &nbsp;|&nbsp; " + DateTime.Now.ToString("dd-MMM-yyyy hh:mm tt") + "<br />" + Convert.ToString(Remark) + "</td></tr>");
                        }
                        else
                        {
                            body.Append("<tr><td style=\"padding:11px 16px;background-color:#f8fafc;border-bottom:1px solid #e6ebf1;font-size:13px;font-weight:bold;color:#52637a;\">Notice Period</td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;color:#25324b;\"><strong>From:</strong> " + Convert.ToString(ResignationDate) + " &nbsp;&nbsp; <strong>To:</strong> " + Convert.ToString(LastWorkingDate) + " &nbsp;&nbsp; <strong>Days:</strong> " + Convert.ToString(NoOfDays) + "</td></tr>");
                            body.Append("<tr><td style=\"padding:11px 16px;background-color:#f8fafc;border-bottom:1px solid #e6ebf1;font-size:13px;font-weight:bold;color:#52637a;\">Step 1 Remark</td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dtInit.Rows[0]["Code"]) + " &nbsp;|&nbsp; " + DateTime.Now.ToString("dd-MMM-yyyy hh:mm tt") + "<br />" + Convert.ToString(Remark) + "</td></tr>");
                        }
                        body.Append("<tr><td style=\"padding:11px 16px;background-color:#f8fafc;font-size:13px;font-weight:bold;color:#52637a;\">Latest Login Date</td><td style=\"padding:11px 16px;font-size:13px;color:#25324b;\">" + Convert.ToString(dt.Rows[0]["LastLoginDate"]) + "</td></tr>" +
                        "</table>" +
                        "<p style=\"margin:26px 0 0;color:#475569;font-size:13px;line-height:20px;\">Regards,<br><strong style=\"color:#0f172a;\">Infinity IPS</strong></p></td></tr>" +
                        "<tr><td style=\"padding:18px 32px;background-color:#f8fafc;border-top:1px solid #e2e8f0;color:#94a3b8;font-size:11px;line-height:17px;text-align:center;\">This is an automated notification from HRMS. Please do not reply to this email.</td></tr>" +
                        "</table></td></tr></table>");
                        footer.Append("</body></html>");

                        string Pass = new bllMaster().GetPassword("ackdata");

                        MailMessage mail = new MailMessage();
                        mail.From = new MailAddress("ack@infinity-data.com", "HRMS", System.Text.Encoding.UTF8);
                        mail.To.Add(ToAddress);
                        mail.CC.Add(ToCC);
                        mail.Bcc.Add(ToBCC);

                        mail.Subject = "Step 1:- " + Convert.ToString(contentHeader) + " has been initiated - User " + Convert.ToString(Code);
                        mail.Body = head.ToString() + body.ToString() + footer.ToString();
                        mail.IsBodyHtml = true;

                        mail.Priority = System.Net.Mail.MailPriority.High;
                        SmtpClient client = new SmtpClient();
                        client.UseDefaultCredentials = false;
                        client.Credentials = new System.Net.NetworkCredential("ack@infinity-data.com", Pass);
                        client.Host = "smtp.office365.com";  //Gmail works on Server Secured Layer
                        client.Port = 587;
                        client.EnableSsl = true;
                        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                        try
                        {
                            client.Send(mail);
                            return 1;
                        }
                        catch { return 0; }
                    }
                }
            }
            return ReturnValue;
        }

        public void BindCode()
        {
            // Employee code options are now loaded by GetEmployeeCodes for the HTML select.
        }

        #endregion

        #region Step 2 - Finalise Resignation

        [WebMethod]
        public static string GetRsignedEmployeesStep2()
        {
            DataTable dt1 = new bllMaster().GetResignedEmployeesForFinalize(Convert.ToInt32(HttpContext.Current.User.Identity.Name));
            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
            Dictionary<string, object> row;
            foreach (DataRow dr in dt1.Rows)
            {
                row = new Dictionary<string, object>();
                foreach (DataColumn col in dt1.Columns)
                {
                    row.Add(col.ColumnName, dr[col]);
                }
                rows.Add(row);
            }
            JavaScriptSerializer ser = new JavaScriptSerializer();
            ser.MaxJsonLength = int.MaxValue;
            return ser.Serialize(rows);
        }

        [WebMethod]
        public static string GetFinalizedStep3()
        {
            DataTable dt1 = new bllMaster().GetAllResignedEmployees(Convert.ToInt32(HttpContext.Current.User.Identity.Name));
            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
            Dictionary<string, object> row;
            foreach (DataRow dr in dt1.Rows)
            {
                row = new Dictionary<string, object>();
                foreach (DataColumn col in dt1.Columns)
                {
                    row.Add(col.ColumnName, dr[col]);
                }
                rows.Add(row);
            }
            JavaScriptSerializer ser = new JavaScriptSerializer();
            ser.MaxJsonLength = int.MaxValue;
            return ser.Serialize(rows);
        }

        public void BindStep2Grid()
        {
            //DataTable dt1 = bllMaster.GetResignedEmployeesForFinalize(Convert.ToInt32(HttpContext.Current.User.Identity.Name));
            //finaliseRepeater.DataSource = bllMaster.GetResignedEmployeesForFinalize(Convert.ToInt32(HttpContext.Current.User.Identity.Name));
            //finaliseRepeater.DataBind();

            JavaScriptSerializer ser = new JavaScriptSerializer();
            //ser.Serialize(dt1);
        }

        [WebMethod]
        //public static int SubmitStep2(int resgnationid, string status, string unitheadremark, string attritioncategory, string resignationreceivedthrough)
        //{
        public static int SubmitStep2(int resgnationid, string status, string unitheadremark, string attritioncategory, string resignationreceivedthrough, string lastWorkingDate)
        {
            int ReturnValue = 0;
            int ResignationID = resgnationid;
            DateTime parsedLastWorkingDate;

            if (!DateTime.TryParseExact(lastWorkingDate, "dd-MMM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedLastWorkingDate))
                return 0;
            DataTable dt = new bllMaster().GetResignationDetails(ResignationID);
            if (dt != null)
            {
                string Status = status;
                string UHReamrk = unitheadremark;
                string AttritionCategory = attritioncategory;
                string ResignationReceivedThrough = resignationreceivedthrough;

                Hashtable htParam = new Hashtable();
                htParam.Add("ResignationID", ResignationID);
                htParam.Add("Status", Status);
                htParam.Add("AttritionCategory", AttritionCategory);
                string PM = new bllMaster().GetCodeFromEmployeeId(int.Parse(HttpContext.Current.User.Identity.Name.ToString()));
                htParam.Add("UnitHeadRemark", PM + " :: " + DateTime.Now.ToString("dd-MMM-yyyy hh:mm tt") + " :: " + UHReamrk);
                htParam.Add("ResignationReceivedThrough", ResignationReceivedThrough);
                htParam.Add("LastWorkingDate", parsedLastWorkingDate);
                htParam.Add("AddedBy", int.Parse(HttpContext.Current.User.Identity.Name.ToString()));

                ReturnValue = new bllMaster().UpdateResignation(htParam);

                if (ReturnValue > 0)
                    SendStep2Email(dt, UHReamrk, Status, parsedLastWorkingDate.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture));
                //SendStep2Email(dt, UHReamrk, Status);
            }
            return ReturnValue;
        }

        [WebMethod]
        //public static int SendStep2Email(DataTable dtResigned, string UHRemark, string Status)
        public static int SendStep2Email(DataTable dtResigned, string UHRemark, string Status, string lastWorkingDate)
        {
            int ReturnValue = 1;
            StringBuilder head = new StringBuilder();
            StringBuilder body = new StringBuilder();
            StringBuilder footer = new StringBuilder();
            string ResignationType = Convert.ToString(dtResigned.Rows[0]["ResignationType"]);
            string ToAddress = string.Empty;
            string ToCC = string.Empty;
            string ToBCC = string.Empty;

            DataTable dtInit = new bllLogin().GetUserInformation(int.Parse(HttpContext.Current.User.Identity.Name.ToString()));
            if (dtInit != null)
            {
                DataTable dt = new bllLogin().GetUserInformation(Convert.ToInt32(dtResigned.Rows[0]["EmployeeID"]));
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        int NoOfDays = 0;
                        string contentHeader = "";
                        string subject = "";
                        string ResignationStatus = "";

                        DataTable dtEmail = new bllLogin().GetUserPmDomainLocationEmailInfo(Convert.ToInt32(dtResigned.Rows[0]["EmployeeID"]), "Notice Period");
                        ToAddress = Convert.ToString(dtEmail.Rows[0]["ToResg_Step2"]);
                        ToCC = Convert.ToString(dtEmail.Rows[0]["CCResg_Step2"]);
                        ToBCC = Convert.ToString(dtEmail.Rows[0]["BCC"]);

                        string locationHead = Convert.ToString(dtEmail.Rows[0]["LocationHeadName"]);
                        string domainHead = Convert.ToString(dtEmail.Rows[0]["DomainHeadName"]);
                        if (locationHead == "")
                            locationHead = domainHead;

                        if (Status == "Approve")
                        {
                            subject = "finalized";
                            ResignationStatus = "Approved";
                        }
                        else
                        {
                            ResignationStatus = "Rejected";
                            subject = "rejected";
                        }
                        if (ResignationType == "Immediate" || ResignationType == "Normal" || ResignationType == "Special")
                            contentHeader = "Resignation";
                        else
                            contentHeader = ResignationType;

                        head.Append(GetProfessionalResignationEmailHead());
                        body.Append(GetProfessionalResignationEmailHeader() +
                            "<tr><td style=\"text-align:left; font-size:13px;\" colspan=\"2\"><b>Dear Sir/Madam,<br />" + Convert.ToString(contentHeader) + " of employee " + Convert.ToString(dt.Rows[0]["FullName"]) + " has been " + subject + ".<br /><br /></b></td></tr>" +
                            "<tr><td style=\"padding:13px 16px;background-color:#edf4fb;border-bottom:1px solid #dfe6ef;text-align:left;font-size:14px;line-height:20px;font-weight:bold;color:#174a7e;\" colspan=\"2\"><b>Employee Basic Details</b></td></tr>" +
                            "<tr><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Name:</b></td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dt.Rows[0]["Code"]) + " : " + Convert.ToString(dt.Rows[0]["FullName"]) + "</td></tr>" +
                            "<tr><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Working Branch:</b></td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dt.Rows[0]["WorkingBranchName"]) + "</td></tr>" +
                            "<tr><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Joining Date:</b></td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dt.Rows[0]["JoiningDate"]) + "</td></tr>" +
                            "<tr><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Job Type:</b></td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dt.Rows[0]["JobType"]) + " </td></tr>" +
                            "<tr><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Domain:</b></td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dt.Rows[0]["DomainName"]) + "</td></tr>" +
                            "<tr><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Department:</b></td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dt.Rows[0]["DepartmentName"]) + "</td></tr>" +
                            "<tr><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Designation:</b></td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dt.Rows[0]["DesignationName"]) + "</td></tr>" +
                            "<tr><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Reporting Manager:</b></td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dt.Rows[0]["ReportingManager"]) + "</td></tr>" +
                            "<tr><td style=\"padding:11px 16px;background-color:#f8fafc;border-bottom:1px solid #e6ebf1;font-size:13px;font-weight:bold;color:#52637a;\">Domain Head</td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;color:#25324b;\">" + domainHead + "</td></tr>" +
                            "<tr><td style=\"padding:11px 16px;background-color:#f8fafc;border-bottom:1px solid #e6ebf1;font-size:13px;font-weight:bold;color:#52637a;\">Location Head</td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;color:#25324b;\">" + locationHead + "</td></tr>" +
                            "<tr><td style=\"padding:13px 16px;background-color:#edf4fb;border-bottom:1px solid #dfe6ef;text-align:left;font-size:14px;line-height:20px;font-weight:bold;color:#174a7e;\" colspan=\"2\"><b>Resignation Details</b></td></tr>" +
                            "<tr><td style=\"padding:13px 16px;background-color:#edf4fb;border-bottom:1px solid #dfe6ef;text-align:left;font-size:14px;line-height:20px;font-weight:bold;color:#174a7e;\" colspan=\"2\"><b> :: Step 1 :: </b></td></tr>" +
                            "<tr><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Resignation Type:</b></td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(ResignationType) + "</td></tr>");
                        if (ResignationType == "Termination")
                        {
                            string NoOfDays1 = (Convert.ToDateTime(dt.Rows[0]["LastLoginDate"]) - Convert.ToDateTime(dt.Rows[0]["LastLoginDate"])).TotalDays.ToString();
                            NoOfDays = Convert.ToInt32(NoOfDays1) + 1;
                            body.Append("<tr><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Notice Period:</b></td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>From:</b> " + Convert.ToString(dt.Rows[0]["LastLoginDate"]) + " <b>To:</b> " + Convert.ToString(dt.Rows[0]["LastLoginDate"]) + " :: <b>No of Days:</b> " + Convert.ToString(0) + "</td></tr>");
                            body.Append("<tr><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Reason to terminate:</b></td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dtResigned.Rows[0]["Reasontoterminate"]) + " </td></tr> ");
                            body.Append("<tr><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Step 1 Remark:</b></td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dtResigned.Rows[0]["Remark"]) + " </td></tr> ");
                        }
                        else if (ResignationType == "Absconding")
                        {
                            string NoOfDays1 = (Convert.ToDateTime(dt.Rows[0]["LastLoginDate"]) - Convert.ToDateTime(dt.Rows[0]["LastLoginDate"])).TotalDays.ToString();
                            NoOfDays = Convert.ToInt32(NoOfDays1) + 1;
                            body.Append("<tr><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Notice Period:</b></td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>From:</b> " + Convert.ToString(dt.Rows[0]["LastLoginDate"]) + " <b>To:</b> " + Convert.ToString(dt.Rows[0]["LastLoginDate"]) + " :: <b>No of Days:</b> " + Convert.ToString(0) + "</td></tr>");
                            body.Append("<tr><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Step 1 Remark:</b></td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dtResigned.Rows[0]["Remark"]) + " </td></tr> ");
                        }
                        else
                        {
                            string NoOfDays1 = (Convert.ToDateTime(lastWorkingDate) - Convert.ToDateTime(dtResigned.Rows[0]["ResignationDate"])).TotalDays.ToString();
                            //string NoOfDays1 = (Convert.ToDateTime(dtResigned.Rows[0]["LastWorkingDate"]) - Convert.ToDateTime(dtResigned.Rows[0]["ResignationDate"])).TotalDays.ToString();
                            NoOfDays = Convert.ToInt32(NoOfDays1) + 1;
                            //body.Append("<tr><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Notice Period:</b></td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>From:</b> " + Convert.ToString(dtResigned.Rows[0]["ResignationDate"]) + " <b>To:</b> " + Convert.ToString(dtResigned.Rows[0]["LastWorkingDate"]) + " :: <b>No of Days:</b> " + Convert.ToString(NoOfDays) + "</td></tr>");
                            body.Append("<tr><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Notice Period:</b></td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>From:</b> " + Convert.ToString(dtResigned.Rows[0]["ResignationDate"]) + " <b>To:</b> " + lastWorkingDate + " :: <b>No of Days:</b> " + Convert.ToString(NoOfDays) + "</td></tr>");
                            body.Append("<tr><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Step 1 Remark:</b></td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dtResigned.Rows[0]["Remark"]) + " </td></tr> ");
                        }
                        body.Append("<tr><td style=\"padding:13px 16px;background-color:#edf4fb;border-bottom:1px solid #dfe6ef;text-align:left;font-size:14px;line-height:20px;font-weight:bold;color:#174a7e;\" colspan=\"2\"><b> :: Step 2 :: </b></td></tr>" +
                            "<tr><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Resignation Status:</b></td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(ResignationStatus) + " </td></tr> " +
                            "<tr><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Step 2 Remark:</b></td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dtInit.Rows[0]["Code"]) + " : " + DateTime.Now.ToString("dd-MMM-yyyy hh:mm tt") + " : " + Convert.ToString(UHRemark) + " </td></tr> " +

                        "<tr><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Latest Login Date:</b></td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dt.Rows[0]["LastLoginDate"]) + "</td></tr>" +
                        "</table>");
                        footer.Append(GetProfessionalResignationEmailFooter());

                        string Pass = new bllMaster().GetPassword("ackdata");

                        MailMessage mail = new MailMessage();
                        mail.From = new MailAddress("ack@infinity-data.com", "HRMS", System.Text.Encoding.UTF8);
                        mail.To.Add(ToAddress);
                        mail.CC.Add(ToCC);
                        mail.Bcc.Add(ToBCC);
                        mail.Subject = "Step 2:- " + Convert.ToString(contentHeader) + " has been " + subject + " - User " + Convert.ToString(dt.Rows[0]["Code"]);
                        mail.Body = head.ToString() + body.ToString() + footer.ToString();
                        mail.IsBodyHtml = true;

                        mail.Priority = System.Net.Mail.MailPriority.High;
                        SmtpClient client = new SmtpClient();
                        client.UseDefaultCredentials = false;
                        client.Credentials = new System.Net.NetworkCredential("ack@infinity-data.com", Pass);
                        client.Host = "smtp.office365.com";  //Gmail works on Server Secured Layer
                        client.Port = 587;
                        client.EnableSsl = true;
                        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                        try
                        {
                            client.Send(mail);
                            return 1;
                        }
                        catch { return 0; }
                    }
                }
            }
            return ReturnValue;
        }

        [WebMethod]
        public static int UpdateExitFormality(int ResignationID, string Remark)
        {
            int returnvalue = 0;

            DataTable dt = new bllMaster().GetResignationDetails(ResignationID);
            if (dt != null)
            {
                Hashtable htParam = new Hashtable();
                htParam.Add("ResignationID", ResignationID);
                htParam.Add("Remark", Remark);
                htParam.Add("AddedBy", int.Parse(HttpContext.Current.User.Identity.Name.ToString()));

                returnvalue = new bllMaster().UpdateExitFormalityRemark(htParam);

                if (returnvalue > 0)
                    SendExitFormalityEmail(dt, Remark);
            }
            return returnvalue;
        }

        [WebMethod]
        public static int SendExitFormalityEmail(DataTable dtResigned, string Remark)
        {
            int ReturnValue = 1;
            StringBuilder head = new StringBuilder();
            StringBuilder body = new StringBuilder();
            StringBuilder footer = new StringBuilder();
            string ResignationType = Convert.ToString(dtResigned.Rows[0]["ResignationType"]);
            DataTable dtInit = new bllLogin().GetUserInformation(int.Parse(HttpContext.Current.User.Identity.Name.ToString()));
            if (dtInit != null)
            {
                DataTable dt = new bllLogin().GetUserInformation(Convert.ToInt32(dtResigned.Rows[0]["EmployeeID"]));
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        DataTable dtEmail = new bllLogin().GetUserPmDomainLocationEmailInfo(Convert.ToInt32(dtResigned.Rows[0]["EmployeeID"]), "Notice Period1");
                        string ToAddress = Convert.ToString(dtEmail.Rows[0]["ToResg_Step2"]);
                        string ToCC = Convert.ToString(dtEmail.Rows[0]["CCResg_Step2"]);
                        string ToBCC = Convert.ToString(dtEmail.Rows[0]["BCC"]);

                        string locationHead = Convert.ToString(dtEmail.Rows[0]["LocationHeadName"]);
                        string domainHead = Convert.ToString(dtEmail.Rows[0]["DomainHeadName"]);
                        if (locationHead == "")
                            locationHead = domainHead;

                        int NoOfDays = 0;
                        string contentHeader = "";
                        string subject = "";
                        string ResignationStatus = "";
                        if (Convert.ToString(dtResigned.Rows[0]["Status"]) == "Accept")
                        {
                            subject = "finalized";
                            ResignationStatus = "Approved";
                        }
                        else
                        {
                            ResignationStatus = "Rejected";
                            subject = "rejected";
                        }
                        if (ResignationType == "Immediate" || ResignationType == "Normal" || ResignationType == "Special")
                            contentHeader = "Resignation";
                        else
                            contentHeader = ResignationType;
                        head.Append(GetProfessionalResignationEmailHead());
                        body.Append(GetProfessionalResignationEmailHeader() +
                            "<tr><td style=\"text-align:left; font-size:12px;\" colspan=\"2\"><b>Dear Sir/Madam,<br />Employee " + Convert.ToString(dt.Rows[0]["FullName"]) + " has completed exit formalities.<br /><br /></b></td></tr>" +
                            "<tr><td style=\"padding:13px 16px;background-color:#edf4fb;border-bottom:1px solid #dfe6ef;text-align:left;font-size:14px;line-height:20px;font-weight:bold;color:#174a7e;\" colspan=\"2\"><b>Employee Basic Details</b></td></tr>" +
                            "<tr><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Name:</b></td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dt.Rows[0]["Code"]) + " : " + Convert.ToString(dt.Rows[0]["FullName"]) + "</td></tr>" +
                            "<tr><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Working Branch:</b></td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dt.Rows[0]["WorkingBranchName"]) + "</td></tr>" +
                            "<tr><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Joining Date:</b></td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dt.Rows[0]["JoiningDate"]) + "</td></tr>" +
                            "<tr><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Job Type:</b></td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dt.Rows[0]["JobType"]) + " </td></tr>" +
                            "<tr><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Domain:</b></td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dt.Rows[0]["DomainName"]) + "</td></tr>" +
                            "<tr><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Department:</b></td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dt.Rows[0]["DepartmentName"]) + "</td></tr>" +
                            "<tr><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Designation:</b></td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dt.Rows[0]["DesignationName"]) + "</td></tr>" +
                            "<tr><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Reporting Manager:</b></td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dt.Rows[0]["ReportingManager"]) + "</td></tr>" +
                                 "<tr><td style=\"padding:11px 16px;background-color:#f8fafc;border-bottom:1px solid #e6ebf1;font-size:13px;font-weight:bold;color:#52637a;\">Domain Head</td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;color:#25324b;\">" + domainHead + "</td></tr>" +
                            "<tr><td style=\"padding:11px 16px;background-color:#f8fafc;border-bottom:1px solid #e6ebf1;font-size:13px;font-weight:bold;color:#52637a;\">Location Head</td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;color:#25324b;\">" + locationHead + "</td></tr>" +

                            "<tr><td style=\"padding:13px 16px;background-color:#edf4fb;border-bottom:1px solid #dfe6ef;text-align:left;font-size:14px;line-height:20px;font-weight:bold;color:#174a7e;\" colspan=\"2\"><b>Resignation Details</b></td></tr>" +
                            "<tr><td style=\"padding:13px 16px;background-color:#edf4fb;border-bottom:1px solid #dfe6ef;text-align:left;font-size:14px;line-height:20px;font-weight:bold;color:#174a7e;\" colspan=\"2\"><b> :: Step 1 :: </b></td></tr>" +
                            "<tr><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Resignation Type:</b></td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(ResignationType) + "</td></tr>");

                        if (ResignationType == "Termination")
                        {
                            string NoOfDays1 = (Convert.ToDateTime(dt.Rows[0]["LastLoginDate"]) - Convert.ToDateTime(dt.Rows[0]["LastLoginDate"])).TotalDays.ToString();
                            NoOfDays = Convert.ToInt32(NoOfDays1) + 1;
                            body.Append("<tr><td style=\"border:solid 1px Gray;border-top:none;\"><b>Notice Period:</b></td><td style=\"border:solid 1px Gray;border-top:none;\"><b>From:</b> " + Convert.ToString(dt.Rows[0]["LastLoginDate"]) + " <b>To:</b> " + Convert.ToString(dt.Rows[0]["LastLoginDate"]) + " :: <b>No of Days:</b> " + Convert.ToString(0) + "</td></tr>");
                            body.Append("<tr><td style=\"border:solid 1px Gray;border-top:none;\"><b>Reason to terminate:</b></td><td style=\"border:solid 1px Gray;border-top:none;\">" + Convert.ToString(dtResigned.Rows[0]["Reasontoterminate"]) + " </td></tr> ");
                            body.Append("<tr><td style=\"border:solid 1px Gray;border-top:none;\"><b>Step 1 Remark:</b></td><td style=\"border:solid 1px Gray;border-top:none;\">" + Convert.ToString(dtResigned.Rows[0]["Remark"]) + " </td></tr> ");
                        }
                        else if (ResignationType == "Absconding")
                        {
                            string NoOfDays1 = (Convert.ToDateTime(dt.Rows[0]["LastLoginDate"]) - Convert.ToDateTime(dt.Rows[0]["LastLoginDate"])).TotalDays.ToString();
                            NoOfDays = Convert.ToInt32(NoOfDays1) + 1;
                            body.Append("<tr><td style=\"border:solid 1px Gray;border-top:none;\"><b>Notice Period:</b></td><td style=\"border:solid 1px Gray;border-top:none;\"><b>From:</b> " + Convert.ToString(dt.Rows[0]["LastLoginDate"]) + " <b>To:</b> " + Convert.ToString(dt.Rows[0]["LastLoginDate"]) + " :: <b>No of Days:</b> " + Convert.ToString(0) + "</td></tr>");
                            body.Append("<tr><td style=\"border:solid 1px Gray;border-top:none;\"><b>Step 1 Remark:</b></td><td style=\"border:solid 1px Gray;border-top:none;\">" + Convert.ToString(dtResigned.Rows[0]["Remark"]) + " </td></tr> ");
                        }
                        else
                        {
                            string NoOfDays1 = (Convert.ToDateTime(dtResigned.Rows[0]["LastWorkingDate"]) - Convert.ToDateTime(dtResigned.Rows[0]["ResignationDate"])).TotalDays.ToString();
                            NoOfDays = Convert.ToInt32(NoOfDays1) + 1;
                            body.Append("<tr><td style=\"border:solid 1px Gray;border-top:none;\"><b>Notice Period:</b></td><td style=\"border:solid 1px Gray;border-top:none;\"><b>From:</b> " + Convert.ToString(dtResigned.Rows[0]["ResignationDate"]) + " <b>To:</b> " + Convert.ToString(dtResigned.Rows[0]["LastWorkingDate"]) + " :: <b>No of Days:</b> " + Convert.ToString(NoOfDays) + "</td></tr>");
                            body.Append("<tr><td style=\"border:solid 1px Gray;border-top:none;\"><b>Step 1 Remark:</b></td><td style=\"border:solid 1px Gray;border-top:none;\">" + Convert.ToString(dtResigned.Rows[0]["Remark"]) + " </td></tr> ");
                        }
                        body.Append("<tr><td style=\"border:solid 1px Gray;border-top:none; text-align:center;\" colspan=\"2\"><b> :: Step 2 :: </b></td></tr>" +
                            "<tr><td style=\"border:solid 1px Gray;border-top:none;\"><b>Resignation Status:</b></td><td style=\"border:solid 1px Gray;border-top:none;\">" + Convert.ToString(ResignationStatus) + " </td></tr> " +
                            "<tr><td style=\"border:solid 1px Gray;border-top:none;\"><b>Step 2 Remark:</b></td><td style=\"border:solid 1px Gray;border-top:none;\">" + Convert.ToString(dtResigned.Rows[0]["UnitHeadRemark"]) + " </td></tr> " +
                        "<tr><td style=\"border:solid 1px Gray;border-top:none;\"><b>Latest Login Date:</b></td><td style=\"border:solid 1px Gray;border-top:none;\">" + Convert.ToString(dt.Rows[0]["LastLoginDate"]) + "</td></tr>" +

                        "<tr><td style=\"border:solid 1px Gray;border-top:none; text-align:center;\" colspan=\"2\"><b> :: Exit Formality Details :: </b></td></tr>" +
                        "<tr><td style=\"border:solid 1px Gray;border-top:none;\"><b>Exit Formalities Completed?:</b></td><td style=\"border:solid 1px Gray;border-top:none;\">Yes</td></tr>" +
                        "<tr><td style=\"border:solid 1px Gray;border-top:none;\"><b>Exit Formalities Completion Remark:</b></td><td style=\"border:solid 1px Gray;border-top:none;\">" + Convert.ToString(Remark) + "</td></tr>" +
                        "<tr><td style=\"border:solid 1px Gray;border-top:none;\"><b>Current Status:</b></td><td style=\"border:solid 1px Gray;border-top:none;\">Step 3 Pending.</td></tr>" +

                        "</table>");
                        footer.Append(GetProfessionalResignationEmailFooter());

                        string Pass = new bllMaster().GetPassword("ackdata");

                        MailMessage mail = new MailMessage();
                        mail.From = new MailAddress("ack@infinity-data.com", "HRMS", System.Text.Encoding.UTF8);
                        //mail.To.Add("jim@infinity-data.com");
                        //mail.CC.Add("hetal@infinity-data.com");
                        //mail.CC.Add("hr@infinityinternationals.com");
                        // mail.Bcc.Add("n.nilkanth@infinity-data.com");
                        mail.To.Add(ToAddress);
                        mail.CC.Add(ToCC);
                        mail.Bcc.Add(ToBCC);
                        mail.Subject = "Exit Formality:- User " + Convert.ToString(dt.Rows[0]["Code"]) + " has completed exit formalities.";
                        mail.Body = head.ToString() + body.ToString() + footer.ToString();
                        mail.IsBodyHtml = true;

                        mail.Priority = System.Net.Mail.MailPriority.High;
                        SmtpClient client = new SmtpClient();
                        client.UseDefaultCredentials = false;
                        client.Credentials = new System.Net.NetworkCredential("ack@infinity-data.com", Pass);
                        client.Host = "smtp.office365.com";  //Gmail works on Server Secured Layer
                        client.Port = 587;
                        client.EnableSsl = true;
                        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                        try
                        {
                            client.Send(mail);
                            return 1;
                        }
                        catch { return 0; }
                    }
                }
            }
            return ReturnValue;
        }

        [WebMethod]
        public static int ChangeResignationType(int resgnationid, string resignationType, string resignationDate, string lastWorkingDate, string Reasontoterminate, string ReasonType, string Remark, string NoofDays)
        {
            int ReturnValue = 0;
            int ResignationID = resgnationid;
            DataTable dt = new bllMaster().GetResignationDetailsbyEmployeeID(ResignationID);
            if (dt != null)
            {
                Hashtable htParam = new Hashtable();
                htParam.Add("ResignationId", ResignationID);
                htParam.Add("ResignationType", resignationType);
                htParam.Add("ResignationDate", resignationDate);
                htParam.Add("LastWorkingDate", lastWorkingDate);
                htParam.Add("ReasonType", ReasonType);
                htParam.Add("Reasontoterminate", Reasontoterminate);
                string PM = new bllMaster().GetCodeFromEmployeeId(int.Parse(HttpContext.Current.User.Identity.Name.ToString()));
                htParam.Add("ReasonRemark", PM + " :: " + DateTime.Now.ToString("dd-MMM-yyyy hh:mm tt") + " :: " + Remark);
                ReturnValue = new bllMaster().ChangeResignationType(htParam);
                if (ReturnValue > 0)
                    ChangeResignationTypeEmail(dt, resignationType, resignationDate, lastWorkingDate, Reasontoterminate, ReasonType, Remark, NoofDays);
            }
            return ReturnValue;
        }

        [WebMethod]
        public static int ChangeResignationTypeEmail(DataTable dtResigned, string ResignationType, string ResignationDate, string LastWorkingDate, string Reasontoterminate, string ReasonType, string Remark, string NoOfDays)
        {
            int ReturnValue = 1;
            StringBuilder head = new StringBuilder();
            StringBuilder body = new StringBuilder();
            StringBuilder footer = new StringBuilder();

            string ToAddress = string.Empty;
            string ToCC = string.Empty;
            string ToBCC = string.Empty;

            DataTable dtInit = new bllLogin().GetUserInformation(int.Parse(HttpContext.Current.User.Identity.Name.ToString()));
            if (dtInit != null)
            {
                DataTable dt = new bllLogin().GetUserInformation(Convert.ToInt32(dtResigned.Rows[0]["EmployeeID"]));
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        DataTable dtEmail = new bllLogin().GetUserPmDomainLocationEmailInfo(Convert.ToInt32(dtResigned.Rows[0]["EmployeeID"]), "Resignation");//"Change Resignation"
                        ToAddress = Convert.ToString(dtEmail.Rows[0]["ToResg_Step2"]);
                        ToCC = Convert.ToString(dtEmail.Rows[0]["CCResg_Step2"]);
                        ToBCC = Convert.ToString(dtEmail.Rows[0]["BCC"]);

                        // ToAddress = "b.shubhangi@infinityinternationals.us";

                        string locationHead = Convert.ToString(dtEmail.Rows[0]["LocationHeadName"]);
                        string domainHead = Convert.ToString(dtEmail.Rows[0]["DomainHeadName"]);
                        if (locationHead == "")
                            locationHead = domainHead;

                        int NoOfDays_1 = 0;
                        string ResignationStatus = "";
                        if (Convert.ToString(dtResigned.Rows[0]["Status"]) == "Accept")
                        {
                            ResignationStatus = "Approved";
                        }
                        else
                        {
                            ResignationStatus = "Rejected";
                        }

                        head.Append(GetProfessionalResignationEmailHead());
                        body.Append(GetProfessionalResignationEmailHeader() +
                            "<tr><td style=\"text-align:left; font-size:12px;\" colspan=\"2\"><b>Dear Sir/Madam,<br />Resignation type of employee " + Convert.ToString(dt.Rows[0]["FullName"]) + " has been changed.<br /><br /></b></td></tr>" +
                            "<tr><td style=\"border:solid 1px Gray; text-align:center;\" colspan=\"2\"><b>Employee Basic Details</b></td></tr>" +
                            "<tr><td style=\"border:solid 1px Gray;border-top:none;\"><b>Name:</b></td><td style=\"border:solid 1px Gray;border-top:none;\">" + Convert.ToString(dt.Rows[0]["Code"]) + " : " + Convert.ToString(dt.Rows[0]["FullName"]) + "</td></tr>" +
                            "<tr><td style=\"border:solid 1px Gray;border-top:none;\"><b>Working Branch:</b></td><td style=\"border:solid 1px Gray;border-top:none;\">" + Convert.ToString(dt.Rows[0]["WorkingBranchName"]) + "</td></tr>" +
                            "<tr><td style=\"border:solid 1px Gray;border-top:none;\"><b>Joining Date:</b></td><td style=\"border:solid 1px Gray;border-top:none;\">" + Convert.ToString(dt.Rows[0]["JoiningDate"]) + "</td></tr>" +
                            "<tr><td style=\"border:solid 1px Gray;border-top:none;\"><b>Job Type:</b></td><td style=\"border:solid 1px Gray;border-top:none;\">" + Convert.ToString(dt.Rows[0]["JobType"]) + " </td></tr>" +
                            "<tr><td style=\"border:solid 1px Gray;border-top:none;\"><b>Domain:</b></td><td style=\"border:solid 1px Gray;border-top:none;\">" + Convert.ToString(dt.Rows[0]["DomainName"]) + "</td></tr>" +
                            "<tr><td style=\"border:solid 1px Gray;border-top:none;\"><b>Department:</b></td><td style=\"border:solid 1px Gray;border-top:none;\">" + Convert.ToString(dt.Rows[0]["DepartmentName"]) + "</td></tr>" +
                            "<tr><td style=\"border:solid 1px Gray;border-top:none;\"><b>Designation:</b></td><td style=\"border:solid 1px Gray;border-top:none;\">" + Convert.ToString(dt.Rows[0]["DesignationName"]) + "</td></tr>" +
                            "<tr><td style=\"border:solid 1px Gray;border-top:none;\"><b>Reporting Manager:</b></td><td style=\"border:solid 1px Gray;border-top:none;\">" + Convert.ToString(dt.Rows[0]["ReportingManager"]) + "</td></tr>" +
                            "<tr><td style=\"padding:11px 16px;background-color:#f8fafc;border-bottom:1px solid #e6ebf1;font-size:13px;font-weight:bold;color:#52637a;\">Domain Head</td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;color:#25324b;\">" + domainHead + "</td></tr>" +
                            "<tr><td style=\"padding:11px 16px;background-color:#f8fafc;border-bottom:1px solid #e6ebf1;font-size:13px;font-weight:bold;color:#52637a;\">Location Head</td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;color:#25324b;\">" + locationHead + "</td></tr>" +
                            "<tr><td style=\"border:solid 1px Gray;border-top:none; text-align:center;\" colspan=\"2\"><b>Resignation Details</b></td></tr>" +
                            "<tr><td style=\"border:solid 1px Gray;border-top:none; text-align:center;\" colspan=\"2\"><b> :: Step 1 :: </b></td></tr>" +
                            "<tr><td style=\"border:solid 1px Gray;border-top:none;\"><b>Resignation Type:</b></td><td style=\"border:solid 1px Gray;border-top:none;\">" + Convert.ToString(Convert.ToString(dtResigned.Rows[0]["ResignationType"])) + "</td></tr>");
                        if (Convert.ToString(dtResigned.Rows[0]["ResignationType"]) == "Termination")
                        {
                            string NoOfDays1 = (Convert.ToDateTime(dt.Rows[0]["LastLoginDate"]) - Convert.ToDateTime(dt.Rows[0]["LastLoginDate"])).TotalDays.ToString();
                            NoOfDays_1 = Convert.ToInt32(NoOfDays1) + 1;
                            body.Append("<tr><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Notice Period:</b></td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>From:</b> " + Convert.ToString(dt.Rows[0]["LastLoginDate"]) + " <b>To:</b> " + Convert.ToString(dt.Rows[0]["LastLoginDate"]) + " :: <b>No of Days:</b> " + Convert.ToString(0) + "</td></tr>");
                            body.Append("<tr><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Reason to terminate:</b></td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dtResigned.Rows[0]["Reasontoterminate"]) + " </td></tr> ");
                            body.Append("<tr><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Step 1 Remark:</b></td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dtResigned.Rows[0]["Remark"]) + " </td></tr> ");
                        }
                        else if (Convert.ToString(dtResigned.Rows[0]["ResignationType"]) == "Absconding")
                        {
                            string NoOfDays1 = (Convert.ToDateTime(dt.Rows[0]["LastLoginDate"]) - Convert.ToDateTime(dt.Rows[0]["LastLoginDate"])).TotalDays.ToString();
                            NoOfDays_1 = Convert.ToInt32(NoOfDays1) + 1;
                            body.Append("<tr><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Notice Period:</b></td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>From:</b> " + Convert.ToString(dt.Rows[0]["LastLoginDate"]) + " <b>To:</b> " + Convert.ToString(dt.Rows[0]["LastLoginDate"]) + " :: <b>No of Days:</b> " + Convert.ToString(0) + "</td></tr>");
                            body.Append("<tr><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Step 1 Remark:</b></td><td style=\"padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dtResigned.Rows[0]["Remark"]) + " </td></tr> ");
                        }
                        else
                        {
                            string NoOfDays1 = (Convert.ToDateTime(dtResigned.Rows[0]["LastWorkingDate"]) - Convert.ToDateTime(dtResigned.Rows[0]["ResignationDate"])).TotalDays.ToString();
                            NoOfDays_1 = Convert.ToInt32(NoOfDays1) + 1;
                            AppendNoticeEmailRow(body, "Notice Period:", "<b>From:</b> " + Convert.ToString(dtResigned.Rows[0]["ResignationDate"]) + " <b>To:</b> " + Convert.ToString(dtResigned.Rows[0]["LastWorkingDate"]) + " :: <b>No of Days:</b> " + Convert.ToString(NoOfDays_1));
                            AppendNoticeEmailRow(body, "Step 1 Remark:", Convert.ToString(dtResigned.Rows[0]["Remark"]) + " ");
                        }
                        AppendNoticeEmailSection(body, " :: Step 2 :: ");
                        AppendNoticeEmailRow(body, "Resignation Status:", Convert.ToString(ResignationStatus) + " ");
                        AppendNoticeEmailRow(body, "Step 2 Remark:", Convert.ToString(dtResigned.Rows[0]["UnitHeadRemark"]) + " ");
                        AppendNoticeEmailRow(body, "Latest Login Date:", Convert.ToString(dt.Rows[0]["LastLoginDate"]));
                        if (Convert.ToString(dtResigned.Rows[0]["ExitFormalitiesCompleted"]) == "True")
                        {
                            AppendNoticeEmailSection(body, " :: Exit Formality Details :: ");
                            AppendNoticeEmailRow(body, "Exit Formalities Completed?:", "Yes");
                            AppendNoticeEmailRow(body, "Exit Formalities Completion Remark:", Convert.ToString(dtResigned.Rows[0]["ExitFormalitiesRemark"]));
                        }

                        body.Append("<tr><td style=\"border:solid 1px Gray;border-top:none; text-align:center;\" colspan=\"2\"><b> :: Changes in Resignation :: </b></td></tr>");
                        string PM = new bllMaster().GetCodeFromEmployeeId(int.Parse(HttpContext.Current.User.Identity.Name.ToString()));
                        if (ResignationType == "Termination")
                        {
                            body.Append("<tr style=\"background-color:yellow;\"><td style=\"border:solid 1px Gray;border-top:none;\"><b>New Resignation Type:</b></td><td style=\"border:solid 1px Gray;border-top:none;\">" + ResignationType + "</td></tr>");
                            body.Append("<tr style=\"background-color:yellow;\"><td style=\"border:solid 1px Gray;border-top:none;\"><b>Notice Period:</b></td><td style=\"border:solid 1px Gray;border-top:none;\"><b>From:</b> " + Convert.ToString(ResignationDate) + " <b>To:</b> " + Convert.ToString(LastWorkingDate) + " :: <b>No of Days:</b> " + Convert.ToString(0) + "</td></tr>");
                            body.Append("<tr style=\"background-color:yellow;\"><td style=\"border:solid 1px Gray;border-top:none;\"><b>Reason to terminate:</b></td><td style=\"border:solid 1px Gray;border-top:none;\">" + Convert.ToString(Reasontoterminate) + " </td></tr> ");
                            body.Append("<tr style=\"background-color:yellow;\"><td style=\"border:solid 1px Gray;border-top:none;\"><b>Remark:</b></td><td style=\"border:solid 1px Gray;border-top:none;\">" + PM + " :: " + DateTime.Now.ToString("dd-MMM-yyyy hh:mm tt") + " :: " + Convert.ToString(Remark) + " </td></tr> ");
                        }
                        else if (ResignationType == "Absconding")
                        {
                            body.Append("<tr style=\"background-color:yellow;\"><td style=\"border:solid 1px Gray;border-top:none;\"><b>New Resignation Type:</b></td><td style=\"border:solid 1px Gray;border-top:none;\">" + ResignationType + "</td></tr>");
                            body.Append("<tr style=\"background-color:yellow;\"><td style=\"border:solid 1px Gray;border-top:none;\"><b>Notice Period:</b></td><td style=\"border:solid 1px Gray;border-top:none;\"><b>From:</b> " + Convert.ToString(ResignationDate) + " <b>To:</b> " + Convert.ToString(LastWorkingDate) + " :: <b>No of Days:</b> " + Convert.ToString(0) + "</td></tr>");
                            body.Append("<tr style=\"background-color:yellow;\"><td style=\"border:solid 1px Gray;border-top:none;\"><b>Remark:</b></td><td style=\"border:solid 1px Gray;border-top:none;\">" + PM + " :: " + DateTime.Now.ToString("dd-MMM-yyyy hh:mm tt") + " :: " + Convert.ToString(Remark) + " </td></tr> ");
                        }
                        else
                        {
                            body.Append("<tr style=\"background-color:yellow;\"><td style=\"border:solid 1px Gray;border-top:none;\"><b>New Resignation Type:</b></td><td style=\"border:solid 1px Gray;border-top:none;\">" + ResignationType + "</td></tr>");
                            body.Append("<tr style=\"background-color:yellow;\"><td style=\"border:solid 1px Gray;border-top:none;\"><b>Notice Period:</b></td><td style=\"border:solid 1px Gray;border-top:none;\"><b>From:</b> " + Convert.ToString(ResignationDate) + " <b>To:</b> " + Convert.ToString(LastWorkingDate) + " :: <b>No of Days:</b> " + Convert.ToString(NoOfDays) + "</td></tr>");
                            body.Append("<tr style=\"background-color:yellow;\"><td style=\"border:solid 1px Gray;border-top:none;\"><b>Remark:</b></td><td style=\"border:solid 1px Gray;border-top:none;\">" + PM + " :: " + DateTime.Now.ToString("dd-MMM-yyyy hh:mm tt") + " :: " + Convert.ToString(Remark) + " </td></tr> ");
                        }

                        body.Append("</table>");
                        footer.Append(GetProfessionalResignationEmailFooter());

                        string Pass = new bllMaster().GetPassword("ackdata");

                        MailMessage mail = new MailMessage();
                        mail.From = new MailAddress("ack@infinity-data.com", "HRMS", System.Text.Encoding.UTF8);

                        mail.To.Add(ToAddress);
                        mail.To.Add(ToCC);
                        mail.Bcc.Add(ToBCC);

                        mail.Subject = "Resignation type has been changed - User " + Convert.ToString(dt.Rows[0]["Code"]);
                        mail.Body = head.ToString() + body.ToString() + footer.ToString();
                        mail.IsBodyHtml = true;
                        mail.Priority = System.Net.Mail.MailPriority.High;
                        SmtpClient client = new SmtpClient();
                        client.Credentials = new System.Net.NetworkCredential("ack@infinity-data.com", Pass);
                        client.Host = "smtp.office365.com";  //Gmail works on Server Secured Layer
                        client.Port = 587;
                        client.EnableSsl = true;
                        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                        try
                        {
                            client.Send(mail);
                            return 1;
                        }
                        catch { return 0; }
                    }
                }
            }
            return ReturnValue;
        }

        #endregion

        [WebMethod]
        public static string CheckNoticePeriodDates(string Type)
        {
            string returnvalue = "";
            if (Type == "Shorten")
            {

            }
            return returnvalue;
        }

        [WebMethod]
        public static int ExtendShortenResignation(int resgnationid, string resignationType, string resignationDate, string lastWorkingDate, string RevisedDate, string Remark, string NoofDays, string Type)
        {
            int ReturnValue = 0;
            string ResignationType = "";
            if (Convert.ToInt32(NoofDays) < 28)
            {
                ResignationType = "Immediate";
            }
            else if (Convert.ToInt32(NoofDays) > 31)
            {
                ResignationType = "Special";
            }
            int ResignationID = resgnationid;
            DataTable dt = new bllMaster().GetResignationDetailsbyEmployeeID(ResignationID);
            if (dt != null)
            {
                Hashtable htParam = new Hashtable();
                htParam.Add("ResignationId", ResignationID);
                htParam.Add("ResignationType", ResignationType);
                htParam.Add("ResignationDate", resignationDate);
                htParam.Add("LastWorkingDate", lastWorkingDate);
                htParam.Add("RevisedDate", RevisedDate);
                string PM = new bllMaster().GetCodeFromEmployeeId(int.Parse(HttpContext.Current.User.Identity.Name.ToString()));
                htParam.Add("Remark", PM + " :: " + DateTime.Now.ToString("dd-MMM-yyyy hh:mm tt") + " :: " + Remark);
                ReturnValue = new bllMaster().ExtendShortenNoticePeriod(htParam);
                if (ReturnValue > 0)
                    ExtendShortenEmail(dt, resignationType, resignationDate, lastWorkingDate, RevisedDate, Remark, NoofDays, Type);
            }
            return ReturnValue;
        }

        [WebMethod]
        public static int ExtendShortenEmail(DataTable dtResigned, string ResignationType, string ResignationDate, string LastWorkingDate, string RevisedDate, string Remark, string NoofDays, string Type)
        {
            int ReturnValue = 1;
            StringBuilder head = new StringBuilder();
            StringBuilder body = new StringBuilder();
            StringBuilder footer = new StringBuilder();

            string EmailType = string.Empty;
            string ToAddress = string.Empty;
            string ToBCC = string.Empty;
            string ToCC = string.Empty;

            ToAddress = "hr@infinityinternationals.us";

            if (Convert.ToInt32(NoofDays) < 28)
            {
                ResignationType = "Immediate";
            }
            else if (Convert.ToInt32(NoofDays) > 31)
            {
                ResignationType = "Special";
            }
            DataTable dtInit = new bllLogin().GetUserInformation(int.Parse(HttpContext.Current.User.Identity.Name.ToString()));
            if (dtInit != null)
            {
                DataTable dt = new bllLogin().GetUserInformation(Convert.ToInt32(dtResigned.Rows[0]["EmployeeID"]));
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {

                        //Same as Change Resignation
                        DataTable dtEmail = new bllLogin().GetUserPmDomainLocationEmailInfo(Convert.ToInt32(dtResigned.Rows[0]["EmployeeID"]), "Resignation");//"Change Resignation"
                        ToAddress = Convert.ToString(dtEmail.Rows[0]["ToResg_Step2"]);
                        ToCC = Convert.ToString(dtEmail.Rows[0]["CCResg_Step2"]);
                        ToBCC = Convert.ToString(dtEmail.Rows[0]["BCC"]);

                        string locationHead = Convert.ToString(dtEmail.Rows[0]["LocationHeadName"]);
                        string domainHead = Convert.ToString(dtEmail.Rows[0]["DomainHeadName"]);
                        if (locationHead == "")
                            locationHead = domainHead;

                        int NoOfDays_1 = 0;
                        string ResignationStatus = "";
                        if (Convert.ToString(dtResigned.Rows[0]["Status"]) == "Accept")
                        {
                            ResignationStatus = "Approved";
                        }
                        else
                        {
                            ResignationStatus = "Rejected";
                        }

                        head.Append(GetProfessionalResignationEmailHead());
                        body.Append(GetProfessionalResignationEmailHeader());
                        body.Append("<tr><td colspan=\"2\" style=\"padding:20px 16px;background-color:#ffffff;font-size:15px;line-height:24px;color:#52637a;\"><b>Dear Sir/Madam,<br />Notice period of employee " + Convert.ToString(dt.Rows[0]["FullName"]) + " has been " + Type + "ed.<br /><br /></b></td></tr>");
                        AppendNoticeEmailSection(body, "Employee Basic Details");
                        AppendNoticeEmailRow(body, "Name:", Convert.ToString(dt.Rows[0]["Code"]) + " : " + Convert.ToString(dt.Rows[0]["FullName"]));
                        AppendNoticeEmailRow(body, "Working Branch:", Convert.ToString(dt.Rows[0]["WorkingBranchName"]));
                        AppendNoticeEmailRow(body, "Joining Date:", Convert.ToString(dt.Rows[0]["JoiningDate"]));
                        AppendNoticeEmailRow(body, "Job Type:", Convert.ToString(dt.Rows[0]["JobType"]) + " ");
                        AppendNoticeEmailRow(body, "Domain:", Convert.ToString(dt.Rows[0]["DomainName"]));
                        AppendNoticeEmailRow(body, "Department:", Convert.ToString(dt.Rows[0]["DepartmentName"]));
                        AppendNoticeEmailRow(body, "Designation:", Convert.ToString(dt.Rows[0]["DesignationName"]));
                        AppendNoticeEmailRow(body, "Reporting Manager:", Convert.ToString(dt.Rows[0]["ReportingManager"]));
                        AppendNoticeEmailRow(body, "Domain Head", domainHead);
                        AppendNoticeEmailRow(body, "Location Head", locationHead);
                        AppendNoticeEmailSection(body, "Resignation Details");
                        AppendNoticeEmailSection(body, " :: Step 1 :: ");
                        AppendNoticeEmailRow(body, "Resignation Type:", Convert.ToString(dtResigned.Rows[0]["ResignationType"]));
                        if (Convert.ToString(dtResigned.Rows[0]["ResignationType"]) == "Termination")
                        {
                            string NoOfDays1 = (Convert.ToDateTime(dt.Rows[0]["LastLoginDate"]) - Convert.ToDateTime(dt.Rows[0]["LastLoginDate"])).TotalDays.ToString();
                            NoOfDays_1 = Convert.ToInt32(NoOfDays1) + 1;
                            AppendNoticeEmailRow(body, "Notice Period:", "<b>From:</b> " + Convert.ToString(dt.Rows[0]["LastLoginDate"]) + " <b>To:</b> " + Convert.ToString(dt.Rows[0]["LastLoginDate"]) + " :: <b>No of Days:</b> " + Convert.ToString(0));
                            AppendNoticeEmailRow(body, "Reason to terminate:", Convert.ToString(dtResigned.Rows[0]["Reasontoterminate"]) + " ");
                            AppendNoticeEmailRow(body, "Step 1 Remark:", Convert.ToString(dtResigned.Rows[0]["Remark"]) + " ");
                        }
                        else if (Convert.ToString(dtResigned.Rows[0]["ResignationType"]) == "Absconding")
                        {
                            string NoOfDays1 = (Convert.ToDateTime(dt.Rows[0]["LastLoginDate"]) - Convert.ToDateTime(dt.Rows[0]["LastLoginDate"])).TotalDays.ToString();
                            NoOfDays_1 = Convert.ToInt32(NoOfDays1) + 1;
                            AppendNoticeEmailRow(body, "Notice Period:", "<b>From:</b> " + Convert.ToString(dt.Rows[0]["LastLoginDate"]) + " <b>To:</b> " + Convert.ToString(dt.Rows[0]["LastLoginDate"]) + " :: <b>No of Days:</b> " + Convert.ToString(0));
                            AppendNoticeEmailRow(body, "Step 1 Remark:", Convert.ToString(dtResigned.Rows[0]["Remark"]) + " ");
                        }
                        else
                        {
                            string NoOfDays1 = (Convert.ToDateTime(dtResigned.Rows[0]["LastWorkingDate"]) - Convert.ToDateTime(dtResigned.Rows[0]["ResignationDate"])).TotalDays.ToString();
                            NoOfDays_1 = Convert.ToInt32(NoOfDays1) + 1;
                            AppendNoticeEmailRow(body, "Notice Period:", "<b>From:</b> " + Convert.ToString(dtResigned.Rows[0]["ResignationDate"]) + " <b>To:</b> " + Convert.ToString(dtResigned.Rows[0]["LastWorkingDate"]) + " :: <b>No of Days:</b> " + Convert.ToString(NoOfDays_1));
                            AppendNoticeEmailRow(body, "Step 1 Remark:", Convert.ToString(dtResigned.Rows[0]["Remark"]) + " ");
                        }
                        AppendNoticeEmailSection(body, " :: Step 2 :: ");
                        AppendNoticeEmailRow(body, "Resignation Status:", Convert.ToString(ResignationStatus) + " ");
                        AppendNoticeEmailRow(body, "Step 2 Remark:", Convert.ToString(dtResigned.Rows[0]["UnitHeadRemark"]) + " ");
                        AppendNoticeEmailRow(body, "Latest Login Date:", Convert.ToString(dt.Rows[0]["LastLoginDate"]));

                        if (Convert.ToString(dtResigned.Rows[0]["ExitFormalitiesCompleted"]) == "True")
                        {
                            AppendNoticeEmailSection(body, " :: Exit Formality Details :: ");
                            AppendNoticeEmailRow(body, "Exit Formalities Completed?:", "Yes");
                            AppendNoticeEmailRow(body, "Exit Formalities Completion Remark:", Convert.ToString(dtResigned.Rows[0]["ExitFormalitiesRemark"]));
                        }

                        AppendNoticeEmailSection(body, " :: Changes in Resignation :: ");
                        string PM = new bllMaster().GetCodeFromEmployeeId(int.Parse(HttpContext.Current.User.Identity.Name.ToString()));
                        AppendNoticeEmailRow(body, "New Resignation Type:", ResignationType, true);
                        AppendNoticeEmailRow(body, "New Notice Period:", "<b>From:</b> " + Convert.ToString(ResignationDate) + " <b>To:</b> " + Convert.ToString(RevisedDate) + " :: <b>No of Days:</b> " + Convert.ToString(NoofDays), true);
                        AppendNoticeEmailRow(body, "Remark:", PM + " :: " + DateTime.Now.ToString("dd-MMM-yyyy hh:mm tt") + " :: " + Convert.ToString(Remark) + " ", true);

                        body.Append("</table>");
                        footer.Append(GetProfessionalResignationEmailFooter());

                        string Pass = new bllMaster().GetPassword("ackdata");

                        MailMessage mail = new MailMessage();
                        mail.From = new MailAddress("ack@infinity-data.com", "HRMS", System.Text.Encoding.UTF8);
                        mail.To.Add(ToAddress);
                        mail.CC.Add(ToCC);
                        mail.Bcc.Add(ToBCC);
                        mail.Subject = "Notice period has been " + Type + "ed - User " + Convert.ToString(dt.Rows[0]["Code"]);
                        mail.Body = head.ToString() + body.ToString() + footer.ToString();
                        mail.IsBodyHtml = true;

                        mail.Priority = System.Net.Mail.MailPriority.High;
                        SmtpClient client = new SmtpClient();
                        client.UseDefaultCredentials = false;
                        client.Credentials = new System.Net.NetworkCredential("ack@infinity-data.com", Pass);
                        client.Host = "smtp.office365.com";  //Gmail works on Server Secured Layer
                        client.Port = 587;
                        client.EnableSsl = true;
                        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                        try
                        {
                            client.Send(mail);
                            return 1;
                        }
                        catch { return 0; }
                    }
                }
            }
            return ReturnValue;
        }

        [WebMethod]
        public static int CancelResignation(int resgnationid, string Remark)
        {
            int ReturnValue = 0;
            int ResignationID = resgnationid;
            DataTable dt = new bllMaster().GetResignationDetailsbyEmployeeID(ResignationID);
            if (dt != null)
            {
                Hashtable htParam = new Hashtable();
                htParam.Add("ResignationId", ResignationID);
                string PM = new bllMaster().GetCodeFromEmployeeId(int.Parse(HttpContext.Current.User.Identity.Name.ToString()));
                htParam.Add("Remark", PM + " :: " + DateTime.Now.ToString("dd-MMM-yyyy hh:mm tt") + " :: " + Remark);
                ReturnValue = new bllMaster().CancelResignation(htParam);
                if (ReturnValue > 0)
                    CancelResignationEmail(dt, Remark);
            }
            return ReturnValue;
        }

        [WebMethod]
        public static int CancelResignationEmail(DataTable dtResigned, string Remark)
        {
            int ReturnValue = 1;
            StringBuilder head = new StringBuilder();
            StringBuilder body = new StringBuilder();
            StringBuilder footer = new StringBuilder();

            string EmailType = string.Empty;
            string ToAddress = string.Empty;
            string ToBCC = string.Empty;
            string ToCC = string.Empty;

            DataTable dtInit = new bllLogin().GetUserInformation(int.Parse(HttpContext.Current.User.Identity.Name.ToString()));
            if (dtInit != null)
            {
                DataTable dt = new bllLogin().GetUserInformation(Convert.ToInt32(dtResigned.Rows[0]["EmployeeID"]));
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        //Same as Change Resignation

                        DataTable dtEmail = new bllLogin().GetUserPmDomainLocationEmailInfo(Convert.ToInt32(dtResigned.Rows[0]["EmployeeID"]), "Resignation");//"Change Resignation"
                        ToAddress = Convert.ToString(dtEmail.Rows[0]["ToResg_Step2"]);
                        ToCC = Convert.ToString(dtEmail.Rows[0]["CCResg_Step2"]);
                        ToBCC = Convert.ToString(dtEmail.Rows[0]["BCC"]);

                        string locationHead = Convert.ToString(dtEmail.Rows[0]["LocationHeadName"]);
                        string domainHead = Convert.ToString(dtEmail.Rows[0]["DomainHeadName"]);
                        if (locationHead == "")
                            locationHead = domainHead;

                        int NoOfDays_1 = 0;
                        string ResignationStatus = "";
                        if (Convert.ToString(dtResigned.Rows[0]["Status"]) == "Accept")
                        {
                            ResignationStatus = "Approved";
                        }
                        else
                        {
                            ResignationStatus = "Rejected";
                        }

                        head.Append(GetProfessionalResignationEmailHead());
                        body.Append(GetProfessionalResignationEmailHeader());
                        body.Append("<tr><td colspan=\"2\" style=\"padding:20px 16px;background-color:#ffffff;font-family:Arial,Helvetica,sans-serif;font-size:15px;line-height:24px;color:#52637a;text-align:left;\"><b>Dear Sir/Madam,<br />Resignation of employee " + Convert.ToString(dt.Rows[0]["FullName"]) + " has been Cancelled.<br /><br /></b></td></tr>");

                        AppendNoticeEmailSection(body, "Employee Basic Details");
                        AppendNoticeEmailRow(body, "Name:", Convert.ToString(dt.Rows[0]["Code"]) + " : " + Convert.ToString(dt.Rows[0]["FullName"]));
                        AppendNoticeEmailRow(body, "Working Branch:", Convert.ToString(dt.Rows[0]["WorkingBranchName"]));
                        AppendNoticeEmailRow(body, "Joining Date:", Convert.ToString(dt.Rows[0]["JoiningDate"]));
                        AppendNoticeEmailRow(body, "Job Type:", Convert.ToString(dt.Rows[0]["JobType"]));
                        AppendNoticeEmailRow(body, "Domain:", Convert.ToString(dt.Rows[0]["DomainName"]));
                        AppendNoticeEmailRow(body, "Department:", Convert.ToString(dt.Rows[0]["DepartmentName"]));
                        AppendNoticeEmailRow(body, "Designation:", Convert.ToString(dt.Rows[0]["DesignationName"]));
                        AppendNoticeEmailRow(body, "Reporting Manager:", Convert.ToString(dt.Rows[0]["ReportingManager"]));
                        AppendNoticeEmailRow(body, "Domain Head", domainHead);
                        AppendNoticeEmailRow(body, "Location Head", locationHead);

                        AppendNoticeEmailSection(body, "Resignation Details");
                        AppendNoticeEmailSection(body, " :: Step 1 :: ");
                        AppendNoticeEmailRow(body, "Resignation Type:", Convert.ToString(dtResigned.Rows[0]["ResignationType"]));
                        if (Convert.ToString(dtResigned.Rows[0]["ResignationType"]) == "Termination")
                        {
                            string NoOfDays1 = (Convert.ToDateTime(dt.Rows[0]["LastLoginDate"]) - Convert.ToDateTime(dt.Rows[0]["LastLoginDate"])).TotalDays.ToString();
                            NoOfDays_1 = Convert.ToInt32(NoOfDays1) + 1;
                            AppendNoticeEmailRow(body, "Notice Period:", "<b>From:</b> " + Convert.ToString(dt.Rows[0]["LastLoginDate"]) + " <b>To:</b> " + Convert.ToString(dt.Rows[0]["LastLoginDate"]) + " :: <b>No of Days:</b> 0");
                            AppendNoticeEmailRow(body, "Reason to terminate:", Convert.ToString(dtResigned.Rows[0]["Reasontoterminate"]));
                            AppendNoticeEmailRow(body, "Step 1 Remark:", Convert.ToString(dtResigned.Rows[0]["Remark"]));
                        }
                        else if (Convert.ToString(dtResigned.Rows[0]["ResignationType"]) == "Absconding")
                        {
                            string NoOfDays1 = (Convert.ToDateTime(dt.Rows[0]["LastLoginDate"]) - Convert.ToDateTime(dt.Rows[0]["LastLoginDate"])).TotalDays.ToString();
                            NoOfDays_1 = Convert.ToInt32(NoOfDays1) + 1;
                            AppendNoticeEmailRow(body, "Notice Period:", "<b>From:</b> " + Convert.ToString(dt.Rows[0]["LastLoginDate"]) + " <b>To:</b> " + Convert.ToString(dt.Rows[0]["LastLoginDate"]) + " :: <b>No of Days:</b> 0");
                            AppendNoticeEmailRow(body, "Step 1 Remark:", Convert.ToString(dtResigned.Rows[0]["Remark"]));
                        }
                        else
                        {
                            string NoOfDays1 = (Convert.ToDateTime(dtResigned.Rows[0]["LastWorkingDate"]) - Convert.ToDateTime(dtResigned.Rows[0]["ResignationDate"])).TotalDays.ToString();
                            NoOfDays_1 = Convert.ToInt32(NoOfDays1) + 1;
                            AppendNoticeEmailRow(body, "Notice Period:", "<b>From:</b> " + Convert.ToString(dtResigned.Rows[0]["ResignationDate"]) + " <b>To:</b> " + Convert.ToString(dtResigned.Rows[0]["LastWorkingDate"]) + " :: <b>No of Days:</b> " + Convert.ToString(NoOfDays_1));
                            AppendNoticeEmailRow(body, "Step 1 Remark:", Convert.ToString(dtResigned.Rows[0]["Remark"]));
                        }
                        AppendNoticeEmailSection(body, " :: Step 2 :: ");
                        AppendNoticeEmailRow(body, "Resignation Status:", ResignationStatus);
                        AppendNoticeEmailRow(body, "Step 2 Remark:", Convert.ToString(dtResigned.Rows[0]["UnitHeadRemark"]));
                        AppendNoticeEmailRow(body, "Latest Login Date:", Convert.ToString(dt.Rows[0]["LastLoginDate"]));
                        if (Convert.ToString(dtResigned.Rows[0]["ExitFormalitiesCompleted"]) == "True")
                        {
                            AppendNoticeEmailSection(body, " :: Exit Formality Details :: ");
                            AppendNoticeEmailRow(body, "Exit Formalities Completed?:", "Yes");
                            AppendNoticeEmailRow(body, "Exit Formalities Completion Remark:", Convert.ToString(dtResigned.Rows[0]["ExitFormalitiesRemark"]));
                        }

                        AppendNoticeEmailSection(body, " :: Resignation Cancellation Details :: ");
                        string PM = new bllMaster().GetCodeFromEmployeeId(int.Parse(HttpContext.Current.User.Identity.Name.ToString()));
                        AppendNoticeEmailRow(body, "Resignation Status:", "Cancelled");
                        AppendNoticeEmailRow(body, "Remark:", PM + " :: " + DateTime.Now.ToString("dd-MMM-yyyy hh:mm tt") + " :: " + Convert.ToString(Remark));

                        body.Append("</table>");
                        footer.Append(GetProfessionalResignationEmailFooter());


                        string Pass = new bllMaster().GetPassword("ackdata");

                        MailMessage mail = new MailMessage();
                        mail.From = new MailAddress("ack@infinity-data.com", "HRMS", System.Text.Encoding.UTF8);
                        mail.To.Add(ToAddress);
                        mail.CC.Add(ToCC);
                        mail.Bcc.Add(ToBCC);
                        mail.Subject = "Resignation has been cancelled - User " + Convert.ToString(dt.Rows[0]["Code"]);
                        mail.Body = head.ToString() + body.ToString() + footer.ToString();
                        mail.IsBodyHtml = true;

                        mail.Priority = System.Net.Mail.MailPriority.High;
                        SmtpClient client = new SmtpClient();
                        client.UseDefaultCredentials = false;
                        client.Credentials = new System.Net.NetworkCredential("ack@infinity-data.com", Pass);
                        client.Host = "smtp.office365.com";  //Gmail works on Server Secured Layer
                        client.Port = 587;
                        client.EnableSsl = true;
                        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                        try
                        {
                            client.Send(mail);
                            return 1;
                        }
                        catch { return 0; }
                    }
                }
            }
            return ReturnValue;
        }

        [WebMethod]
        public static int DeleteUser(int ResignationId, string Remark)
        {
            int ReturnValue = 0;
            DataTable dt = new bllMaster().GetResignationDetails(ResignationId);
            if (dt != null)
            {
                string Code = new bllMaster().GetCodeFromEmployeeId(Convert.ToInt32(dt.Rows[0]["EmployeeID"]));
                string ResignationDate = Convert.ToString(dt.Rows[0]["ResignationDate"]);
                string ResignationType = Convert.ToString(dt.Rows[0]["ResignationType"]);
                string lastWorkingDate = Convert.ToString(dt.Rows[0]["LastWorkingDate"]);
                int AddedBy = int.Parse(HttpContext.Current.User.Identity.Name.ToString());
                string DropOutDate = DateTime.Now.ToString("dd-MMM-yyyy");

                Hashtable htParam = new Hashtable();
                htParam.Add("Code", Code);
                htParam.Add("ResignationDate", ResignationDate);
                htParam.Add("Reason", Convert.ToString(dt.Rows[0]["Remark"]));
                string PM = new bllMaster().GetCodeFromEmployeeId(int.Parse(HttpContext.Current.User.Identity.Name.ToString()));
                htParam.Add("HRRemark", PM + " :: " + DateTime.Now.ToString("dd-MMM-yyyy hh:mm tt") + " :: " + Remark);
                htParam.Add("DropOutDate", DropOutDate);
                htParam.Add("ResignedType", ResignationType);
                htParam.Add("LastWorkingDate", lastWorkingDate);
                htParam.Add("DropOutBy", AddedBy);

                ReturnValue = new bllMaster().DropOutUser(htParam);

                if (ReturnValue > 0)
                    DeleteUserEmail(dt, Remark);
            }
            return ReturnValue;
        }

        public static int DeleteUserEmail(DataTable dtResigned, string Remark)
        {
            int ReturnValue = 1;
            StringBuilder head = new StringBuilder();
            StringBuilder body = new StringBuilder();
            StringBuilder footer = new StringBuilder();

            string EmailType = string.Empty;
            string ToAddress = string.Empty;
            string ToCC = string.Empty;
            string ToBCC = string.Empty;


            if (int.Parse(HttpContext.Current.User.Identity.Name.ToString()) == 255)
                EmailType = "Droup Out Employee - Solapur";
            else
                EmailType = "Droup Out Employee";


            DataTable dtInit = new bllLogin().GetUserInformation(int.Parse(HttpContext.Current.User.Identity.Name.ToString()));
            if (dtInit != null)
            {
                DataTable dt = new bllLogin().GetUserInformation(Convert.ToInt32(dtResigned.Rows[0]["EmployeeID"]));
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {

                        // DataTable dtEmail = new bllLogin().GetUserPmDomainLocationEmailInfo(Convert.ToInt32(dtResigned.Rows[0]["EmployeeID"]), EmailType);
                        DataTable dtEmail = new bllLogin().GetUserPmDomainLocationEmailInfo(Convert.ToInt32(dtResigned.Rows[0]["EmployeeID"]), "Resignation");
                        ToAddress = Convert.ToString(dtEmail.Rows[0]["ToResg_Step2"]);
                        ToCC = Convert.ToString(dtEmail.Rows[0]["CCResg_Step2"]);
                        ToBCC = Convert.ToString(dtEmail.Rows[0]["BCC"]);

                        string locationHead = Convert.ToString(dtEmail.Rows[0]["LocationHeadName"]);
                        string domainHead = Convert.ToString(dtEmail.Rows[0]["DomainHeadName"]);
                        if (locationHead == "")
                            locationHead = domainHead;

                        int NoOfDays_1 = 0;
                        string ResignationStatus = "";
                        if (Convert.ToString(dtResigned.Rows[0]["Status"]) == "Accept")
                        {
                            ResignationStatus = "Approved";
                        }
                        else
                        {
                            ResignationStatus = "Rejected";
                        }

                        head.Append(GetProfessionalResignationEmailHead());
                        body.Append(GetProfessionalResignationEmailHeader() +
                            "<tr><td style=\"font-family:Arial,Helvetica,sans-serif;text-align:left; font-size:12px;\" colspan=\"2\"><b>Dear Sir/Madam,<br />Employee " + Convert.ToString(dt.Rows[0]["FullName"]) + " has been dropped out.<br /><br /></b></td></tr>" +
                            "<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:13px 16px;background-color:#edf4fb;border-bottom:1px solid #dfe6ef;text-align:left;font-size:14px;line-height:20px;font-weight:bold;color:#174a7e;\" colspan=\"2\"><b>Employee Basic Details</b></td></tr>" +
                            "<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Name:</b></td><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dt.Rows[0]["Code"]) + " : " + Convert.ToString(dt.Rows[0]["FullName"]) + "</td></tr>" +
                            "<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Working Branch:</b></td><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dt.Rows[0]["WorkingBranchName"]) + "</td></tr>" +
                            "<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Joining Date:</b></td><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dt.Rows[0]["JoiningDate"]) + "</td></tr>" +
                            "<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Job Type:</b></td><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dt.Rows[0]["JobType"]) + " </td></tr>" +
                            "<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Domain:</b></td><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dt.Rows[0]["DomainName"]) + "</td></tr>" +
                            "<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Department:</b></td><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dt.Rows[0]["DepartmentName"]) + "</td></tr>" +
                            "<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Designation:</b></td><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dt.Rows[0]["DesignationName"]) + "</td></tr>" +
                            "<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Reporting Manager:</b></td><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dt.Rows[0]["ReportingManager"]) + "</td></tr>" +
                                       "<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;background-color:#f8fafc;border-bottom:1px solid #e6ebf1;font-size:13px;font-weight:bold;color:#52637a;\">Domain Head</td><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;color:#25324b;\">" + domainHead + "</td></tr>" +
                            "<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;background-color:#f8fafc;border-bottom:1px solid #e6ebf1;font-size:13px;font-weight:bold;color:#52637a;\">Location Head</td><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;color:#25324b;\">" + locationHead + "</td></tr>" +

                            "<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:13px 16px;background-color:#edf4fb;border-bottom:1px solid #dfe6ef;text-align:left;font-size:14px;line-height:20px;font-weight:bold;color:#174a7e;\" colspan=\"2\"><b>Resignation Details</b></td></tr>" +
                            "<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:13px 16px;background-color:#edf4fb;border-bottom:1px solid #dfe6ef;text-align:left;font-size:14px;line-height:20px;font-weight:bold;color:#174a7e;\" colspan=\"2\"><b> :: Step 1 :: </b></td></tr>" +
                            "<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Resignation Type:</b></td><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(Convert.ToString(dtResigned.Rows[0]["ResignationType"])) + "</td></tr>");
                        if (Convert.ToString(dtResigned.Rows[0]["ResignationType"]) == "Termination")
                        {
                            string NoOfDays1 = (Convert.ToDateTime(dt.Rows[0]["LastLoginDate"]) - Convert.ToDateTime(dt.Rows[0]["LastLoginDate"])).TotalDays.ToString();
                            NoOfDays_1 = Convert.ToInt32(NoOfDays1) + 1;
                            body.Append("<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Notice Period:</b></td><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>From:</b> " + Convert.ToString(dt.Rows[0]["LastLoginDate"]) + " <b>To:</b> " + Convert.ToString(dt.Rows[0]["LastLoginDate"]) + " :: <b>No of Days:</b> " + Convert.ToString(0) + "</td></tr>");
                            body.Append("<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Reason to terminate:</b></td><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dtResigned.Rows[0]["Reasontoterminate"]) + " </td></tr> ");
                            body.Append("<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Step 1 Remark:</b></td><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dtResigned.Rows[0]["Remark"]) + " </td></tr> ");
                        }
                        else if (Convert.ToString(dtResigned.Rows[0]["ResignationType"]) == "Absconding")
                        {
                            string NoOfDays1 = (Convert.ToDateTime(dt.Rows[0]["LastLoginDate"]) - Convert.ToDateTime(dt.Rows[0]["LastLoginDate"])).TotalDays.ToString();
                            NoOfDays_1 = Convert.ToInt32(NoOfDays1) + 1;
                            body.Append("<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Notice Period:</b></td><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>From:</b> " + Convert.ToString(dt.Rows[0]["LastLoginDate"]) + " <b>To:</b> " + Convert.ToString(dt.Rows[0]["LastLoginDate"]) + " :: <b>No of Days:</b> " + Convert.ToString(0) + "</td></tr>");
                            body.Append("<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Step 1 Remark:</b></td><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dtResigned.Rows[0]["Remark"]) + " </td></tr> ");
                        }
                        else
                        {
                            string NoOfDays1 = (Convert.ToDateTime(dtResigned.Rows[0]["LastWorkingDate"]) - Convert.ToDateTime(dtResigned.Rows[0]["ResignationDate"])).TotalDays.ToString();
                            NoOfDays_1 = Convert.ToInt32(NoOfDays1) + 1;
                            body.Append("<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Notice Period:</b></td><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>From:</b> " + Convert.ToString(dtResigned.Rows[0]["ResignationDate"]) + " <b>To:</b> " + Convert.ToString(dtResigned.Rows[0]["LastWorkingDate"]) + " :: <b>No of Days:</b> " + Convert.ToString(NoOfDays_1) + "</td></tr>");
                            body.Append("<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Step 1 Remark:</b></td><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dtResigned.Rows[0]["Remark"]) + " </td></tr> ");
                        }
                        body.Append("<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:13px 16px;background-color:#edf4fb;border-bottom:1px solid #dfe6ef;text-align:left;font-size:14px;line-height:20px;font-weight:bold;color:#174a7e;\" colspan=\"2\"><b> :: Step 2 :: </b></td></tr>" +
                            "<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Resignation Status:</b></td><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(ResignationStatus) + " </td></tr> " +
                            "<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Step 2 Remark:</b></td><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dtResigned.Rows[0]["UnitHeadRemark"]) + " </td></tr> " +
                        "<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Latest Login Date:</b></td><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dt.Rows[0]["LastLoginDate"]) + "</td></tr>");
                        if (Convert.ToString(dtResigned.Rows[0]["ExitFormalitiesCompleted"]) == "True")
                        {
                            body.Append("<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:13px 16px;background-color:#edf4fb;border-bottom:1px solid #dfe6ef;text-align:left;font-size:14px;line-height:20px;font-weight:bold;color:#174a7e;\" colspan=\"2\"><b> :: Exit Formality Details :: </b></td></tr>" +
                            "<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Exit Formalities Completed?:</b></td><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">Yes</td></tr>" +
                            "<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Exit Formalities Completion Remark:</b></td><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dtResigned.Rows[0]["ExitFormalitiesRemark"]) + "</td></tr>");
                        }

                        body.Append("<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:13px 16px;background-color:#edf4fb;border-bottom:1px solid #dfe6ef;text-align:left;font-size:14px;line-height:20px;font-weight:bold;color:#174a7e;\" colspan=\"2\"><b> :: Step 3 :: </b></td></tr>");
                        string PM = new bllMaster().GetCodeFromEmployeeId(int.Parse(HttpContext.Current.User.Identity.Name.ToString()));
                        body.Append("<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Remark:</b></td><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + PM + " :: " + DateTime.Now.ToString("dd-MMM-yyyy hh:mm tt") + " :: " + Convert.ToString(Remark) + " </td></tr> ");

                        body.Append("</table>");
                        footer.Append(GetProfessionalResignationEmailFooter());

                        string Pass = new bllMaster().GetPassword("ackdata");

                        MailMessage mail = new MailMessage();
                        mail.From = new MailAddress("ack@infinity-data.com", "HRMS", System.Text.Encoding.UTF8);
                        mail.To.Add(ToAddress);
                        mail.CC.Add(ToCC);
                        mail.Bcc.Add(ToBCC);
                        mail.Subject = "Step 3:- User " + Convert.ToString(dt.Rows[0]["Code"]) + " has been dropped out.";
                        mail.Body = head.ToString() + body.ToString() + footer.ToString();
                        mail.IsBodyHtml = true;

                        mail.Priority = System.Net.Mail.MailPriority.High;
                        SmtpClient client = new SmtpClient();
                        client.UseDefaultCredentials = false;
                        client.Credentials = new System.Net.NetworkCredential("ack@infinity-data.com", Pass);
                        client.Host = "smtp.office365.com";  //Gmail works on Server Secured Layer
                        client.Port = 587;
                        client.EnableSsl = true;
                        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                        try
                        {
                            client.Send(mail);
                            return 1;
                        }
                        catch { return 0; }
                    }
                }
            }
            return ReturnValue;
        }

        public static int DeleteUserEmail_PendingEmails()
        {
            int ReturnValue = 1;
            int ResignationId = 0;
            string Remark = "";// "TYO :: 06-Dec-2026 11:57 PM :: Due to health issue she was unable to continue. (Exit formalities completed)";
            
            DataTable dtResigned = new bllMaster().GetResignationDetails(ResignationId);

            StringBuilder head = new StringBuilder();
            StringBuilder body = new StringBuilder();
            StringBuilder footer = new StringBuilder();

            string EmailType = string.Empty;
            string ToAddress = string.Empty;
            string ToCC = string.Empty;
            string ToBCC = string.Empty;

            if (int.Parse(HttpContext.Current.User.Identity.Name.ToString()) == 255)
                EmailType = "Droup Out Employee - Solapur";
            else
                EmailType = "Droup Out Employee";

            DataTable dtInit = new bllLogin().GetUserInformation(int.Parse(HttpContext.Current.User.Identity.Name.ToString()));
            if (dtInit != null)
            {
                DataTable dt = new bllLogin().GetUserInformation(Convert.ToInt32(dtResigned.Rows[0]["EmployeeID"]));
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {

                        // DataTable dtEmail = new bllLogin().GetUserPmDomainLocationEmailInfo(Convert.ToInt32(dtResigned.Rows[0]["EmployeeID"]), EmailType);
                        DataTable dtEmail = new bllLogin().GetUserPmDomainLocationEmailInfo(Convert.ToInt32(dtResigned.Rows[0]["EmployeeID"]), "Resignation");
                        //ToAddress = "b.shubhangi@infinity-data.com";
                        //ToCC = "n.nilkanth@infinity-data.com"; 
                        //ToBCC = "b.shubhangi@infinity-data.com";

                        ToAddress =  Convert.ToString(dtEmail.Rows[0]["ToResg_Step2"]);
                        ToCC =  Convert.ToString(dtEmail.Rows[0]["CCResg_Step2"]);
                        ToBCC =  Convert.ToString(dtEmail.Rows[0]["BCC"]);

                        string locationHead = Convert.ToString(dtEmail.Rows[0]["LocationHeadName"]);
                        string domainHead = Convert.ToString(dtEmail.Rows[0]["DomainHeadName"]);
                        if (locationHead == "")
                            locationHead = domainHead;

                        int NoOfDays_1 = 0;
                        string ResignationStatus = "";
                        if (Convert.ToString(dtResigned.Rows[0]["Status"]) == "Accept")
                        {
                            ResignationStatus = "Approved";
                        }
                        else
                        {
                            ResignationStatus = "Rejected";
                        }

                        head.Append(GetProfessionalResignationEmailHead());
                        body.Append(GetProfessionalResignationEmailHeader() +
                            "<tr><td style=\"font-family:Arial,Helvetica,sans-serif;text-align:left; font-size:12px;\" colspan=\"2\"><b>Dear Sir/Madam,<br />Employee " + Convert.ToString(dt.Rows[0]["FullName"]) + " has been dropped out.<br /><br /></b></td></tr>" +
                            "<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:13px 16px;background-color:#edf4fb;border-bottom:1px solid #dfe6ef;text-align:left;font-size:14px;line-height:20px;font-weight:bold;color:#174a7e;\" colspan=\"2\"><b>Employee Basic Details</b></td></tr>" +
                            "<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Name:</b></td><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dt.Rows[0]["Code"]) + " : " + Convert.ToString(dt.Rows[0]["FullName"]) + "</td></tr>" +
                            "<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Working Branch:</b></td><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dt.Rows[0]["WorkingBranchName"]) + "</td></tr>" +
                            "<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Joining Date:</b></td><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dt.Rows[0]["JoiningDate"]) + "</td></tr>" +
                            "<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Job Type:</b></td><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dt.Rows[0]["JobType"]) + " </td></tr>" +
                            "<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Domain:</b></td><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dt.Rows[0]["DomainName"]) + "</td></tr>" +
                            "<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Department:</b></td><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dt.Rows[0]["DepartmentName"]) + "</td></tr>" +
                            "<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Designation:</b></td><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dt.Rows[0]["DesignationName"]) + "</td></tr>" +
                            "<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Reporting Manager:</b></td><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dt.Rows[0]["ReportingManager"]) + "</td></tr>" +
                                       "<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;background-color:#f8fafc;border-bottom:1px solid #e6ebf1;font-size:13px;font-weight:bold;color:#52637a;\">Domain Head</td><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;color:#25324b;\">" + domainHead + "</td></tr>" +
                            "<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;background-color:#f8fafc;border-bottom:1px solid #e6ebf1;font-size:13px;font-weight:bold;color:#52637a;\">Location Head</td><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;color:#25324b;\">" + locationHead + "</td></tr>" +

                            "<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:13px 16px;background-color:#edf4fb;border-bottom:1px solid #dfe6ef;text-align:left;font-size:14px;line-height:20px;font-weight:bold;color:#174a7e;\" colspan=\"2\"><b>Resignation Details</b></td></tr>" +
                            "<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:13px 16px;background-color:#edf4fb;border-bottom:1px solid #dfe6ef;text-align:left;font-size:14px;line-height:20px;font-weight:bold;color:#174a7e;\" colspan=\"2\"><b> :: Step 1 :: </b></td></tr>" +
                            "<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Resignation Type:</b></td><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(Convert.ToString(dtResigned.Rows[0]["ResignationType"])) + "</td></tr>");
                        if (Convert.ToString(dtResigned.Rows[0]["ResignationType"]) == "Termination")
                        {
                            string NoOfDays1 = (Convert.ToDateTime(dt.Rows[0]["LastLoginDate"]) - Convert.ToDateTime(dt.Rows[0]["LastLoginDate"])).TotalDays.ToString();
                            NoOfDays_1 = Convert.ToInt32(NoOfDays1) + 1;
                            body.Append("<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Notice Period:</b></td><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>From:</b> " + Convert.ToString(dt.Rows[0]["LastLoginDate"]) + " <b>To:</b> " + Convert.ToString(dt.Rows[0]["LastLoginDate"]) + " :: <b>No of Days:</b> " + Convert.ToString(0) + "</td></tr>");
                            body.Append("<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Reason to terminate:</b></td><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dtResigned.Rows[0]["Reasontoterminate"]) + " </td></tr> ");
                            body.Append("<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Step 1 Remark:</b></td><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dtResigned.Rows[0]["Remark"]) + " </td></tr> ");
                        }
                        else if (Convert.ToString(dtResigned.Rows[0]["ResignationType"]) == "Absconding")
                        {
                            string NoOfDays1 = (Convert.ToDateTime(dt.Rows[0]["LastLoginDate"]) - Convert.ToDateTime(dt.Rows[0]["LastLoginDate"])).TotalDays.ToString();
                            NoOfDays_1 = Convert.ToInt32(NoOfDays1) + 1;
                            body.Append("<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Notice Period:</b></td><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>From:</b> " + Convert.ToString(dt.Rows[0]["LastLoginDate"]) + " <b>To:</b> " + Convert.ToString(dt.Rows[0]["LastLoginDate"]) + " :: <b>No of Days:</b> " + Convert.ToString(0) + "</td></tr>");
                            body.Append("<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Step 1 Remark:</b></td><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dtResigned.Rows[0]["Remark"]) + " </td></tr> ");
                        }
                        else
                        {
                            string NoOfDays1 = (Convert.ToDateTime(dtResigned.Rows[0]["LastWorkingDate"]) - Convert.ToDateTime(dtResigned.Rows[0]["ResignationDate"])).TotalDays.ToString();
                            NoOfDays_1 = Convert.ToInt32(NoOfDays1) + 1;
                            body.Append("<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Notice Period:</b></td><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>From:</b> " + Convert.ToString(dtResigned.Rows[0]["ResignationDate"]) + " <b>To:</b> " + Convert.ToString(dtResigned.Rows[0]["LastWorkingDate"]) + " :: <b>No of Days:</b> " + Convert.ToString(NoOfDays_1) + "</td></tr>");
                            body.Append("<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Step 1 Remark:</b></td><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dtResigned.Rows[0]["Remark"]) + " </td></tr> ");
                        }
                        body.Append("<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:13px 16px;background-color:#edf4fb;border-bottom:1px solid #dfe6ef;text-align:left;font-size:14px;line-height:20px;font-weight:bold;color:#174a7e;\" colspan=\"2\"><b> :: Step 2 :: </b></td></tr>" +
                            "<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Resignation Status:</b></td><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(ResignationStatus) + " </td></tr> " +
                            "<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Step 2 Remark:</b></td><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dtResigned.Rows[0]["UnitHeadRemark"]) + " </td></tr> " +
                        "<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Latest Login Date:</b></td><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dt.Rows[0]["LastLoginDate"]) + "</td></tr>");
                        if (Convert.ToString(dtResigned.Rows[0]["ExitFormalitiesCompleted"]) == "True")
                        {
                            body.Append("<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:13px 16px;background-color:#edf4fb;border-bottom:1px solid #dfe6ef;text-align:left;font-size:14px;line-height:20px;font-weight:bold;color:#174a7e;\" colspan=\"2\"><b> :: Exit Formality Details :: </b></td></tr>" +
                            "<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Exit Formalities Completed?:</b></td><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">Yes</td></tr>" +
                            "<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Exit Formalities Completion Remark:</b></td><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + Convert.ToString(dtResigned.Rows[0]["ExitFormalitiesRemark"]) + "</td></tr>");
                        }

                        body.Append("<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:13px 16px;background-color:#edf4fb;border-bottom:1px solid #dfe6ef;text-align:left;font-size:14px;line-height:20px;font-weight:bold;color:#174a7e;\" colspan=\"2\"><b> :: Step 3 :: </b></td></tr>");
                        string PM = new bllMaster().GetCodeFromEmployeeId(int.Parse(HttpContext.Current.User.Identity.Name.ToString()));
                        body.Append("<tr><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\"><b>Remark:</b></td><td style=\"font-family:Arial,Helvetica,sans-serif;padding:11px 16px;border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" +  Convert.ToString(Remark) + " </td></tr> ");

                        body.Append("</table>");
                        footer.Append(GetProfessionalResignationEmailFooter());

                        string Pass = new bllMaster().GetPassword("ackdata");

                        MailMessage mail = new MailMessage();
                        mail.From = new MailAddress("ack@infinity-data.com", "HRMS", System.Text.Encoding.UTF8);
                        mail.To.Add(ToAddress);
                        mail.CC.Add(ToCC);
                        mail.Bcc.Add(ToBCC);
                        mail.Subject = "Step 3:- User " + Convert.ToString(dt.Rows[0]["Code"]) + " has been dropped out.";
                        mail.Body = head.ToString() + body.ToString() + footer.ToString();
                        mail.IsBodyHtml = true;

                        mail.Priority = System.Net.Mail.MailPriority.High;
                        SmtpClient client = new SmtpClient();
                        client.UseDefaultCredentials = false;
                        client.Credentials = new System.Net.NetworkCredential("ack@infinity-data.com", Pass);
                        client.Host = "smtp.office365.com";  //Gmail works on Server Secured Layer
                        client.Port = 587;
                        client.EnableSsl = true;
                        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                        try
                        {
                            client.Send(mail);
                            return 1;
                        }
                        catch { return 0; }
                    }
                }
            }
            return ReturnValue;
        }

        [WebMethod]
        public static string GetDirectDropoutEmployees()
        {
            DataTable dt1 = new bllMaster().GetDirectDropoutEmployees();
            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
            Dictionary<string, object> row;
            foreach (DataRow dr in dt1.Rows)
            {
                row = new Dictionary<string, object>();
                foreach (DataColumn col in dt1.Columns)
                {
                    row.Add(col.ColumnName, dr[col]);
                }
                rows.Add(row);
            }
            JavaScriptSerializer ser = new JavaScriptSerializer();
            ser.MaxJsonLength = int.MaxValue;
            return ser.Serialize(rows);
        }

        [WebMethod]
        public static int DirectDropoutUser(int ResignationId, string Remark)
        {
            int ReturnValue = 0;

            DataTable dt = new bllMaster().GetResignationDetails(ResignationId);
            if (dt != null)
            {
                string Code = new bllMaster().GetCodeFromEmployeeId(Convert.ToInt32(dt.Rows[0]["EmployeeID"]));
                string ResignationDate = Convert.ToString(dt.Rows[0]["ResignationDate"]);
                string ResignationType = Convert.ToString(dt.Rows[0]["ResignationType"]);
                string lastWorkingDate = Convert.ToString(dt.Rows[0]["LastWorkingDate"]);
                int AddedBy = int.Parse(HttpContext.Current.User.Identity.Name.ToString());
                string DropOutDate = DateTime.Now.ToString("dd-MMM-yyyy");

                Hashtable htParam = new Hashtable();
                htParam.Add("Code", Code);
                htParam.Add("ResignationDate", ResignationDate);
                htParam.Add("Reason", Convert.ToString(dt.Rows[0]["Remark"]));
                string PM = new bllMaster().GetCodeFromEmployeeId(int.Parse(HttpContext.Current.User.Identity.Name.ToString()));
                htParam.Add("HRRemark", PM + " :: " + DateTime.Now.ToString("dd-MMM-yyyy hh:mm tt") + " :: " + Remark);
                htParam.Add("DropOutDate", DropOutDate);
                htParam.Add("ResignedType", ResignationType);
                htParam.Add("LastWorkingDate", lastWorkingDate);
                htParam.Add("DropOutBy", AddedBy);

                ReturnValue = new bllMaster().DropOutUser(htParam);
            }
            return ReturnValue;
        }

        private static void AppendNoticeEmailSection(StringBuilder body, string title)
        {
            body.Append("<tr><td colspan=\"2\" bgcolor=\"#edf4fb\" style=\"padding:13px 16px;background-color:#edf4fb;border-bottom:1px solid #dfe6ef;text-align:left;font-size:14px;line-height:20px;font-weight:bold;color:#174a7e;\"><b>" + title + "</b></td></tr>");
        }

        private static void AppendNoticeEmailRow(StringBuilder body, string label, string value, bool highlight = false)
        {
            // Inline cell colors keep the professional template intact in Outlook.
            string labelBackground = highlight ? "#fff7dc" : "#f8fafc";
            string valueBackground = highlight ? "#fff7dc" : "#ffffff";
            body.Append("<tr" + (highlight ? " class=\"notice-email-highlight\" style=\"background-color:#fff7dc;\"" : "") +
                "><td width=\"38%\" bgcolor=\"" + labelBackground + "\" style=\"padding:11px 16px;background-color:" + labelBackground + ";border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;font-weight:bold;color:#52637a;\">" + label +
                "</td><td bgcolor=\"" + valueBackground + "\" style=\"padding:11px 16px;background-color:" + valueBackground + ";border-bottom:1px solid #e6ebf1;font-size:13px;line-height:20px;color:#25324b;\">" + value + "</td></tr>");
        }

        private static string GetProfessionalResignationEmailHead()
        {
            return "<!doctype html><html><head><meta charset=\"utf-8\"><meta name=\"viewport\" content=\"width=device-width,initial-scale=1\">" +
                "<style type=\"text/css\">" +
                "body{margin:0!important;padding:0!important;background-color:#f1f5f9!important;}" +
                ".email-background{width:100%!important;background-color:#f1f5f9!important;font-family:Arial,'Helvetica Neue',sans-serif!important;color:#1e293b!important;}" +
                ".email-card{width:100%!important;max-width:680px!important;background-color:#ffffff!important;border:1px solid #e2e8f0!important;border-radius:16px!important;}" +
                ".email-details{width:100%!important;border:1px solid #dfe6ef!important;border-radius:8px!important;border-collapse:separate!important;border-spacing:0!important;font-family:Arial,Helvetica,sans-serif!important;}" +
                ".email-details td{padding:11px 16px!important;border:0!important;border-bottom:1px solid #e6ebf1!important;font-family:Arial,Helvetica,sans-serif!important;font-size:13px!important;line-height:20px!important;color:#25324b!important;text-align:left!important;}" +
                ".email-details td:first-child:not([colspan]){width:38%!important;background-color:#f8fafc!important;font-weight:bold!important;color:#52637a!important;}" +
                ".email-details tr:first-child td[colspan=\"2\"]{padding:20px 16px!important;background-color:#ffffff!important;font-size:15px!important;line-height:24px!important;color:#52637a!important;}" +
                ".email-details td[colspan=\"2\"][style*=\"text-align:center\"]{padding:13px 16px!important;background-color:#edf4fb!important;font-size:14px!important;line-height:20px!important;font-weight:bold!important;color:#174a7e!important;}" +
                ".email-details tr[style*=\"background-color:yellow\"] td{background-color:#fff7dc!important;}" +
                ".email-details tr.notice-email-highlight td{background-color:#fff7dc!important;}" +
                ".email-details tr:last-child td{border-bottom:0!important;}" +
                "</style></head><body>";
        }

        private static string GetProfessionalResignationEmailHeader()
        {
            return "<table role=\"presentation\" class=\"email-background\" width=\"100%\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" style=\"width:100%;background-color:#f1f5f9;font-family:Arial,'Helvetica Neue',sans-serif;color:#1e293b;\"><tr><td align=\"left\" style=\"padding:20px 16px;text-align:left;\">" +
                "<table role=\"presentation\" class=\"email-card\" width=\"680\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" style=\"width:100%;max-width:680px;background-color:#ffffff;border:1px solid #e2e8f0;border-radius:16px;overflow:hidden;\">" +
                "<tr><td bgcolor=\"#173b70\" style=\"padding:15px 24px;background-color:#173b70;border-bottom:3px solid #2f80ed;text-align:left;\"><table role=\"presentation\" width=\"100%\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" style=\"width:100%;background-color:#173b70;\"><tr><td bgcolor=\"#173b70\" style=\"color:#bfdbfe;font-size:10px;font-weight:700;line-height:14px;letter-spacing:1.2px;text-transform:uppercase;mso-line-height-rule:exactly;\">INFINITY IPS &nbsp;/&nbsp; HRMS</td></tr><tr><td height=\"4\" bgcolor=\"#173b70\" style=\"height:4px;font-size:0;line-height:4px;mso-line-height-rule:exactly;\">&nbsp;</td></tr><tr><td bgcolor=\"#173b70\" style=\"color:#ffffff;font-size:22px;font-weight:700;line-height:27px;mso-line-height-rule:exactly;\">Resignation</td></tr></table></td></tr>" +
                "<tr><td style=\"padding:24px;\"><table role=\"presentation\" class=\"email-details\" width=\"100%\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\" style=\"width:100%;border:1px solid #e2e8f0;border-radius:10px;border-collapse:separate;border-spacing:0;font-family:Arial,'Helvetica Neue',sans-serif;\">";
        }

        private static string GetProfessionalResignationEmailFooter()
        {
            return "<p style=\"margin:26px 0 0;color:#475569;font-family:Arial,'Helvetica Neue',sans-serif;font-size:13px;line-height:20px;\">Regards,<br><strong style=\"color:#0f172a;\">Infinity IPS</strong></p></td></tr>" +
                "<tr><td style=\"padding:18px 32px;background-color:#f8fafc;border-top:1px solid #e2e8f0;color:#94a3b8;font-family:Arial,'Helvetica Neue',sans-serif;font-size:11px;line-height:17px;text-align:center;\">This is an automated notification from HRMS. Please do not reply to this email.</td></tr>" +
                "</table></td></tr></table></body></html>";
        }
    }
}
