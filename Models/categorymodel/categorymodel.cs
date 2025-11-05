using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace DesignTicketing_system.Models.categorymodel
{
    public class categorymodel
    {
        public int SubCategoryID { get; set; }
        public int id { get; set; }
        public string Categoryname { get; set; }
        public int CategoryID { get; set; }
        public string SubCategoryName { get; set; } 
        public string decription { get; set; } 
        public int ? total_records { get; set; }
    }
    public class TicketstatusModel
    {
        public int Id { get; set; }

        public string TicketStatus { get; set; }
    }
    public class designermodel
    {
        public int role { get; set; }

        public string Designer_name { get; set; }

        public string Designer_email { get; set; }
    }
    public class RequestModel
    {
        [Required]
        public int CompanyID { get; set; }
        [Required]
        public int CompanyUserID { get; set; }
    }
}