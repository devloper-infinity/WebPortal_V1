using System.Collections.Generic;
using System.Data;
using WebPortal.App_Code.DAL;

namespace WebPortal.App_Code.BLL
{
    public class bllIncrementProposalWizard
    {
        private readonly dalIncrementProposalWizard dal = new dalIncrementProposalWizard();
        public static bool IsUnderwriting(int userId) { return userId == 12 || userId == 216 || userId == 8726; }
        public DataTable Eligible(int userId) { return dal.GetEligibleEmployees(userId); }
        public DataTable Selected(int userId) { return dal.GetSelectedEmployees(userId, IsUnderwriting(userId)); }
        public DataTable Final(int userId) { return dal.GetFinalEmployees(userId); }
        public int Add(string code, int userId) { return dal.AddEligibleEmployee(code, userId, IsUnderwriting(userId)); }
        public int Save(IDictionary<string, object> row, int userId) { return dal.SaveProposal(row, userId, IsUnderwriting(userId)); }
        public int Finalize(int proposalId, string code, string remark, string ip, int userId) { return dal.FinalizeProposal(proposalId, code, remark, ip, userId); }
        public DataSet Report(int userId, string category) { return dal.GetDetailedReport(userId, IsUnderwriting(userId), category); }
    }
}
