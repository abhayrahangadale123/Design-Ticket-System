using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DesignTicketing_system.Models.commonsetting
{
    public class DataTableParams
    {
        public string searchText { get; set; }
        public int? filterStatus { get; set; }
        public string sortColumn { get; set; }
        public string sortDirection { get; set; }
        public int start { get; set; }
        public int length { get; set; }
        public int companyId { get; set; }
        public string userName { get; set; }
        public int CompanyUserID { get; set; }
        public string CompanyUsername { get; set; }
    }
}