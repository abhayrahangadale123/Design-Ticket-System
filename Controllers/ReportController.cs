using DesignTicketing_system.DataAccessLayer.DAL;
using DesignTicketing_system.DataAccessLayer.DAL.ticket;
using DesignTicketing_system.DataAccessLayer.IDAL;
using DesignTicketing_system.DataAccessLayer.IDAL.Report;
using DesignTicketing_system.DataAccessLayer.IDAL.ticket;
using DesignTicketing_system.Models.categorymodel;
using DesignTicketing_system.Models.commonsetting;
using DesignTicketing_system.Models.ReportModel;
using DesignTicketing_system.Models.usermanagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace DesignTicketing_system.Controllers
{
    public class ReportController : Controller
    {
        IDALReports objDALReports = new DALReports();
        Idalticket objDALDeals = new DAlticket();
          LoginDetailModel objSession;

        // GET: Report
        public ActionResult ticket()
        {
            RequestModel objClientModel = new RequestModel();
            
            ViewBag.status = objDALDeals.GetStstus(objClientModel);
            ViewBag.profilelist = objDALDeals.Getdesigner(objClientModel);
            ViewBag.projectlist = objDALDeals.Getproject();

            // ViewBag.projectlist = new SelectList(projectlist, "id", "projectname");
            //ViewBag.profilelist = new SelectList(profilelist, "id", "Profiles");
            objSession = (LoginDetailModel)Session["UserInfo"];
            ViewBag.companyId = objSession.CompanyID;
            ViewBag.userid = objSession.UserID;
            return View();
        }

        public ActionResult GetDeals(DataTableParams dataTableParams, DateTime? fromDate, DateTime? toDate,
           string dealIdSearch, string Projectname, string Profiles, string dealActionFilter)
        {
            List<TicketReportModel> lstDealReport = new List<TicketReportModel>();

            string searchText = dataTableParams.searchText;
            string sortColumn = dataTableParams.sortColumn;
            string sortDirection = dataTableParams.sortDirection;
            int start = dataTableParams.start;
            int length = dataTableParams.length;
            int companyId = dataTableParams.companyId;
            string companyuserid = dataTableParams.CompanyUsername;
            lstDealReport = objDALReports.GetDeals(start, length, searchText, sortColumn, sortDirection, companyId, fromDate, toDate,
                                                    dealIdSearch, Projectname, Profiles, dealActionFilter, companyuserid);

            return Json(new
            {
                iTotalRecords = lstDealReport.Count > 0 ? lstDealReport[0].total_records : 0,
                iTotalDisplayRecords = lstDealReport.Count > 0 ? lstDealReport[0].total_records : 0,
                aaData = lstDealReport
            }, JsonRequestBehavior.AllowGet);
        }

    }
}