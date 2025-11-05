using DesignTicketing_system.DataAccessLayer.DAL;
using DesignTicketing_system.DataAccessLayer.IDAL.project;
using DesignTicketing_system.Models.commonsetting;
using DesignTicketing_system.Models.Project;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace DesignTicketing_system.Controllers
{
    public class ProjectController : Controller
    {
        IDALProject project=new DALproject();
        // GET: Project
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult addproject()
        {


            return View();

        }

         [HttpPost]
        public JsonResult AddsharedFlow(ProjectModel objModel)
        {
            var result = project.Addsharedlow(objModel);
            return Json(result);
        }
        public JsonResult Activeshareflow(int id, bool Active)
        {
            var result = project.Activeshareflow(id, Active);
            return Json(result);
        }

        [HttpDelete]
        public JsonResult Deleteshared(int id, bool Active)
        {
            var result = project.Deleteshared(id, Active);
            return Json(result);
        }
        public ActionResult GetsharedFlowList(DataTableParams dataTableParams)
        {
            List<ProjectModel> lstmailLog = new List<ProjectModel>();

            string searchText = dataTableParams.searchText;
            string sortColumn = dataTableParams.sortColumn;
            string sortDirection = dataTableParams.sortDirection;
            int start = dataTableParams.start;
            int length = dataTableParams.length;

            lstmailLog = project.GetsharedFlowList(start, length, searchText, sortColumn, sortDirection);

            return Json(new
            {
                iTotalRecords = lstmailLog.Count > 0 ? lstmailLog[0].total_records : 0,
                iTotalDisplayRecords = lstmailLog.Count > 0 ? lstmailLog[0].total_records : 0,
                aaData = lstmailLog
            }, JsonRequestBehavior.AllowGet);
        }
    }
}
