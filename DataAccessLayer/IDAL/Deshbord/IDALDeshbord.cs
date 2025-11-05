using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DesignTicketing_system.Models;
using DesignTicketing_system.Models.Deshbord;

namespace DesignTicketing_system.DataAccessLayer.IDAL.Deshbord
{
    internal interface IDALDeshbord
    {
        DeshbordModel DeshbordData();
        //YearlyDashboardSummaryModel GetYearlySummary(int year);
        List<MonthlyTicketSummaryModel> GetMonthlySummary(int year);

        List<YearlyTicketSummaryModel> GetYearlyTicketSummary();


    }
}
