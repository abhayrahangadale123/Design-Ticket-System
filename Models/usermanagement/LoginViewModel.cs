using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DesignTicketing_system.Models.usermanagement
{
    public class LoginViewModel
    {
        public string EmailID { get; set; }
        public string Password { get; set; }
        public string ReturnUrl { get; set; }
        public string otp { get; set; }
    }

    public class RequestForDemoModel
    {
        public string application_id { get; set; }
        public string user_name { get; set; }
        public string email_id { get; set; }
        public string mobile_no { get; set; }
        public string country_id { get; set; }
        public string details { get; set; }
        public string created_by { get; set; }
    }
}