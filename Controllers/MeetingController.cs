using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DesignTicketing_system.DataAccessLayer.DAL.ticket;
using DesignTicketing_system.DataAccessLayer.IDAL.ticket;
using DesignTicketing_system.Models.categorymodel;
using DesignTicketing_system.Models.Meeting;
using DesignTicketing_system.Models.ticket;
using DesignTicketing_system.DataAccessLayer.DAL.Meeting;
using DesignTicketing_system.DataAccessLayer.IDAL.Meeting;


namespace DesignTicketing_system.Controllers
{
    public class MeetingController : Controller
    {
        IDALMetting objDALMeeting = new DALMeeting();

        Idalticket objDALDeals = new DAlticket();

        public ActionResult Index()
        {
            return View();
        }




        //[HttpGet]
        //public JsonResult GetMeeting(int meetingId)
        //{
        //    try
        //    {
        //        if (meetingId <= 0)
        //        {
        //            return Json(new { Status = false, Message = "Invalid meeting ID provided." });
        //        }

        //        var result = objDALMeeting.GetMeetingById(meetingId);
        //        if (result.Status)
        //        {
        //            return Json(new { Status = true, Message = "Meeting retrieved successfully.", Data = result.Status });
        //        }
        //        else
        //        {
        //            return Json(new { Status = false, Message = result.Message });
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { Status = false, Message = "An error occurred: " + ex.Message });
        //    }
        //}

        //public JsonResult GetMeeting(TicketlDataModel objModel)
        //{
        //    var Result = objDALMeeting.GetMeetingById(objModel.Requestid);
        //    return Json(Result);
        //}
        public ActionResult GetMeeting(TicketlDataModel objModel)
        {
            //var result = objDALMeeting.GetMeetingById(objModel.Requestid);
            //return View(result);  

            // Step 1: Sabhi meetings lao is user ke liye (Requestid)
            var allMeetings = objDALMeeting.GetMeetingById(objModel.Requestid);

            // Step 2: Har unique MeetingId ka pehla record select karo
            var uniqueMeetings = allMeetings
                .GroupBy(m => m.MeetingId)
                .Select(g => g.First())
                .ToList();

            return View(uniqueMeetings);
        }




        public ActionResult AddMeeting(TicketlDataModel objModel)
        {
            RequestModel objClientModel = new RequestModel();
            ViewBag.status = objDALDeals.GetStstus(objClientModel);
            ViewBag.designer = objDALDeals.Getdesigner(objClientModel);
            ViewBag.projectList = objDALDeals.Getproject();

            if (objModel.Requestid > 0)
            {
                objModel = objDALDeals.GetSingleDealData(objModel.Requestid);
            }

            return View(objModel);
        }




        [HttpPost]
        public JsonResult AddMeeting_succ(MeetingModel objModel)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return Json(new { Status = false, Message = "Invalid data provided." });
                }

                // Ensure Participants is initialized
                objModel.Participants = objModel.Participants ?? new Participants
                {
                    Names = new List<string>(),
                    Emails = new List<string>(),
                    PhoneNumbers = new List<string>()
                };

                var result = objDALMeeting.AddMeeting(objModel);
                if (result.Status)
                {
                    return Json(new { Status = true, Message = "Meeting added successfully." });
                }
                else
                {
                    return Json(new { Status = false, Message = "Failed to add meeting. Please try again." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { Status = false, Message = "An error occurred: " + ex.Message });
            }
        }







        [HttpPost]
        public ActionResult DeleteMeeting(int MeetingId, int requesterId)
        {
            var result = objDALMeeting.DeleteMeeting(MeetingId);
            //return RedirectToAction("getmeeting", new { Requestid = requesterId });
            return RedirectToAction("Detail", "Ticket", new { deal_id = requesterId });

            //return RedirectToAction("getmeeting", new { Requestid = requesterId });

            //return RedirectToAction("_SearchInfo", new { Requestid = 0 }); // Adjust Requestid as needed
        }




        //[HttpPost]
        //public JsonResult UpdateMeeting(MeetingModel objModel)
        //{
        //    try
        //    {
        //        if (!ModelState.IsValid || objModel.MeetingId <= 0)
        //        {
        //            return Json(new { Status = false, Message = "Invalid meeting ID or data provided." });
        //        }

        //        // Ensure Participants is initialized
        //        objModel.Participants = objModel.Participants ?? new Participants
        //        {
        //            Names = new List<string>(),
        //            Emails = new List<string>(),
        //            PhoneNumbers = new List<string>()
        //        };

        //        var result = objDALMeeting.UpdateMeeting(objModel);
        //        if (result.Status)
        //        {
        //            return Json(new { Status = true, Message = "Meeting updated successfully." });
        //        }
        //        else
        //        {
        //            return Json(new { Status = false, Message = "Failed to update meeting. Please try again." });
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { Status = false, Message = "An error occurred: " + ex.Message });
        //    }
        //}

    }
}
