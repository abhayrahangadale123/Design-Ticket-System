using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace DesignTicketing_system.Models.ReportModel
{
    public class TicketReportModel
    {
        public int Requestid { get; set; }
        public string RequesterName { get; set; }
        public string ticketstatus { get; set; }


        public string Division { get; set; }
        public int projectid { get; set; }
        public string project_name { get; set; }
        public string JobCategory { get; set; }
        public int Quantity { get; set; }

        public string NoOfCorrection { get; set; }
        [AllowHtml]
        public string Description { get; set; }
        public string Designer_name { get; set; }
        public string SubCategoryName { get; set; }

        [DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? requestdate { get; set; }
        public string requestdate2 { get; set; }
       
        public string job_start_date { get; set; }
        
        public string job_end_date { get; set; }
        
        public DateTime? deadline_date { get; set; }

        [DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? correctiondate { get; set; }

       // public string RequestTime { get; set; }
        public int subcategory { get; set; }
        public string createdby { get; set; }
        public int status { get; set; }
        public string level1 { get; set; }
        public string level2 { get; set; }
        public string level3 { get; set; }
        public int isclose_design { get; set; }
        public int isclose_markeing { get; set; }
        public string remark { get; set; }
        public string TicketStatus { get; set; }
        public string CategoryName { get; set; }
        public Boolean isApproved { get; set; }
        public int? total_records { get; set; }
    }
}