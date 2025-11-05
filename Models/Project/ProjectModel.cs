using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DesignTicketing_system.Models.Project
{
    public class ProjectModel
    {
        public int id { get; set; }
        public string project_name { get; set; }
        public string description { get; set; }
        public int? total_records { get; set; }
    }
}