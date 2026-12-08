using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace WebPortal.App_Code.DAL
{
    public class dalIncrementProposalWizard
    {
        private static SqlCommand Command(string procedure, params SqlParameter[] parameters)
        {
            SqlCommand command = SQLHelper.GetCommand(CommandType.StoredProcedure, procedure);
            foreach (SqlParameter parameter in parameters) command.Parameters.Add(parameter);
            return command;
        }

        private static SqlParameter P(string name, SqlDbType type, object value, int size)
        {
            SqlParameter parameter = new SqlParameter(name, type);
            if (size > 0) parameter.Size = size;
            parameter.Value = value ?? DBNull.Value;
            return parameter;
        }

        public DataTable GetEligibleEmployees(int userId)
        {
            return SQLHelper.ExecuteDataTableCmd(Command("usp_GetIncrementDueReport_Revised_Merge", P("@UserID", SqlDbType.Int, userId, 0)));
        }

        public int AddEligibleEmployee(string code, int userId, bool underwriting)
        {
            return ExecuteReturn(Command(underwriting ? "usp_InsertIncrementProposalForPM_UnderWriting" : "usp_InsertIncrementProposalForPM",
                P("@Code", SqlDbType.NVarChar, code, 10), P("@IncrementPercentageByPM", SqlDbType.BigInt, DBNull.Value, 0),
                P("@IncrementAmount", SqlDbType.BigInt, DBNull.Value, 0), P("@PMRemark", SqlDbType.NVarChar, DBNull.Value, 4000),
                P("@SalaryAfterIncrement", SqlDbType.BigInt, DBNull.Value, 0), P("@Month", SqlDbType.NVarChar, DBNull.Value, 100),
                P("@Year", SqlDbType.NVarChar, DBNull.Value, 100), P("@AddedBy", SqlDbType.BigInt, userId, 0)));
        }

        public DataTable GetSelectedEmployees(int userId, bool underwriting)
        {
            string procedure = underwriting ? "usp_InsertIncrementProposalData_UW_HVB_Local" : "usp_InsertIncrementProposalData_Revised1906";
            return SQLHelper.ExecuteDataTableCmd(Command(procedure, P("@UserID", SqlDbType.BigInt, userId, 0)));
        }

        public DataTable GetFinalEmployees(int userId)
        {
            return SQLHelper.ExecuteDataTableCmd(Command("usp_InsertIncrementProposalData_Final_HVB", P("@UserID", SqlDbType.Int, userId, 0)));
        }

        public int SaveProposal(IDictionary<string, object> values, int userId, bool underwriting)
        {
            string procedure = underwriting ? "usp_InsertIncrementProposal_Underwriting_Revised" : "usp_InsertIncrementProposal";
            SqlCommand command = Command(procedure,
                V(values,"Code",SqlDbType.NVarChar,10), V(values,"IncrementPercentageByPM",SqlDbType.Decimal,0),
                V(values,"IncrementAmount",SqlDbType.BigInt,0), V(values,"PMRemark",SqlDbType.NVarChar,4000),
                V(values,"SalaryAfterIncrement",SqlDbType.BigInt,0), V(values,"Month",SqlDbType.NVarChar,100),
                V(values,"Year",SqlDbType.NVarChar,100), V(values,"IncYearType",SqlDbType.Int,0),
                V(values,"NextDueMonth",SqlDbType.NVarChar,20), V(values,"NextDueYear",SqlDbType.Int,0),
                V(values,"IsAttnBonus",SqlDbType.Bit,0), V(values,"AttendanceBonusType",SqlDbType.NVarChar,15),
                V(values,"AttendanceBonus",SqlDbType.BigInt,0), V(values,"AttendanceBonusMonth",SqlDbType.NVarChar,20),
                V(values,"AttendanceBonusYear",SqlDbType.Int,0), V(values,"IsNightBonus",SqlDbType.Bit,0),
                V(values,"NightBonus",SqlDbType.BigInt,0), P("@MachineIP",SqlDbType.NVarChar,Get(values,"MachineIP"),100),
                P("@AddedBy",SqlDbType.BigInt,userId,0), V(values,"Status",SqlDbType.NVarChar,100),
                V(values,"QBonus",SqlDbType.NVarChar,100), V(values,"ProposalID",SqlDbType.BigInt,0),
                V(values,"RetentionBonus",SqlDbType.NVarChar,100), V(values,"ForPeriod",SqlDbType.NVarChar,100),
                V(values,"RetentionMonth",SqlDbType.NVarChar,100), V(values,"RetentionYear",SqlDbType.NVarChar,100));
            return ExecuteReturn(command);
        }

        public int FinalizeProposal(int proposalId, string code, string remark, string ipAddress, int userId)
        {
            return ExecuteReturn(Command("usp_InsertIncrementFromIncProposal", P("@ProposalID",SqlDbType.Int,proposalId,0),
                P("@AddedBy",SqlDbType.Int,userId,0), P("@Remark",SqlDbType.NVarChar,remark,4000),
                P("@AddedIP",SqlDbType.NVarChar,ipAddress,100), P("@Code",SqlDbType.NVarChar,code,100)));
        }

        public DataSet GetDetailedReport(int userId, bool underwriting, string category)
        {
            DataSet result = new DataSet();
            string[] procedures = underwriting
                ? new[] { category == "Task" ? "usp_InsertIncrementProposalData_UW_Task" : "usp_InsertIncrementProposalData_UW_Productive_ALl", "usp_GetTrackingProductionForExportThirdSheet", "usp_GetIncrementProposalSheet4_UW" }
                : new[] { category == "Task" ? "usp_IncrementProposalRecords_RevisedAllDetails_Task" : "usp_GetSecondTabForIncrementProposal_Productive_HVB", "usp_GetIncrementProposalSheet2", "usp_GetIncrementProposalSheet3", "usp_GetIncrementProposalSheet4" };
            foreach (string procedure in procedures)
            {
                DataSet ds = SQLHelper.ExecuteDataSetCmd(Command(procedure, P("@UserID",SqlDbType.BigInt,userId,0)));
                foreach (DataTable table in ds.Tables) result.Tables.Add(table.Copy());
            }
            return result;
        }

        private static object Get(IDictionary<string, object> values, string key) { object value; return values != null && values.TryGetValue(key, out value) ? value : DBNull.Value; }
        private static SqlParameter V(IDictionary<string, object> values, string key, SqlDbType type, int size) { return P("@" + key, type, Get(values,key), size); }
        private static int ExecuteReturn(SqlCommand command)
        {
            SqlParameter returnValue = command.Parameters.Add("@ReturnValue", SqlDbType.BigInt); returnValue.Direction = ParameterDirection.ReturnValue;
            SQLHelper.ExecuteNonQueryCmd(command); return Convert.ToInt32(returnValue.Value);
        }
    }
}
