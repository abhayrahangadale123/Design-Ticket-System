using DesignTicketing_system.Models;
using DesignTicketing_system.Models.ticket;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DesignTicketing_system.CustomHelper;
using DesignTicketing_system.Models.categorymodel;
using DesignTicketing_system.Models.Project;

namespace DesignTicketing_system.DataAccessLayer.IDAL.ticket
{
    public interface Idalticket
    {
        List<TicketstatusModel> GetStstus(RequestModel objModel);
        List<designermodel> Getdesigner(RequestModel objModel);
        List<ProjectModel> Getproject();
        List<categorymodel> getCategory(int categoryID);
        List<TicketlDataModel> GetDealList(TicketlDataModel objModel);
        ResponseModel AddDealData(TicketlDataModel objModel);
        TicketlDataModel GetSingleDealData(int requestid);
        ResponseModel UpdateDealData(TicketlDataModel objModel);
        ResponseModel Ticketcloseing(TicketlDataModel objModel);
         ResponseModel UpdateApproval(TicketlDataModel objModel);
        /*List<TicketlDataModel> GetDealListforapproval(TicketlDataModel objModel);
        
        */



        // ResponseModel Ticketcloseing(TicketlDataModel objModel);
        //ResponseModel specialrequest(TicketlDataModel objModel);
        //ResponseModel Moreinformation(TicketlDataModel objModel);
        ResponseModel checkstatus();
        ResponseModel checksdatateamtatus();
        ResponseModel checkformddisplay();


        TicketlDataModel GetSingleDealDataRating(int requestid);



    }
}
