using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using WebPortal.App_Code.BLL;

namespace WebPortal.Accounts
{
    public partial class IncrementProposalWizard : Page
    {
        protected void Page_Load(object sender, EventArgs e) { }
        private static int UserId { get { int id; if (!int.TryParse(HttpContext.Current.User.Identity.Name, out id)) throw new HttpException(401,"Authentication required."); return id; } }
        private static List<Dictionary<string,object>> Rows(DataTable table) { return table.AsEnumerable().Select(r => table.Columns.Cast<DataColumn>().ToDictionary(c => c.ColumnName, c => r[c] == DBNull.Value ? null : r[c])).ToList(); }
        [WebMethod] public static object LoadStep(int step) { var b=new bllIncrementProposalWizard(); return new { underwriting=bllIncrementProposalWizard.IsUnderwriting(UserId), canSeeSalary=UserId==7036, rows=Rows(step==1?b.Eligible(UserId):step==2?b.Selected(UserId):b.Final(UserId)) }; }
        [WebMethod] public static int AddEmployees(List<string> codes) { if(codes==null||codes.Count==0) throw new ArgumentException("Select at least one employee."); var b=new bllIncrementProposalWizard(); int result=0; foreach(string code in codes.Where(x=>!string.IsNullOrWhiteSpace(x)).Distinct()) result=b.Add(code,UserId); return result; }
        [WebMethod] public static int SaveProposal(Dictionary<string,object> row) { if(row==null||!row.ContainsKey("Code")) throw new ArgumentException("Invalid proposal."); return new bllIncrementProposalWizard().Save(row,UserId); }
        [WebMethod] public static int FinalizeProposal(int proposalId,string code,string remark) { return new bllIncrementProposalWizard().Finalize(proposalId,code,remark,HttpContext.Current.Request.UserHostAddress,UserId); }
        [WebMethod] public static object AddInDatabase(List<Dictionary<string, object>> proposals)
        {
            if (proposals == null || proposals.Count == 0) throw new ArgumentException("Select at least one employee.");
            var bll = new bllIncrementProposalWizard(); int saved = 0;
            foreach (Dictionary<string, object> proposal in proposals)
            {
                string code = Convert.ToString(proposal["Code"]);
                int proposalId = Convert.ToInt32(proposal["ProposalID"]);
                int result = bll.Finalize(proposalId, code, "Final Discussion Done", HttpContext.Current.Request.UserHostAddress, UserId);
                if (result == -1) return new { saved = saved, failedCode = code, message = "Details of " + code + " are not added in database because increment % is zero." };
                if (result > 0) saved++;
            }
            return new { saved = saved, failedCode = "", message = saved > 0 ? "Records saved successfully." : "Error saving records." };
        }
        [WebMethod] public static object LoadReport(string category) { DataSet ds=new bllIncrementProposalWizard().Report(UserId,category); return ds.Tables.Cast<DataTable>().Select(Rows).ToList(); }
    }
}
