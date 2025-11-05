using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace DesignTicketing_system.CustomHelper
{
    public class CustomAuthorizeAttribute : FilterAttribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationContext filterContext)
        {
            string returnURL = filterContext.HttpContext.Request.RawUrl;
            var user = UserManager.User;
            if (user == null)
            {
                filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary
                {
                    { "action", "Index" },
                    { "controller", "Home" },
                    { "returnUrl", returnURL}
                });
            }
            else
            {
                //if (UserManager.User.RoleID > 0 && ((returnURL.ToLower().Contains("/settings/company-information") && UserManager.User.RoleRightDetails.FirstOrDefault(x=>x.PageID == 14).FullAccess == false) || (returnURL.ToLower().Contains("/settings/drop-down-master") && UserManager.User.RoleRightDetails.FirstOrDefault(x => x.PageID == 13).FullAccess == false)))
                //{
                //    filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary
                //        {
                //            { "action", "Index" },
                //            { "controller", "Access-Denied" }
                //        });
                //}
                var page_url = returnURL;
                var SessionId = filterContext.HttpContext.Session.SessionID;

                String ip = HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
                if (string.IsNullOrEmpty(ip))
                {
                    ip = HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];
                }

                LogHelper.InsertInUserPageAccessLog(page_url, SessionId, ip);


            }
        }
    }
}