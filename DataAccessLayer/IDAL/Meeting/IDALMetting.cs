using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DesignTicketing_system.Models.Meeting;
using DesignTicketing_system.Models;

namespace DesignTicketing_system.DataAccessLayer.IDAL.Meeting
{
    public interface IDALMetting
    {
         //MeetingModel GetMeetingById (int RequesterId);

        List<MeetingModel> GetMeetingById(int RequesterId);
        ResponseModel AddMeeting(MeetingModel objModel);

       //ResponseModel UpdateMeeting (MeetingModel model);

        ResponseModel DeleteMeeting(int MeetingId);
    }
}
