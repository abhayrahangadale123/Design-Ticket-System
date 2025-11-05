using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DesignTicketing_system.Models
{
    public class emailmodel
    {
        public string tomail {  get; set; }
        public string CCmail {  get; set; }
        public string Bccmail {  get; set; }
        public string body {  get; set; }
        public string subject {  get; set; }
    }
}