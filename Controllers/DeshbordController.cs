using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DesignTicketing_system.DataAccessLayer.DAL.Deshbord;
using DesignTicketing_system.DataAccessLayer.DAL.ticket;
using DesignTicketing_system.DataAccessLayer.IDAL.Deshbord;
using DesignTicketing_system.DataAccessLayer.IDAL.ticket;
using DesignTicketing_system.Models.Deshbord;
using DesignTicketing_system.Models.ticket;

namespace DesignTicketing_system.Controllers
{
    public class DeshbordController : Controller
    {

       
        IDALDeshbord objdALDeshbord = new DALDeshbord();

        // GET: Deshbord
        public ActionResult Index( )
        {
            //var result =  objdALDeshbord.DeshbordData(year);
            //return View(result);
            int defaultYear = DateTime.Now.Year;
            

            var monthlyData = objdALDeshbord.GetMonthlySummary(defaultYear);
            var yearlyData = objdALDeshbord.GetYearlyTicketSummary();
            var summaryData = objdALDeshbord.DeshbordData();


            ViewBag.MonthlyData = monthlyData;
            ViewBag.YearlyData = yearlyData;
            ViewBag.SelectedYear = defaultYear;

            return View(summaryData);
        }

        [HttpPost]
        public JsonResult GetMonthlyData(int year)
        {
            var monthlyData = objdALDeshbord.GetMonthlySummary(year);
            return Json(monthlyData, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetYearlyData()
        {
            var yearlyData = objdALDeshbord.GetYearlyTicketSummary();
            return Json(yearlyData, JsonRequestBehavior.AllowGet);
        }

    }
}