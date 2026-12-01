using System.Data;
using WebPortal.App_Code.DAL;

namespace WebPortal.App_Code.BLL
{
    public sealed class bllSalarySlipDispatch
    {
        private readonly dalSalarySlipDispatch dal = new dalSalarySlipDispatch();

        public DataTable GetPending(string month, int year) { return dal.GetPending(month, year); }
        public DataTable GetSent(string month, int year) { return dal.GetSent(month, year); }
        public int InsertSentRecord(string code, string month, int year, int sendBy)
        { return dal.InsertSentRecord(code, month, year, sendBy); }
    }
}
