using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DesignTicketing_system.Models.Deshbord
{
    public class DeshbordModel
    {

        public int TotalTickets { get; set; }

        //public int Unresolved { get; set; }
        public int Overdue { get; set; } // tickets jinki deadline already ho gi hai but ticket  complete nhi 
       
        //public int DueToday { get; set; } // jinki aaj ki deadline  date hai 
        //public int WorkingProcesse { get; set; }
        //public int Hold { get; set; }
        public int Unassigned { get; set; }
        public int Rejected { get; set; }
        public int Approved { get; set; }

        public int Closed { get; set; }

        public int Open_Ticket { get; set; }
    }


    public class MonthlyTicketSummaryModel
    {
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }
        public int TotalTickets { get; set; }
    }

    public class YearlyTicketSummaryModel
    {
        public int YearNum { get; set; }
        public int TotalTickets { get; set; }
    }

}