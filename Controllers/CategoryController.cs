using DesignTicketing_system.DataAccessLayer.DAL.category;
using DesignTicketing_system.DataAccessLayer.IDAL.category;
using DesignTicketing_system.Models.categorymodel;
using DesignTicketing_system.Models.commonsetting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace DesignTicketing_system.Controllers
{
    public class CategoryController : Controller
    {
        IDALCategory category=new DALCategory();

        // GET: Category
        public ActionResult Index()
        {
            return View();
        }
       

        public ActionResult addcategory()
        {


            return View();

        }

        [HttpPost]
        public JsonResult AddsharedFlow(categorymodel objModel)
        {
            var result = category.Addsharedlow(objModel);
            return Json(result);
        }
        public JsonResult Activeshareflow(int id, bool Active)
        {
            var result = category.Activeshareflow(id, Active);
            return Json(result);
        }

        [HttpDelete]
        public JsonResult Deleteshared(int id, bool Active)
        {
            var result = category.Deleteshared(id, Active);
            return Json(result);
        }
        public ActionResult GetsharedFlowList(DataTableParams dataTableParams)
        {
            List<categorymodel> lstmailLog = new List<categorymodel>();

            string searchText = dataTableParams.searchText;
            string sortColumn = dataTableParams.sortColumn;
            string sortDirection = dataTableParams.sortDirection;
            int start = dataTableParams.start;
            int length = dataTableParams.length;

            lstmailLog = category.GetsharedFlowList(start, length, searchText, sortColumn, sortDirection);

            return Json(new
            {
                iTotalRecords = lstmailLog.Count > 0 ? lstmailLog[0].total_records : 0,
                iTotalDisplayRecords = lstmailLog.Count > 0 ? lstmailLog[0].total_records : 0,
                aaData = lstmailLog
            }, JsonRequestBehavior.AllowGet);
        }
    }
}