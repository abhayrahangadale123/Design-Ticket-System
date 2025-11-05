using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DesignTicketing_system.Models.Meeting
{
    public class MeetingModel
    {


        public int MeetingId { get; set; }



        public int RequesterID { get; set; }
        public string RequesterName { get; set; }
        public string MeetingTitle { get; set; }

        public string MeetingPurpose { get; set; }
        public string ClientName { get; set; }
        public DateTime MeetingDateTime { get; set; }
        public int? Duration { get; set; }
       
        public int projectid { get; set; }
        public string MeetingMode { get; set; }
        public string MeetingUrl { get; set; }
        public string MeetingPlatform { get; set; }
        public string MeetingLocation { get; set; }
        public Participants Participants { get; set; }
        public string Agenda { get; set; }
        public string AgendaContent { get; set; }

       

        public int? TicketId { get; set; } // RequesterId 
    }

    public class Participants
    {
        public List<string> Names { get; set; }
        public List<string> Emails { get; set; }
        public List<string> PhoneNumbers { get; set; }

        public int MeetingId { get; set; }
    }
}