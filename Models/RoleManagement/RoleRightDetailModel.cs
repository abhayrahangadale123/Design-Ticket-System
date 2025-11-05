using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DesignTicketing_system.Models.RoleManagement
{
    public class  RoleRightDetailModel

    {

        public int PageID { get; set; }
        public bool FullAccess { get; set; }
        public bool AssignedRecords { get; set; }
        public string project_name { get; set; }
    }
}