using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace DesignTicketing_system.CustomHelper
{
    public class CommonHelper
    {
        public static DateTime GetDate
        {
            get
            {
                return DateTime.UtcNow;
               
            }
        }
        public static string GetConnectionString
        {
            get
            {
                return ConfigurationManager.ConnectionStrings["mycon"].ToString();
            }
        }
        public static string GetConnectionStringticket
        {
            get
            {
                return ConfigurationManager.ConnectionStrings["ITcon"].ToString();
            }
        }
        public static string GetEmailConnectionString
        {
            get
            {
                return ConfigurationManager.ConnectionStrings["myemailcon"].ToString();
            }
        }

        public static string GetProjectID
        {
            get
            {
                return ConfigurationManager.AppSettings["ProjectID"].ToString();
            }
        }
        public static string GetGDServiceUploadURL
        {
            get
            {
                return ConfigurationManager.AppSettings["GDServiceUploadURL"].ToString();
            }
        }
        public static string GetGDServiceDownloadURL
        {
            get
            {
                return ConfigurationManager.AppSettings["GDServiceDownloadURL"].ToString();
            }
        }
        public static string GetGDServiceBaseURL
        {
            get
            {
                return ConfigurationManager.AppSettings["GDServiceBaseURL"].ToString();
            }
        }
        public static string GetGDServiceAbsolutePath
        {
            get
            {
                return ConfigurationManager.AppSettings["GDServiceAbsolutePath"].ToString();
            }
        }

        public static string GetResumeParsingAPI
        {
            get
            {
                return ConfigurationManager.AppSettings["ResumeParsingAPI"].ToString();
            }
        }
        public static string GetEmailServiceSendURL
        {
            get
            {
                return ConfigurationManager.AppSettings["EmailServiceSendURL"].ToString();
            }
        }

        public static string GetSendMeetingRequestURL
        {
            get
            {
                return ConfigurationManager.AppSettings["EmailServiceSendMeetingRequest"].ToString();
            }
        }
        public static string GetEmailServiceUser
        {
            get
            {
                return ConfigurationManager.AppSettings["EmailServiceUser"].ToString();
            }
        }
        public static string GetEmailServicePassword
        {
            get
            {
                return ConfigurationManager.AppSettings["EmailServicePassword"].ToString();
            }
        }
        public static string GetAppBaseUrl
        {
            get
            {
                return ConfigurationManager.AppSettings["AppBaseUrl"].ToString();
            }
        }

        public static List<string> GetEmailToID
        {
            get
            {
                var emailIDs = ConfigurationManager.AppSettings["EmailToID"].ToString();
                return emailIDs.Split(',').ToList();
            }
        }
        public static List<string> GetEmailCcID
        {
            get
            {
                var emailIDs = ConfigurationManager.AppSettings["EmailCcID"].ToString();
                return emailIDs.Split(',').ToList();
            }
        }
    }
}
