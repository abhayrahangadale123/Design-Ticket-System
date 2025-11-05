using DesignTicketing_system.CustomHelper;
using DesignTicketing_system.DataAccessLayer.DAL.ticket;
using DesignTicketing_system.DataAccessLayer.IDAL.ticket;
using DesignTicketing_system.Models.ticket;
using DesignTicketing_system.DataAccessLayer.IDAL.CommonSettings;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DesignTicketing_system.Models.commonsetting;
using System.Data.SqlClient;
using System.Web.Configuration;
using DesignTicketing_system.Models.categorymodel;
using System.Web.Http.Results;
using DesignTicketing_system.DataAccessLayer.IDAL.Meeting;
using DesignTicketing_system.DataAccessLayer.DAL.Meeting;

namespace DesignTicketing_system.Controllers
{
    public class TicketController : Controller
    {
        Idalticket objDALDeals = new DAlticket();
        
       
        #region deal list page
        // [CustomAuthorize]
        public ActionResult Index()
        {
            var DealForm = "[{\"label\":\"RequesterName\"}, {\"label\":\"Division\"}, {\"label\":\"Project\"}, {\"label\":\"JobCategory\"}, {\"label\":\"Quantity\"}]"; // Example JSON

            ViewBag.DealColumnView = JsonConvert.DeserializeObject<List<ColumnView>>(DealForm);

            //ViewBag.selectedColumns = objDALCommonSetting.getColumns("Deal");

            TicketlDataModel objModel = new TicketlDataModel();
           // ViewBag.disablehyper = objDALDeals.checkstatus().Status;
            var result = objDALDeals.GetDealList(objModel);

            return View(result);
        }

        public ActionResult _SearchDeals(TicketlDataModel objModel)
        {
            //ViewBag.selectedColumns = objDALCommonSetting.getColumns("Deal");

            var result = objDALDeals.GetDealList(objModel);

            return PartialView("_SearchDeals", result);
        }

       /* public JsonResult SaveColumns(List<string> selectedColumns)
        {
            var result = objDALCommonSetting.UpdateColumns(selectedColumns, "Deal");
            return Json(result);
        }*/
        #endregion

        #region deal detail page

        //[CustomAuthorize]
        [Route("Ticket/detail")]
        //[Route("Ticket/detail/deal_id")]
        [Route("Ticket/{deal_id}/detail")]
        public ActionResult Detail(Int32 deal_id = 0)
        {
            ViewBag.userRole = UserManager.User.RoleID;
      

            ViewBag.Requestid = deal_id;
 
            return View();
        }

       #region deal detail sidebar information
        public ActionResult _SearchSideBarInfo(TicketlDataModel objModel)
        {
           // DropDownMasterModel objDropModel = new DropDownMasterModel();
            //objDropModel.CategoryID = 5;
            //ViewBag.DealAction = objDALDropDownMaster.GetDropDownList(objDropModel).Where(x => x.IsActive == true).ToList();

            TicketlDataModel Result = new TicketlDataModel();
            if (objModel.Requestid > 0)
            {
                Result = objDALDeals.GetSingleDealData(objModel.Requestid);
            }
            return PartialView("_SearchSideBarInfo", Result);
        }
        #endregion

        #region deal activity tab

        public ActionResult _SearchActivities(TicketlDataModel objModel)
        {
            if (objModel.Requestid > 0)
            {
                objModel = objDALDeals.GetSingleDealDataRating(objModel.Requestid);
            }

            return View(objModel);
        }
        #endregion

        #region deal info tab
        public ActionResult _SearchInfo(TicketlDataModel objModel)
        {
           
            RequestModel objClientModel = new RequestModel();
            ViewBag.status = objDALDeals.GetStstus(objClientModel); 
            ViewBag.designer = objDALDeals.Getdesigner(objClientModel);
            ViewBag.project = objDALDeals.Getproject();

            if (objModel.Requestid > 0)
            {
                objModel = objDALDeals.GetSingleDealData(objModel.Requestid);
            }
            return PartialView("_SearchInfo", objModel);
        }
        [Route("Ticket/GetSubCategories")]
        public JsonResult GetSubCategories(int categoryID)
        {
            if (categoryID <= 0)
            {
                // Returning JSON response for error
                return Json(new { success = false, message = "Invalid category ID." }, JsonRequestBehavior.AllowGet);
            }

            try
            {
                var subCategories = objDALDeals.getCategory(categoryID);

                // Return the subcategories as a JSON response
                return Json(new { success = true, data = subCategories }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                // Return error if something goes wrong
                return Json(new { success = false, message = "Error occurred: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetSingleDealData(TicketlDataModel objModel)
        {
            var Result = objDALDeals.GetSingleDealData(objModel.Requestid);
            return Json(Result);
        }

        public JsonResult AddDealData(TicketlDataModel objModel)
                {
            var result = objDALDeals.AddDealData(objModel);
            return Json(result);
        }
         public JsonResult UpdateDealData(TicketlDataModel objModel)
         {
             var result = objDALDeals.UpdateDealData(objModel);
             return Json(result);
         }

        public JsonResult UpdateApproval(TicketlDataModel objModel)
        {

            var result = objDALDeals.UpdateApproval(objModel);
            return Json(result);
        }

        #endregion

        public JsonResult closeticket(TicketlDataModel objModel)
        {

            var result = objDALDeals.Ticketcloseing(objModel);
            return Json(result);
        }
        /*public JsonResult specialrequest(DealDataModel objModel)
       {

           var result = objDALDeals.specialrequest(objModel);
           return Json(result);
       }*/

        
        #endregion
    }
}