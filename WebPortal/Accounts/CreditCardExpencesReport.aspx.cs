using System;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using WebPortal.App_Code.BLL;

namespace WebPortal.Accounts
{
    public partial class CreditCardExpencesReport : Page
    {
        [WebMethod]
        public static object GetReport(string report, int year)
        {
            var identity = HttpContext.Current.User?.Identity;
            if (identity == null || !identity.IsAuthenticated || !long.TryParse(identity.Name, out long userId) || userId <= 0)
                return new { Success = false, Message = "Sign in again to view the report." };

            if (year < 2000 || year > DateTime.Today.Year + 1)
                return new { Success = false, Message = "Select a valid year." };

            try
            {
                switch (report)
                {
                    case "card":
                        using (DataTable data = new bllMaster().GetCreditCardExpencesByCard(year))
                        {
                            return FormatReport(data);
                        }
                    case "month":
                        using (DataTable data = new bllMaster().GetCreditCardExpencesByHeader(year))
                        {
                            return FormatReport(data);
                        }
                    case "details":
                        using (DataTable data = new bllMaster().GetCreditCardExpencesDetails())
                        {
                            return FormatReport(data, year);
                        }
                    default:
                        return new { Success = false, Message = "Select a valid report." };
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Credit card expenses report failed: {0}", ex);
                return new { Success = false, Message = "Unable to load credit card expenses. Please try again." };
            }
        }

        private static object FormatReport(DataTable data, int? year = null)
        {
            var columns = data.Columns.Cast<DataColumn>().Select(column => column.ColumnName).ToArray();
            var source = data.AsEnumerable();
            var selectedRows = year.HasValue
                ? source.Where(row => int.TryParse(Convert.ToString(row["Year"], CultureInfo.InvariantCulture),
                    NumberStyles.Integer, CultureInfo.InvariantCulture, out int rowYear) && rowYear == year.Value)
                : source;
            int yearIndex = year.HasValue ? data.Columns["Year"].Ordinal : -1;
            var rows = selectedRows.Select(row => row.ItemArray.Select((value, index) =>
                index == yearIndex ? Convert.ToString(value, CultureInfo.InvariantCulture) : FormatValue(value)).ToArray()).ToArray();
            return new { Success = true, Columns = columns, Rows = rows };
        }

        private static object FormatValue(object value)
        {
            if (value == DBNull.Value) return null;
            if (value is DateTime date)
                return date.ToString(date.TimeOfDay == TimeSpan.Zero ? "yyyy-MM-dd" : "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
            return value;
        }
    }
}
