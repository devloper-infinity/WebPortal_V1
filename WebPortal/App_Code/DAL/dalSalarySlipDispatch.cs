using DocumentFormat.OpenXml.Bibliography;
using System;
using System.Data;
using System.Data.SqlClient;

namespace WebPortal.App_Code.DAL
{
    public sealed class dalSalarySlipDispatch
    {
        public DataTable GetPending(string month, int year)
        {
            return ExecuteTable("usp_getUsersForSendSalarySlip", command =>
            {
                command.Parameters.Add("@Month", SqlDbType.NVarChar, 15).Value = month;
                command.Parameters.Add("@Year", SqlDbType.Int).Value = year;
            });
        }

        public DataTable GetSent(string month, int year)
        {
            return ExecuteTable("usp_GetSalarySlipSentRecords", command =>
            {
                command.Parameters.Add("@Month", SqlDbType.NVarChar, 100).Value = month;
                command.Parameters.Add("@Year", SqlDbType.Int).Value = year;
            });
        }

        public int InsertSentRecord_2(string code, string month, int year, int sendBy)
        {
            using (SqlConnection connection = new SqlConnection(SQLHelper.ConnectionString))
            {
                connection.Open();

                using (SqlCommand command = connection.CreateCommand())
                {
                    command.CommandText = "usp_InsertsalarySlipRecord";
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandTimeout = 60;
                    command.Parameters.Add("@Code", SqlDbType.NVarChar, 100).Value = code;
                    command.Parameters.Add("@Month", SqlDbType.NVarChar, 100).Value = month;
                    command.Parameters.Add("@Year", SqlDbType.Int).Value = year;
                    command.Parameters.Add("@SendBy", SqlDbType.Int).Value = sendBy;

                    // Keep the command attached to the live connection at execution time.
                    if (connection.State == ConnectionState.Broken)
                    {
                        connection.Close();
                    }
                    if (connection.State != ConnectionState.Open)
                    {
                        connection.Open();
                    }
                    command.Connection = connection;
                    return command.ExecuteNonQuery();
                }
            }
        }

        public int InsertSentRecord(string code, string month, int year, int sendBy)
        {
            SqlCommand cmd = SQLHelper.GetCommand(System.Data.CommandType.StoredProcedure, "usp_InsertsalarySlipRecord");
            SQLHelper.AddParamToSQLCmd(cmd, "@Code", System.Data.SqlDbType.NVarChar, 100, System.Data.ParameterDirection.Input, code);
            SQLHelper.AddParamToSQLCmd(cmd, "@Month", System.Data.SqlDbType.NVarChar, 150, System.Data.ParameterDirection.Input, month);
            SQLHelper.AddParamToSQLCmd(cmd, "@year", System.Data.SqlDbType.Int, 500, System.Data.ParameterDirection.Input, year);
            SQLHelper.AddParamToSQLCmd(cmd, "@sendBy", System.Data.SqlDbType.Int, 10, System.Data.ParameterDirection.Input, sendBy);
            SQLHelper.AddParamToSQLCmd(cmd, "@ReturnValue", System.Data.SqlDbType.BigInt, 0, System.Data.ParameterDirection.ReturnValue, null);
            SQLHelper.ExecuteNonQueryCmd(cmd);

            int ReturnValue = Convert.ToInt32(cmd.Parameters["@ReturnValue"].Value);
            return ReturnValue;

        }
        private static DataTable ExecuteTable(string procedure, Action<SqlCommand> addParameters)
        {
            DataTable result = new DataTable();
            using (SqlConnection connection = new SqlConnection(SQLHelper.ConnectionString))
            using (SqlCommand command = new SqlCommand(procedure, connection))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 60;
                addParameters(command);
                connection.Open();
                adapter.Fill(result);
            }
            return result;
        }
    }
}
