using DesignTicketing_system.Models.ReportModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignTicketing_system.DataAccessLayer.IDAL.Report
{
    public interface IDALReports
    {
        List<TicketReportModel> GetDeals(int? start, int? length, string searchText, string sortColumn, string sortDirection, int companyId, DateTime? fromDate, DateTime? toDate,
             string dealIdSearch, string Projectname, string Profiles, string dealActionFilter, string companyuserid);
    }
}
    
