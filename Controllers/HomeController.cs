using DesignTicketing_system.CustomHelper;
using DesignTicketing_system.DataAccessLayer.DAL.user;
using DesignTicketing_system.DataAccessLayer.IDAL.user;
using DesignTicketing_system.Models.usermanagement;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http.Results;
using System.Web.Mvc;
using System.Web.Optimization;

namespace DesignTicketing_system.Controllers
{
    public class HomeController : Controller
    {
        IDALUserManagement objDALUserManagement = new DALUserManagement();
        public ActionResult Index(string emailid)
        {
           // HttpCookie userCookie = Request.Cookies["UserDetails"];
            
            if (emailid != null)
            {
                //string userDetailJson = userCookie.Value;
                //var userDetail = JsonConvert.DeserializeObject<LoginViewModel>(userDetailJson);
                var result = objDALUserManagement.ValidateUser(emailid);
                if (result != null)
                {
                    Session["UserInfo"] = result;

                    //var decodedUserDetailJson = HttpUtility.UrlDecode(userDetailJson); // Decode the JSON
                    string UserDetails = JsonConvert.SerializeObject(result);
                    Session["UserDetails"] = UserDetails;
                    var projectNames = UserManager.User.RoleRightDetails
                    .Where(x => x.project_name == "Design Ticketing" && x.FullAccess == true)
                    .Select(x => x.project_name)
                    .Distinct()
                    .ToList();

                    if ((projectNames == null || projectNames.Count == 0)&& UserManager.User.RoleID!=0)
                    {
                        string script = "<script>alert('You don’t have access to Design Ticketing Application');" +
                                       "window.location.href='https://informa-uat.cylsys.com/Home/Logout';</script>";
                        return Content(script, "text/html");


                    }
                    else
                    {
                        return RedirectToAction("Index", "Ticket");
                    }
                }
             else {
                    TempData["AlertMessage"] = "dont access to design ticketing application";
                    return View();
                  }
            }
           // userCookie.Expires = DateTime.Now;
            TempData["AlertMessage"] = "dont access to informa";
             return View();
          


        }
        public ActionResult Logout()
        {
            //LogHelper.UpdateUserLoginLogs();
            Session["UserDetails"] = null;
            //return RedirectToAction("Index");
            
            Session.Clear();
            Session.Abandon();
            Response.Cache.SetNoStore();
 

           // return Redirect("http://localhost:56654/Home/Logout");
            return Redirect("https://informa-uat.cylsysuat.com/Home/Logout");
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
        public ActionResult designIndexPage(string emailid)
        {
            // Use the email parameter as needed
            ViewBag.Email = emailid; // Pass it to the view if required

            // Example: Logging or further processing
            // System.Diagnostics.Debug.WriteLine($"Email from URL: {email}");

            return View();
        }
    }
}