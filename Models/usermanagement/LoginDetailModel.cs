using DesignTicketing_system.Models.RoleManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DesignTicketing_system.Models.usermanagement
{
    public class LoginDetailModel
    {
        public int UserID { get; set; }
        public string UserName { get; set; }
        public string RoleName { get; set; }
        public string EmailID { get; set; }
        public string PhotoURL { get; set; }
        public int CompanyID { get; set; }
        public string CompanyName { get; set; }
        public int RoleID { get; set; }
        public string RoleRights { get; set; }
        public DateTime LoginTime { get; set; }
        public string companyurl { get; set; }
        public List<RoleRightDetailModel> RoleRightDetails { get; set; }
    }

}