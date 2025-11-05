using Dapper;
using DesignTicketing_system.CustomHelper;
using DesignTicketing_system.DataAccessLayer.IDAL;
using DesignTicketing_system.DataAccessLayer.IDAL.Report;
using DesignTicketing_system.Models.ReportModel;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace DesignTicketing_system.DataAccessLayer.DAL
{
    public class DALReports : IDALReports
    {
        #region Deals Report
        public List<TicketReportModel> GetDeals(int? start, int? length, string searchText, string sortColumn, string sortDirection,
           int companyId, DateTime? fromDate, DateTime? toDate,
           string dealIdSearch, string Projectname, string Profiles, string dealActionFilter, string companyuserid)

        {
            List<TicketReportModel> lstDealReport = new List<TicketReportModel>();
            SqlConnection con = new SqlConnection(CommonHelper.GetConnectionString);
            try
            {

                con.Open();
                var cmd = new SqlCommand();
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@start_index", start);
                parameters.Add("@page_size", length);
                parameters.Add("@search_text", searchText);
                parameters.Add("@sort_column", sortColumn);
                parameters.Add("@sort_direction", sortDirection);
                parameters.Add("@companyId", companyId);
                parameters.Add("@fromDate", fromDate?.Date);
                parameters.Add("@toDate", toDate?.Date);
                parameters.Add("@dealIdSearch", dealIdSearch);
                parameters.Add("@Projectname", Projectname);
                parameters.Add("@Profiles", Profiles);
                parameters.Add("@dealActionFilter", dealActionFilter);
                parameters.Add("@companyuserid", companyuserid);
                lstDealReport = con.Query<TicketReportModel>("EXEC sproc_GetticketReport @start_index,@page_size,@search_text,@sort_column,@sort_direction,@companyId,@fromDate,@toDate,@dealIdSearch,@Projectname,@Profiles,@dealActionFilter,@companyuserid", parameters).ToList();


            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                throw ex;
            }
            finally
            {
                con.Close();
                con.Dispose();
            }
            return lstDealReport;

        }
        #endregion
    }
}