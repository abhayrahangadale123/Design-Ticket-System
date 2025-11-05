using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Web;
using DesignTicketing_system.Models;
using DesignTicketing_system.CustomHelper;
using DesignTicketing_system.Models.ticket;
using DesignTicketing_system.DataAccessLayer.IDAL.ticket;
using DesignTicketing_system.Models.TemplateModel;
using DesignTicketing_system.Models.categorymodel;
using DesignTicketing_system.Models.Project;
using DesignTicketing_system.DataAccessLayer.DAL.Sendemail;
using DesignTicketing_system.DataAccessLayer.IDAL.user;
using DesignTicketing_system.DataAccessLayer.DAL.user;
using System.Drawing;
using System.ComponentModel.Design;

namespace DesignTicketing_system.DataAccessLayer.DAL.ticket
{
    public class DAlticket : Idalticket
    {
        Commonemail em=new Commonemail();
        IDALUserManagement objDALUserManagement = new DALUserManagement();
        #region get deal data list

        public List<TicketlDataModel> GetDealList(TicketlDataModel objModel)
        {
            List<TicketlDataModel> DealData = new List<TicketlDataModel>();
            SqlConnection con = new SqlConnection(CommonHelper.GetConnectionString);
            try
            {
                    int role = UserManager.User.RoleID;

                /*var fullAccess = UserManager.User.RoleID > 0 ? UserManager.User.RoleRightDetails.Where(x => x.PageID == 4).FirstOrDefault().FullAccess : true;
               */
                var CompanyUserID = UserManager.User.UserName;
                SqlCommand cmd = new SqlCommand("get_ticket_details", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Requestid", objModel.Requestid);
                cmd.Parameters.AddWithValue("@CompanyUserID", CompanyUserID);
                /*cmd.Parameters.AddWithValue("@CompanyID", CompanyID);
                cmd.Parameters.AddWithValue("@FullAccess", fullAccess);
                cmd.Parameters.AddWithValue("@DealActionID", objModel.DealActionID);*/
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                DataSet ds = new DataSet();
                da.Fill(ds);

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                { 
                    
                    TicketlDataModel deal = new TicketlDataModel();
                    deal.Requestid = Convert.ToInt32(ds.Tables[0].Rows[i]["Requestid"].ToString());
                    deal.RequesterName = ds.Tables[0].Rows[i]["RequesterName"].ToString();

                    deal.requestdate = ds.Tables[0].Rows[i]["requestdate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(ds.Tables[0].Rows[i]["requestdate"]);
                    deal.job_end_date = ds.Tables[0].Rows[i]["job_end_date"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(ds.Tables[0].Rows[i]["job_end_date"]);
                    deal.correctiondate = ds.Tables[0].Rows[i]["correctiondate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(ds.Tables[0].Rows[i]["correctiondate"]);
                    /* deal.ClientID = ds.Tables[0].Rows[i]["ClientID"] != DBNull.Value ? Convert.ToInt32(ds.Tables[0].Rows[i]["ClientID"].ToString()) : 0;
                     deal.ClientPOCID = ds.Tables[0].Rows[i]["ClientPOCID"] != DBNull.Value ? Convert.ToInt32(ds.Tables[0].Rows[i]["ClientPOCID"].ToString()) : 0;*/
                    deal.RequestTime = ds.Tables[0].Rows[i]["RequestTime"] != DBNull.Value ? ds.Tables[0].Rows[i]["RequestTime"].ToString() : "";
                    deal.Division = ds.Tables[0].Rows[i]["Division"] != DBNull.Value ? ds.Tables[0].Rows[i]["Division"].ToString() : "";
                    deal.project_name = ds.Tables[0].Rows[i]["project_name"] != DBNull.Value ? ds.Tables[0].Rows[i]["project_name"].ToString() : "";
                    deal.Quantity = ds.Tables[0].Rows[i]["Quantity"] != DBNull.Value ? Convert.ToInt32(ds.Tables[0].Rows[i]["Quantity"].ToString()) : 0;
                    deal.JobCategory = ds.Tables[0].Rows[i]["JobCategory"] != DBNull.Value ? ds.Tables[0].Rows[i]["JobCategory"].ToString() : "";
                    deal.NoOfCorrection = ds.Tables[0].Rows[i]["NoOfCorrection"] != DBNull.Value ? ds.Tables[0].Rows[i]["NoOfCorrection"].ToString() : "";
                    deal.Description = ds.Tables[0].Rows[i]["Description"] != DBNull.Value ? ds.Tables[0].Rows[i]["Description"].ToString() : "";
                    deal.SubCategoryName = ds.Tables[0].Rows[i]["SubCategoryName"] != DBNull.Value ? ds.Tables[0].Rows[i]["SubCategoryName"].ToString() : "";
                    deal.ticketstatus = ds.Tables[0].Rows[i]["ticketstatus"] != DBNull.Value ? ds.Tables[0].Rows[i]["ticketstatus"].ToString() : "";
                    deal.Designer_name = ds.Tables[0].Rows[i]["Designer_name"] != DBNull.Value ? ds.Tables[0].Rows[i]["Designer_name"].ToString() : "";
                    deal.level1 = ds.Tables[0].Rows[i]["level1"] != DBNull.Value ? ds.Tables[0].Rows[i]["level1"].ToString() : "";
                    deal.level2 = ds.Tables[0].Rows[i]["level2"] != DBNull.Value ? ds.Tables[0].Rows[i]["level2"].ToString() : "";
                    deal.level3 = ds.Tables[0].Rows[i]["level3"] != DBNull.Value ? ds.Tables[0].Rows[i]["level3"].ToString() : "";
                    deal.createdby = ds.Tables[0].Rows[i]["createdby"] != DBNull.Value ? ds.Tables[0].Rows[i]["createdby"].ToString() : "";
                    deal.isclose_design = ds.Tables[0].Rows[i]["isclose_design"] != DBNull.Value ? Convert.ToInt32(ds.Tables[0].Rows[i]["isclose_design"].ToString()) : 0;
                    /*if (!(role==1027 && deal.isclose_design > 3))
                    {*/
                         DealData.Add(deal);

                    /*}*/
                }

            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                DealData = new List<TicketlDataModel>();
            }
            finally
            {
                con.Close();
                con.Dispose();
            }
            return DealData.OrderByDescending(x => x.Requestid).ToList();
        }
        #endregion

        #region add deal data
        public ResponseModel AddDealData(TicketlDataModel objModel)
        {
            Idalticket objDAlticket = new DAlticket();
            bool projectexist = false;
                TemplateModel emailModel = new TemplateModel();
            bool emailExists;
            var datteammail = "";
            var CurrentUtcDate = CommonHelper.GetDate;
            //var CompanyUserID = UserManager.User.UserID;
            var CompanyID = UserManager.User.CompanyID;

            //var username = UserManager.User.UserName;
            var Requester_Name = "";

            var CCmail = "";
                    ResponseModel Response = new ResponseModel();


            SqlConnection con = new SqlConnection(CommonHelper.GetConnectionString);

            con.Open();

            

            /* if (!projectexist)
             {*/

            try
            {

                SqlCommand cmd = new SqlCommand("sp_insert_ticket_data", con);
                cmd.CommandType = CommandType.StoredProcedure;
                //cmd.Parameters.AddWithValue("userrole",UserManager.User.RoleID);
                cmd.Parameters.AddWithValue("@RequesterName", objModel.RequesterName);
                cmd.Parameters.AddWithValue("@requestid", objModel.Requestid);
                //cmd.Parameters.AddWithValue("@RequestDate", objModel.Requestid);
                cmd.Parameters.AddWithValue("@CreatedDate", CurrentUtcDate);
                cmd.Parameters.AddWithValue("@RequestTime", objModel.RequestTime);
                cmd.Parameters.AddWithValue("@Project", objModel.projectid);
                cmd.Parameters.AddWithValue("@Division", objModel.Division);
                cmd.Parameters.AddWithValue("@Designer_name", objModel.Designer_name);
                cmd.Parameters.AddWithValue("@Designer_Email", objModel.Designer_Email);
                cmd.Parameters.AddWithValue("@status", objModel.status);
                cmd.Parameters.AddWithValue("@JobCategory", objModel.JobCategory);
                cmd.Parameters.AddWithValue("@subcategory", objModel.subcategory);
                cmd.Parameters.AddWithValue("@Quantity", objModel.Quantity);
                cmd.Parameters.AddWithValue("@NoOfCorrection", objModel.NoOfCorrection);
                cmd.Parameters.AddWithValue("@Description", objModel.Description);
                cmd.Parameters.AddWithValue("@RequestDate", objModel.requestdate);
                cmd.Parameters.AddWithValue("@job_start_date", objModel.job_start_date);
                cmd.Parameters.AddWithValue("@job_end_date", objModel.job_end_date);
                cmd.Parameters.AddWithValue("@deadline_date", objModel.deadline_date);
                cmd.Parameters.AddWithValue("@created_by", UserManager.User.UserName);
                cmd.Parameters.AddWithValue("@level1", objModel.level1);
                cmd.Parameters.AddWithValue("@correctiondate", objModel.correctiondate);
               
                cmd.ExecuteNonQuery();
                //var DealID = Convert.ToInt32(cmd.Parameters["@DealID"].Value.ToString());
                Response.Status = true;
                //if(Response.Status == true)
                //{
                //    var res = GetSingleTemplateDetails(emailModel);
                //   em.SendEmail("poonam.singh@cylsys.com", UserManager.User.EmailID, "Anshu.khare@cylsys.com,rajesh.chandran@cylsys.com", objModel.Description, "Ticket Confirmation: Designing Request Ticket Id :"+objModel.Requestid);

                //}
                if (Response.Status == true)
                {
                    var templateTitle = "TicketConfirmation" ;
                    var template = GetSingleTemplateDetail(templateTitle);

                    if (template != null)
                    {
                        string emailBody = template.templateDescription;


                        emailBody = emailBody.Replace("{Requester_Name}", objModel.RequesterName);
                                             //.Replace("{RequestID}", objModel.Requestid.ToString());
 
                        em.SendEmail(
                            "poonam.singh@cylsys.com",                           // To
                            //UserManager.User.EmailID,                            // From
                             "",
                            "Abhay.Rahangadale@cylsys.com", // BCC
                            emailBody,                                           // Email Body from template
                            template.templateTitle                               // Subject from template
                        );
                    }
                }


                //Response.ID = DealID;
                Response.Message = MessageHelper.DealDataAdded;
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                Response.Status = false;
                Response.Message = MessageHelper.ExceptionMessage;

            }
            finally
            {
                con.Close();
                con.Dispose();
            } 


            return Response;
        }
        #endregion


        #region get get single deal data
        public TicketlDataModel GetSingleDealData(int requestid)
        {
            TicketlDataModel deal = new TicketlDataModel();

            SqlConnection con = new SqlConnection(CommonHelper.GetConnectionString);
            try
            {
                var CompanyID = UserManager.User.CompanyID;
                var CompanyUserID = UserManager.User.UserName;
                var fullAccess = UserManager.User.RoleID > 0 ? UserManager.User.RoleRightDetails.Where(x => x.PageID == 4).FirstOrDefault().FullAccess : true;
                SqlCommand cmd = new SqlCommand("get_ticket_details", con);
                cmd.CommandType = CommandType.StoredProcedure;
                //cmd.Parameters.AddWithValue("@CompanyID", CompanyID);
                cmd.Parameters.AddWithValue("@CompanyUserID", CompanyUserID);
                //cmd.Parameters.AddWithValue("@FullAccess", fullAccess);
                cmd.Parameters.AddWithValue("@Requestid", requestid);
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                DataSet ds = new DataSet();
                da.Fill(ds);

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    deal.correctiondate = ds.Tables[0].Rows[i]["correctiondate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(ds.Tables[0].Rows[i]["correctiondate"]);
                    deal.Requestid = Convert.ToInt32(ds.Tables[0].Rows[i]["Requestid"].ToString());
                    deal.subcategory = Convert.ToInt32(ds.Tables[0].Rows[i]["subcategory"].ToString());
                    deal.status = Convert.ToInt32(ds.Tables[0].Rows[i]["status"].ToString());
                    deal.RequesterName = ds.Tables[0].Rows[i]["RequesterName"].ToString();

                    deal.requestdate = Convert.ToDateTime(ds.Tables[0].Rows[i]["requestdate"]);
                    deal.requestdate2 = Convert.ToDateTime(ds.Tables[0].Rows[i]["requestdate"]).ToString("yyyy-MM-dd");
                    deal.job_end_date = ds.Tables[0].Rows[i]["job_end_date"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(ds.Tables[0].Rows[i]["job_end_date"]);
                    deal.job_start_date = ds.Tables[0].Rows[i]["job_start_date"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(ds.Tables[0].Rows[i]["job_start_date"]);
                    deal.deadline_date = ds.Tables[0].Rows[i]["deadline_date"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(ds.Tables[0].Rows[i]["deadline_date"]);
                    /* deal.ClientID = ds.Tables[0].Rows[i]["ClientID"] != DBNull.Value ? Convert.ToInt32(ds.Tables[0].Rows[i]["ClientID"].ToString()) : 0;
                     deal.ClientPOCID = ds.Tables[0].Rows[i]["ClientPOCID"] != DBNull.Value ? Convert.ToInt32(ds.Tables[0].Rows[i]["ClientPOCID"].ToString()) : 0;*/
                    deal.RequestTime = ds.Tables[0].Rows[i]["RequestTime"] != DBNull.Value ? ds.Tables[0].Rows[i]["RequestTime"].ToString() : "";
                    deal.Division = ds.Tables[0].Rows[i]["Division"] != DBNull.Value ? ds.Tables[0].Rows[i]["Division"].ToString() : "";
                    deal.project_name = ds.Tables[0].Rows[i]["project_name"] != DBNull.Value ? ds.Tables[0].Rows[i]["project_name"].ToString() : "";
                    deal.Quantity = ds.Tables[0].Rows[i]["Quantity"] != DBNull.Value ? Convert.ToInt32(ds.Tables[0].Rows[i]["Quantity"].ToString()) : 0;
                    deal.JobCategory = ds.Tables[0].Rows[i]["JobCategory"] != DBNull.Value ? ds.Tables[0].Rows[i]["JobCategory"].ToString() : "";
                    deal.NoOfCorrection = ds.Tables[0].Rows[i]["NoOfCorrection"] != DBNull.Value ? ds.Tables[0].Rows[i]["NoOfCorrection"].ToString() : "";
                    deal.Description = ds.Tables[0].Rows[i]["Description"] != DBNull.Value ? ds.Tables[0].Rows[i]["Description"].ToString() : "";
                    deal.SubCategoryName = ds.Tables[0].Rows[i]["SubCategoryName"] != DBNull.Value ? ds.Tables[0].Rows[i]["SubCategoryName"].ToString() : "";
                    //deal.subcategory = ds.Tables[0].Rows[i]["subcategory"] != DBNull.Value ? ds.Tables[0].Rows[i]["subcategory"].ToString() : "";
                    deal.ticketstatus = ds.Tables[0].Rows[i]["ticketstatus"] != DBNull.Value ? ds.Tables[0].Rows[i]["ticketstatus"].ToString() : "";
                    deal.Designer_name = ds.Tables[0].Rows[i]["Designer_name"] != DBNull.Value ? ds.Tables[0].Rows[i]["Designer_name"].ToString() : "";
                    deal.Designer_Email = ds.Tables[0].Rows[i]["Designer_Email"] != DBNull.Value ? ds.Tables[0].Rows[i]["Designer_Email"].ToString() : "";
                    deal.createdby = ds.Tables[0].Rows[i]["createdby"] != DBNull.Value ? ds.Tables[0].Rows[i]["createdby"].ToString() : "";
                    deal.isclose_design = ds.Tables[0].Rows[i]["isclose_design"] != DBNull.Value ? Convert.ToInt32(ds.Tables[0].Rows[i]["isclose_design"].ToString()) : 0;
                    deal.isclose_markeing = ds.Tables[0].Rows[i]["isclose_markeing"] != DBNull.Value ? Convert.ToInt32(ds.Tables[0].Rows[i]["isclose_markeing"].ToString()) : 0;
                    deal.projectid = ds.Tables[0].Rows[i]["project"] != DBNull.Value ? Convert.ToInt32(ds.Tables[0].Rows[i]["project"].ToString()) : 0;
                    deal.subcategory = ds.Tables[0].Rows[i]["subcategory"] != DBNull.Value ? Convert.ToInt32(ds.Tables[0].Rows[i]["subcategory"].ToString()) : 0;

                }

            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                deal = new TicketlDataModel();
            }
            finally
            {
                con.Close();
                con.Dispose();
            }
            return deal;
        }
        #endregion



        #region update deal details
        /* 
         public ResponseModel UpdateDealData(TicketlDataModel objModel)
         {
             bool isresponse = false;
             var allstatus = "";
            emailmodel email=new emailmodel();
             // bool emailExists;
             ResponseModel Response = new ResponseModel();
             SqlConnection con = new SqlConnection(CommonHelper.GetConnectionString);

             var CurrentUtcDate = CommonHelper.GetDate;
             var Result = GetSingleDealData(objModel.Requestid);
             var result2 = objDALUserManagement.getemail(Result.Designer_name);
             if (UserManager.User.RoleID == 1026 && Result.isclose_design == 0)
             {
                 Response.Message = "You cannot make corrections as the ticket is currently in progress.";
                 return Response;
             }
                 if (UserManager.User.RoleID == 1026 && Result.isclose_design == 1)
             {
                 if (objModel.status == 14 )
                 {
                     Response.Message = "You cannot make corrections as the ticket is currently in progress.";
                     return Response;
                 }
                 objModel.NoOfCorrection = "Auto Level 1";
                 objModel.status = 14;
                 allstatus = String.Format("Level 1 - Designer Head {0}", DateTime.Now);
                 email.tomail = result2.EmailID;
                 email.CCmail = UserManager.User.EmailID;
                 email.Bccmail = "Anshu.khare@cylsys.com,Abhay.Rahangadale@cylsys.com";
                 email.subject = "correction  Level 1 :Ticket Id :" + objModel.Requestid;
                 email.body = "please done correction of Level-1" +"</br>" + objModel.Description;

             }
            else if (UserManager.User.RoleID == 1026 && Result.isclose_design == 2)
             {
                 if (objModel.status == 15)
                 {
                     Response.Message = "You cannot make corrections as the ticket is currently in progress.";
                     return Response;
                 }
                 objModel.NoOfCorrection = "Auto Level 2";
                 objModel.status = 15;
                 allstatus = String.Format("Level 2 - Designer Head {0}", DateTime.Now);
                 email.tomail = result2.EmailID;
                 email.CCmail = UserManager.User.EmailID;
                 email.Bccmail = "Anshu.khare@cylsys.com,Abhay.Rahangadale@cylsys.com";
                 email.subject = "correction  Level 2 :Ticket Id " + objModel.Requestid;
                 email.body = "please done correction of Level-2";
             }
            else if (UserManager.User.RoleID == 1026 && Result.isclose_design == 3)
             {
                 if (objModel.status == 16)
                 {
                     Response.Message = "You cannot make corrections as the ticket is currently in progress.";
                     return Response;
                 }
                 objModel.NoOfCorrection = "Auto Level 3";
                 objModel.status = 16;
                 allstatus = String.Format("Level 3 - Designer Head {0}", DateTime.Now);
                 email.tomail = result2.EmailID;
                 email.CCmail = UserManager.User.EmailID;
                 email.Bccmail = "Anshu.khare@cylsys.com,Abhay.Rahangadale@cylsys.com";
                 email.subject = "correction for Level 3 :Ticket Id" + objModel.Requestid;
                 email.body = "please done correction of Level-3";
             }
             else if (UserManager.User.RoleID == 1026 && Result.isclose_design >=4)
             {
                 Response.Status = false;
                 objModel.status = 4;
                 Response.Message = "ticket has been locked. Need approval from CMO";
                 isresponse = true;
                 email.tomail = "poonam.singh@cylsys.com";
                 email.CCmail = UserManager.User.EmailID;
                 email.Bccmail = "Anshu.khare@cylsys.com,Abhay.Rahangadale@cylsys.com";
                 email.subject = "ticket has been locked Ticket Id" + objModel.Requestid;
                 email.body = "this ticket has been locked after Level-3 correction please approval from CMO";
                 em.SendEmail2(email);
                 return Response;



             }
             if(UserManager.User.RoleID==1024)

             {
                 email.tomail = result2.EmailID;
                 email.CCmail = UserManager.User.EmailID;
                 email.Bccmail = "Anshu.khare@cylsys.com,Abhay.Rahangadale@cylsys.com";
                 email.subject = "Related to assign a task Ticket Id" + objModel.Requestid;
                 email.body = "please done your task before deadline";
                 objModel.status = 5;


             }
             try
                 {
                 var ass = (objModel.requestdate?.Date ?? (object)DBNull.Value);
                 con.Open();
                 SqlCommand cmd = new SqlCommand("sp_insert_ticket_data", con);
                 cmd.CommandType = CommandType.StoredProcedure;

                 cmd.Parameters.AddWithValue("@RequesterName", objModel.RequesterName);
                 cmd.Parameters.AddWithValue("@requestid", objModel.Requestid);
                 cmd.Parameters.AddWithValue("@RequestDate", objModel.requestdate);
                 //cmd.Parameters.AddWithValue("@RequestDate", objModel.Requestid);
                 cmd.Parameters.AddWithValue("@CreatedDate", CurrentUtcDate);
                 cmd.Parameters.AddWithValue("@RequestTime", objModel.RequestTime);
                 cmd.Parameters.AddWithValue("@Project", objModel.projectid);
                 cmd.Parameters.AddWithValue("@Division", objModel.Division);
                 cmd.Parameters.AddWithValue("@Designer_name", objModel.Designer_name);
                 cmd.Parameters.AddWithValue("@Designer_Email", objModel.Designer_Email);
                 cmd.Parameters.AddWithValue("@status", objModel.status);
                 cmd.Parameters.AddWithValue("@JobCategory", objModel.JobCategory);
                 cmd.Parameters.AddWithValue("@subcategory", objModel.subcategory);
                 cmd.Parameters.AddWithValue("@Quantity", objModel.Quantity);
                 cmd.Parameters.AddWithValue("@NoOfCorrection", objModel.NoOfCorrection);
                 cmd.Parameters.AddWithValue("@Description", objModel.Description);
                 cmd.Parameters.AddWithValue("@job_start_date", objModel.job_start_date);
                 cmd.Parameters.AddWithValue("@job_end_date", objModel.job_end_date);
                 cmd.Parameters.AddWithValue("@deadline_date", objModel.deadline_date);
                 cmd.Parameters.AddWithValue("@created_by", UserManager.User.UserName);
                 cmd.Parameters.AddWithValue("@level1", allstatus);
                 cmd.Parameters.AddWithValue("@correctiondate", objModel.correctiondate);

                 cmd.ExecuteNonQuery();
                 Response.Message = MessageHelper.DealDataUpdated;
                 if (isresponse)
                 {
                     Response.Status = false;
                 }
                 Response.Status = true;
                 if (Response.Status == true)
                 {
                     em.SendEmail2(email);

                 }
             }
             catch (Exception ex)
             {
                 ExceptionLogging.LogException(ex);
                 Response.Status = false;
                 Response.Message = MessageHelper.ExceptionMessage;
             }
             finally
             {
                 con.Close();
                 con.Dispose();
             }
             /*}
             else
             {
                 Response.Message = "This Email not Exist in contact Pleae Contact your Admin";
             }*/
        /* }
         else
           {
               Response.Status = false;
               Response.Message = "No access to updates before rejection or after approval";


           }*/

        /* return Response;
      }*/
        


        public ResponseModel UpdateDealData(TicketlDataModel objModel)
            {
            bool isresponse = false;
            var allstatus = "";
            emailmodel email = new emailmodel();
            ResponseModel Response = new ResponseModel();
            SqlConnection con = new SqlConnection(CommonHelper.GetConnectionString);

            SqlTransaction transaction = null;

            var CurrentUtcDate = CommonHelper.GetDate;
            var Result = GetSingleDealData(objModel.Requestid);
            var result2 = objDALUserManagement.getemail(Result.Designer_name);
            try
            {

                con.Open();
                transaction = con.BeginTransaction();


                // Check designer role and ticket status MBP no change
                if (UserManager.User.RoleID == 1026 && Result.isclose_design == 0)
            {
                Response.Message = "You cannot make corrections as the ticket is currently in progress.";
                return Response;
            }
            else if (UserManager.User.RoleID == 1026 && Result.isclose_design == 1)
            {
                if (objModel.status == 14)
                {
                    Response.Message = "You cannot make corrections as the ticket is currently in progress.";
                    return Response;
                }
                objModel.NoOfCorrection = "Auto Level 1";
                objModel.status = 14;
                allstatus = String.Format("Level 1 - Designer Head {0}", DateTime.Now);

                // Fetch email template for Level 1 correction
                var templateTitle = "Level1DesignTicket";
                var template = GetSingleTemplateDetail(templateTitle);
                if (template != null)
                {
                    string emailBody = template.templateDescription;
                    emailBody = emailBody.Replace("{Requester_Name}", objModel.RequesterName)
                                        .Replace("{Ticket_Number}", objModel.Requestid.ToString())
                                        .Replace("{Designer_Name}", Result.Designer_name);

                    email.tomail = result2.EmailID;
                    //email.CCmail = UserManager.User.EmailID;
                    email.CCmail = "abhayrahangdale100@outlook.com";
                    email.Bccmail = "Abhay.Rahangadale@cylsys.com";
                    email.subject = template.templateTitle;
                    email.body = emailBody;
                }
                else
                {
                    // Fallback if template is not found
                    email.tomail = result2.EmailID;
                    //email.CCmail = UserManager.User.EmailID;
                    email.CCmail = "abhayrahangdale100@outlook.com";
                    email.Bccmail = "Abhay.Rahangadale@cylsys.com";
                    email.subject = "Correction Level 1: Ticket Id: " + objModel.Requestid;
                    email.body = "Please complete correction of Level-1<br>" + objModel.Description;
                }
            }
            else if (UserManager.User.RoleID == 1026 && Result.isclose_design == 2)
            {
                if (objModel.status == 15)
                {
                    Response.Message = "You cannot make corrections as the ticket is currently in progress.";
                    return Response;
                }
                objModel.NoOfCorrection = "Auto Level 2";
                objModel.status = 15;
                allstatus = String.Format("Level 2 - Designer Head {0}", DateTime.Now);

                // Fetch email template for Level 2 correction
                var templateTitle = "Level2DesignTicket";
                var template = GetSingleTemplateDetail(templateTitle);
                if (template != null)
                {
                    string emailBody = template.templateDescription;
                    emailBody = emailBody.Replace("{Requester_Name}", objModel.RequesterName)
                                        .Replace("{Ticket_Number}", objModel.Requestid.ToString())
                                        .Replace("{Designer_Name}", Result.Designer_name);

                    email.tomail = result2.EmailID;
                    //email.CCmail = UserManager.User.EmailID;
                    email.CCmail = "abhayrahangdale100@outlook.com";
                    email.Bccmail = "Abhay.Rahangadale@cylsys.com";
                    email.subject = template.templateTitle;
                    email.body = emailBody;
                }
                else
                {
                    // Fallback if template is not found
                    email.tomail = result2.EmailID;
                    //email.CCmail = UserManager.User.EmailID;
                    email.CCmail = "abhayrahangdale100@outlook.com";
                    email.Bccmail = "Abhay.Rahangadale@cylsys.com";
                    email.subject = "Correction Level 2: Ticket Id: " + objModel.Requestid;
                    email.body = "Please complete correction of Level-2<br>" + objModel.Description;
                }
            }
            else if (UserManager.User.RoleID == 1026 && Result.isclose_design == 3)
            {
                if (objModel.status == 16)
                {
                    Response.Message = "You cannot make corrections as the ticket is currently in progress.";
                    return Response;
                }
                objModel.NoOfCorrection = "Auto Level 3";
                objModel.status = 16;
                allstatus = String.Format("Level 3 - Designer Head {0}", DateTime.Now);

                // Fetch email template for Level 3 correction
                var templateTitle = "Level3DesignTicket";
                var template = GetSingleTemplateDetail(templateTitle);
                if (template != null)
                {
                    string emailBody = template.templateDescription;
                    emailBody = emailBody.Replace("{Requester_Name}", objModel.RequesterName)
                                        .Replace("{Ticket_Number}", objModel.Requestid.ToString())
                                        .Replace("{Designer_Name}", Result.Designer_name);

                    email.tomail = result2.EmailID;
                    //email.CCmail = UserManager.User.EmailID;
                    email.CCmail = "abhayrahangdale100@outlook.com";
                    email.Bccmail = "Abhay.Rahangadale@cylsys.com";
                    email.subject = template.templateTitle;
                    email.body = emailBody;
                }
                else
                {
                    // Fallback if template is not found
                    email.tomail = result2.EmailID;
                    //email.CCmail = UserManager.User.EmailID;
                    email.CCmail = "abhayrahangdale100@outlook.com";
                    email.Bccmail = "Abhay.Rahangadale@cylsys.com";
                    email.subject = "Correction Level 3: Ticket Id: " + objModel.Requestid;
                    email.body = "Please complete correction of Level-3<br>" + objModel.Description;
                }
            }
            else if (UserManager.User.RoleID == 1026 && Result.isclose_design >= 4)
            {
                Response.Status = false;
                objModel.status = 4;
                Response.Message = "Ticket has been locked. Need approval from CMO";
                isresponse = true;

                // Fetch email template for locked ticket
                var templateTitle = "TicketLocked";
                var template = GetSingleTemplateDetail(templateTitle);
                if (template != null)
                {
                    string emailBody = template.templateDescription;
                    emailBody = emailBody.Replace("{Requester_Name}", objModel.RequesterName)
                                        .Replace("{Ticket_Number}", objModel.Requestid.ToString())
                                        .Replace("{CMO}","Piyush");

                    email.tomail = "Piyush.dubey@cylsys.com,poonam.singh@cylsys.com";
                    //email.CCmail = UserManager.User.EmailID;
                    email.CCmail = "abhayrahangdale100@outlook.com";
                    email.Bccmail = "Abhay.Rahangadale@cylsys.com";
                    email.subject = template.templateTitle;
                    email.body = emailBody;
                }
                else
                {
                    // Fallback if template is not found
                    email.tomail = "poonam.singh@cylsys.com";
                    //email.CCmail = UserManager.User.EmailID;
                    email.CCmail = "abhayrahangdale100@outlook.com";
                    email.Bccmail = "Anshu.khare@cylsys.com,Abhay.Rahangadale@cylsys.com";
                    email.subject = "Ticket has been locked: Ticket Id: " + objModel.Requestid;
                    email.body = "This ticket has been locked after Level-3 correction. Please obtain approval from CMO.";
                }
                //em.SendEmail2(email);
                em.SendEmail(email.tomail, email.CCmail, email.Bccmail, email.body, email.subject);

                return Response;
            }
                //19_06_2025 DH to assign designer then not change anythings no update and reject
                //else if (UserManager.User.RoleID==1024 && objModel.Designer_name != null)
                //{
                //     Response.Message = "You cannot make corrections as the ticket is currently in progress. and Designer Assign alredy";
                //    return Response;
                //}
                if (UserManager.User.RoleID == 1024 && string.IsNullOrEmpty(Result.Designer_name) == false)
                {
                    Response.Message = "Designer already assigned. You cannot assign again.";
                    return Response;
                }


                else if (UserManager.User.RoleID == 1024)
                {
                    // Fetch email template for designer assignment
                    var templateTitle = "TaskAssignment";
                    var template = GetSingleTemplateDetail(templateTitle);
                    if (template != null)
                    {
                        string emailBody = template.templateDescription;
                        emailBody = emailBody.Replace("{Requester_Name}", objModel.RequesterName ?? "N/A")
                                            .Replace("{Ticket_Number}", objModel.Requestid.ToString())
                                            .Replace("{Designer_Name}", objModel.Designer_name ?? "N/A")
                                            .Replace("{RequestedBy}", UserManager.User.UserName ?? "N/A");


                        email.tomail = objModel.Designer_Email;
                        email.CCmail = UserManager.User.EmailID;
                        email.Bccmail = "Abhay.Rahangadale@cylsys.com";
                        email.subject = template.templateTitle;
                        email.body = emailBody;
                    }
                    else
                    {
                        // Fallback if template is not found
                        email.tomail = objModel.Designer_Email;
                        email.CCmail = UserManager.User.EmailID;
                        email.Bccmail = "Anshu.khare@cylsys.com,Abhay.Rahangadale@cylsys.com";
                        email.subject = "Designer Assigned: Ticket Id: " + objModel.Requestid;
                        email.body = "please done your task before deadline";
                    }
                    objModel.status = 5; // Status for designer assigned
                }

           
                var ass = objModel.requestdate?.Date ?? (object)DBNull.Value;
                //con.Open();
                SqlCommand cmd = new SqlCommand("sp_insert_ticket_data", con, transaction); // Use correct stored procedure for update
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@RequesterName", objModel.RequesterName);
                cmd.Parameters.AddWithValue("@requestid", objModel.Requestid);
                cmd.Parameters.AddWithValue("@RequestDate", ass);
                cmd.Parameters.AddWithValue("@CreatedDate", CurrentUtcDate);
                cmd.Parameters.AddWithValue("@RequestTime", objModel.RequestTime);
                cmd.Parameters.AddWithValue("@Project", objModel.projectid);
                cmd.Parameters.AddWithValue("@Division", objModel.Division);
                cmd.Parameters.AddWithValue("@Designer_name", objModel.Designer_name);
                cmd.Parameters.AddWithValue("@Designer_Email", objModel.Designer_Email);
                cmd.Parameters.AddWithValue("@status", objModel.status);
                cmd.Parameters.AddWithValue("@JobCategory", objModel.JobCategory);
                cmd.Parameters.AddWithValue("@subcategory", objModel.subcategory);
                cmd.Parameters.AddWithValue("@Quantity", objModel.Quantity);
                cmd.Parameters.AddWithValue("@NoOfCorrection", objModel.NoOfCorrection);
                cmd.Parameters.AddWithValue("@Description", objModel.Description);
                cmd.Parameters.AddWithValue("@job_start_date", objModel.job_start_date);
                cmd.Parameters.AddWithValue("@job_end_date", objModel.job_end_date);
                cmd.Parameters.AddWithValue("@deadline_date", objModel.deadline_date);
                cmd.Parameters.AddWithValue("@created_by", UserManager.User.UserName);
                cmd.Parameters.AddWithValue("@level1", allstatus);
                cmd.Parameters.AddWithValue("@correctiondate", objModel.correctiondate);

                cmd.ExecuteNonQuery();
                Response.Message = MessageHelper.DealDataUpdated;
                Response.Status = true;

                if (Response.Status && !isresponse)
                {
                    //em.SendEmail2(email);
                    em.SendEmail(email.tomail, email.CCmail, email.Bccmail, email.body, email.subject);

                }
                transaction.Commit();
            }
            catch (Exception ex)
            {

                if (transaction != null)
                {
                    transaction.Rollback(); // Roll back if email or database fails
                }
                ExceptionLogging.LogException(ex);
                Response.Status = false;
                Response.Message = MessageHelper.ExceptionMessage;
            }
            finally
            {
                con.Close();
                con.Dispose();
            }

            return Response;
        }


        public ResponseModel Ticketcloseing(TicketlDataModel objModel)
        {
            emailmodel email = new emailmodel();
            int ismarketing = 0;
            int isdesign = 0;
            var allstatus = "";
            ResponseModel Response = new ResponseModel();
            var Result = GetSingleDealData(objModel.Requestid);
            var result2 = objDALUserManagement.getemail(Result.Designer_name);
            var market = objDALUserManagement.getemail(Result.RequesterName);
            //var market2 = objDALUserManagement.getemail(RequestModel)
            SqlConnection con = new SqlConnection(CommonHelper.GetConnectionString);
            SqlTransaction transaction = null;
            var CurrentUtcDate = CommonHelper.GetDate;


            try
            {
                con.Open();
                transaction = con.BeginTransaction();

                //19_06_2025 abhay change for validation 

                if (UserManager.User.RoleID == 1026 && Result.isclose_design == 0)
                {
                    Response.Message = "You cannot make corrections as the ticket is currently in progress and the designer has not yet completed the assigned work.";
                    return Response;
                }
                if (UserManager.User.RoleID == 1026 && Result.status ==14 && Result.isclose_design == 1)
                {
                    Response.Message = " You cannot make corrections as the ticket is currently in progress and the designer has not yet completed the assigned work.  ";
                    return Response;
                }
                if (UserManager.User.RoleID == 1026 && Result.status == 15 && Result.isclose_design == 2)
                {
                    Response.Message = " You cannot make corrections as the ticket is currently in progress and the designer has not yet completed the assigned work. ";
                    return Response;
                }
                if (UserManager.User.RoleID == 1026 && Result.status == 16 && Result.isclose_design == 3)
                {
                    Response.Message = " You cannot make corrections as the ticket is currently in progress and the designer has not yet completed the assigned work. ";
                    return Response;
                }




                if (UserManager.User.RoleID == 1026 && Result.isclose_design >=1)
                {
                ismarketing = objModel.isclose_markeing + 1;
                objModel.status = 12;
                allstatus = String.Format("Closed - Designer Head {0}", DateTime.Now);

                // Fetch email template for ticket closure
                var templateTitle = "TicketClosedByRequester";
                var template = GetSingleTemplateDetail(templateTitle);
                if (template != null)
                {
                    string emailBody = template.templateDescription;
                    emailBody = emailBody.Replace("{Requester_Name}", Result.RequesterName ?? "N/A")
                                        .Replace("{Ticket_Number}", objModel.Requestid.ToString())
                                        .Replace("{Designer_Name}", Result.Designer_name ?? "N/A");

                     email.tomail = "poonam.singh@cylsys.com" + objModel.Designer_Email;
                    //email.CCmail = UserManager.User.EmailID;
                    email.CCmail = "abhayrahangdale100@outlook.com";
                    email.Bccmail = "Abhay.Rahangadale@cylsys.com";
                    email.subject = template.templateTitle;
                    email.body = emailBody;
                }
                else
                {
                    // Fallback if template is not found
                    email.tomail = email.tomail = "poonam.singh@cylsys.com, " + objModel.Designer_Email;

                    //email.CCmail = UserManager.User.EmailID;
                    email.CCmail = "abhayrahangdale100@outlook.com";
                    email.Bccmail = "Abhay.Rahangadale@cylsys.com";
                    email.subject = "Ticket has been closed: Ticket Id: " + objModel.Requestid;
                    email.body = "Yes, I have checked the design, and it is perfect. Thank you.";
                }
             }
             else if (Result.isclose_design > 3)
             {
                ismarketing = objModel.isclose_markeing + 1;
                    Response.Message = "You cannot make corrections as the ticket is currently in progress.";
                    return Response;
                }

                //19_06_2025 abhay change for validation 
               else if (UserManager.User.RoleID == 1025 && Result.correctiondate != null && Result.isclose_design >= 1)
                {
                    Response.Message = "You cannot make corrections as the ticket is currently in progress.";
                    return Response;

                }

                else if (UserManager.User.RoleID == 1025 && Result.isclose_design < 4)
             {
                 




                        isdesign = Result.isclose_design + 1;
                
                allstatus = String.Format("Design Completed - Designer {0}", DateTime.Now);

                // Fetch email template for job completion
                var templateTitle = "JobCompleted";
                var template = GetSingleTemplateDetail(templateTitle);
                if (template != null)
                {
                    string emailBody = template.templateDescription;
                    emailBody = emailBody.Replace("{Requester_Name}", Result.RequesterName ?? "N/A")
                                        .Replace("{Ticket_Number}", objModel.Requestid.ToString())
                                        .Replace("{Designer_Name}", Result.Designer_name ?? "N/A");

                    email.tomail =  $"{market.EmailID}";
                    email.CCmail = UserManager.User.EmailID;
                    email.Bccmail = "Abhay.Rahangadale@cylsys.com";
                    email.subject = template.templateTitle;
                    email.body = emailBody;
                }
                else
                {
                    // Fallback if template is not found
                    email.tomail = $"{market.EmailID},{objModel.Designer_Email}";
                    email.CCmail = UserManager.User.EmailID;
                    email.Bccmail = "Anshu.khare@cylsys.com,Abhay.Rahangadale@cylsys.com";
                    email.subject = "Your job request has been completed: Ticket Id: " + objModel.Requestid;
                    email.body = "Your request has been completed. Please check this job.";
                }
                if (isdesign == 4)
                {
                    var templateTitlee = "TicketLocked";
                    var templatee = GetSingleTemplateDetail(templateTitlee);
                    if (templatee != null)
                    {
                        string emailBody = templatee.templateDescription;
                        emailBody = emailBody.Replace("{Requester_Name}", objModel.RequesterName)
                                            .Replace("{Ticket_Number}", objModel.Requestid.ToString())
                                            .Replace("{CMO}", "Piyush");

                        email.tomail = "Piyush.dubey@cylsys.com,poonam.singh@cylsys.com";
                        email.CCmail = UserManager.User.EmailID;
                        email.Bccmail = "Abhay.Rahangadale@cylsys.com";
                        email.subject = template.templateTitle;
                        email.body = emailBody;
                    }
                    objModel.status = 19;

                }
             }

             if (UserManager.User.RoleID == 1027)
             {
                objModel.status = 2;
                allstatus = String.Format("Level 3 - CMO {0}", DateTime.Now);

             }

           
                SqlCommand cmd = new SqlCommand("sp_insert_close", con, transaction);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@requestid", objModel.Requestid);
                cmd.Parameters.AddWithValue("@isclose_design", isdesign);
                cmd.Parameters.AddWithValue("@status", objModel.status);
                cmd.Parameters.AddWithValue("@created_by", UserManager.User.UserName);
                cmd.Parameters.AddWithValue("@correctiondate", objModel.correctiondate ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@ismarketing", ismarketing);

                cmd.ExecuteNonQuery();
                Response.Message = MessageHelper.DealDataUpdated;
                Response.Status = true;

                if (Response.Status)
                {
                    em.SendEmail(email.tomail, email.CCmail, email.Bccmail, email.body, email.subject);
                }
                transaction.Commit();
            }
            catch (Exception ex)
            {

                if (transaction != null)
                {
                    transaction.Rollback(); // Roll back if email or database fails
                }
                ExceptionLogging.LogException(ex);
                Response.Status = false;
                Response.Message = MessageHelper.ExceptionMessage;
            }
            finally
            {
                con.Close();
                con.Dispose();
            }

            return Response;
        }

        public ResponseModel UpdateApproval(TicketlDataModel objModel)
        {
            emailmodel email = new emailmodel();
            bool isapprove = objModel.isApproved;
            int isdesign = 0;
            var allstatus = "";
            ResponseModel Response = new ResponseModel();
            var Result = GetSingleDealData(objModel.Requestid);
            var result2 = objDALUserManagement.getemail(Result.RequesterName);
            SqlConnection con = new SqlConnection(CommonHelper.GetConnectionString);
            SqlTransaction transaction = null;
            var CurrentUtcDate = CommonHelper.GetDate;

            try
            {
                con.Open();
                transaction = con.BeginTransaction();



                if (UserManager.User.RoleID == 1027 && Result.status == 19)
                {
                  if (objModel.isApproved)
                  {
                    objModel.status = 21;
                    allstatus = String.Format("Approved - CMO {0}", DateTime.Now);

                    // Fetch email template for ticket approval
                    var templateTitle = "TicketApprovedCMO";
                    var template = GetSingleTemplateDetail(templateTitle);
                    if (template != null)
                    {
                        string emailBody = template.templateDescription;
                        emailBody = emailBody.Replace("{Requester_Name}", Result.RequesterName ?? "N/A")
                                            .Replace("{Ticket_Number}", objModel.Requestid.ToString())
                                            .Replace("{Remark}", objModel.remark ?? "N/A");

                            email.tomail = $"poonam.singh@cylsys.com,{Result.Designer_Email}";
                            //email.tomail = $"poonam.singh@cylsys.com";

                            email.CCmail = UserManager.User.EmailID;
                        email.Bccmail = "Anshu.khare@cylsys.com,Abhay.Rahangadale@cylsys.com";
                        email.subject = template.templateTitle;
                        email.body = emailBody;
                    }
                    else
                    {
                        // Fallback if template is not found
                        email.tomail = $"poonam.singh@cylsys.com,{Result.Designer_Email}";
                        email.CCmail = UserManager.User.EmailID;
                        email.Bccmail = "Anshu.khare@cylsys.com,Abhay.Rahangadale@cylsys.com";
                        email.subject = "Ticket Approval: Ticket Id: " + objModel.Requestid;
                        email.body = "This ticket has been approved after Level-3. Please unlock the ticket.";
                    }
                    Response.Message = "Ticket has been approved.";
                }
                else
                {
                    objModel.status = 20;
                    allstatus = String.Format("Rejected - CMO {0}", DateTime.Now);

                    // Fetch email template for ticket rejection
                    var templateTitle = "TicketRejectedCMO";
                    var template = GetSingleTemplateDetail(templateTitle);
                    if (template != null)
                    {
                        string emailBody = template.templateDescription;
                        emailBody = emailBody.Replace("{Requester_Name}", Result.RequesterName ?? "N/A")
                                            .Replace("{Ticket_Number}", objModel.Requestid.ToString())
                                            .Replace("{Remark}", objModel.remark ?? "N/A");

                        email.tomail = $"poonam.singh@cylsys.com,{Result.Designer_Email}";
                        email.CCmail = UserManager.User.EmailID;
                        email.Bccmail = "Anshu.khare@cylsys.com,Abhay.Rahangadale@cylsys.com";
                        email.subject = template.templateTitle;
                        email.body = emailBody;
                    }
                    else
                    {
                        // Fallback if template is not found
                        email.tomail = $"poonam.singh@cylsys.com,{Result.Designer_Email}";
                        email.CCmail = UserManager.User.EmailID;
                        email.Bccmail = "Anshu.khare@cylsys.com,Abhay.Rahangadale@cylsys.com";
                        email.subject = "Ticket Rejection: Ticket Id: " + objModel.Requestid;
                        email.body = "This ticket has been rejected after Level-3. Please do not unlock the ticket.";
                    }
                    Response.Message = "Ticket has been rejected.";
                }
            }

                //19_06_2025 DH to assign designer then not change anythings no update and reject
                else if (UserManager.User.RoleID == 1024 && objModel.Designer_name != null)
                {
                    Response.Message = "You cannot make corrections as the ticket is currently in progress. and Designer Assign alredy";
                    return Response;
                }
                else if (UserManager.User.RoleID == 1024 && Result.status == 1)
            {
                if (!objModel.isApproved)
                {
                    objModel.status = 20;
                    allstatus = String.Format("Rejected - Designer Head {0}", DateTime.Now);

                    // Fetch email template for ticket rejection by designer head
                    var templateTitle = "TicketRejectedDesignerHead";
                    var template = GetSingleTemplateDetail(templateTitle);
                    if (template != null)
                    {
                        string emailBody = template.templateDescription;
                        emailBody = emailBody.Replace("{Requester_Name}", Result.RequesterName ?? "N/A")
                                            .Replace("{RequestID}", objModel.Requestid.ToString())
                                            .Replace("{Remark}", objModel.remark ?? "N/A");

                        email.tomail = result2.EmailID;
                        email.CCmail = UserManager.User.EmailID;
                        email.Bccmail = "Anshu.khare@cylsys.com,Abhay.Rahangadale@cylsys.com";
                        email.subject = template.templateTitle;
                        email.body = emailBody;
                    }
                    else
                    {
                        // Fallback if template is not found
                        email.tomail = "Piyush.dubey@cylsys.com";
                        email.CCmail = UserManager.User.EmailID;
                        email.Bccmail = "Anshu.khare@cylsys.com,Abhay.Rahangadale@cylsys.com";
                        email.subject = "Ticket Rejection: Ticket Id: " + objModel.Requestid;
                        email.body = "This ticket has been rejected by Designer Head.";
                    }
                    Response.Message = "Ticket rejected by Designer Head!";
                }
            }

            
                SqlCommand cmd = new SqlCommand("sp_approve_rejcmo_mee_new", con, transaction);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@requestid", objModel.Requestid);
                cmd.Parameters.AddWithValue("@remark", objModel.remark ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@isapprove", objModel.isApproved);
                cmd.Parameters.AddWithValue("@status", objModel.status);
                cmd.Parameters.AddWithValue("@userRole", UserManager.User.RoleID);

                cmd.ExecuteNonQuery();
                Response.Message = Response.Message ?? MessageHelper.DealDataUpdated;
                Response.Status = true;

                if (Response.Status)
                {
                    em.SendEmail(email.tomail, email.CCmail, email.Bccmail, email.body, email.subject);
                }
                transaction.Commit();
            }
            catch (Exception ex)
            {
                if (transaction != null)
                {
                    transaction.Rollback(); // Roll back if email or database fails
                }
                ExceptionLogging.LogException(ex);
                Response.Status = false;
                Response.Message = MessageHelper.ExceptionMessage;
            }
            finally
            {
                con.Close();
                con.Dispose();
            }

            return Response;
        }


        // before code ok
        #endregion
        #region update deal details
        //public ResponseModel Ticketcloseing(TicketlDataModel objModel)
        //{
        //    emailmodel email = new emailmodel();
        //    int ismarketing = 0;
        //    int isdesign = 0;
        //    var allstatus = "";
        //    // bool emailExists;
        //    ResponseModel Response = new ResponseModel();
        //    var Result = GetSingleDealData(objModel.Requestid);
        //    var result2 = objDALUserManagement.getemail(Result.Designer_name);
        //    var market = objDALUserManagement.getemail(Result.RequesterName);
        //    SqlConnection con = new SqlConnection(CommonHelper.GetConnectionString);
        //    var CurrentUtcDate = CommonHelper.GetDate;

        //    if (UserManager.User.RoleID == 1026 && Result.isclose_design >= 1)
        //    {
        //        ismarketing = objModel.isclose_markeing + 1;
        //        objModel.status = 12;
        //        email.tomail = result2.EmailID;
        //        email.CCmail = UserManager.User.EmailID;
        //        email.Bccmail = "Anshu.khare@cylsys.com,Abhay.Rahangadale@cylsys.com";
        //        email.subject = "the ticket has been closed :" +objModel.Requestid;
        //        email.body = "yes i have checked design that is perfect thank you ";

        //    }
        //    if (Result.isclose_design > 3)
        //    {
        //        ismarketing = objModel.isclose_markeing + 1;

        //    }
        //    if (UserManager.User.RoleID == 1025 && Result.isclose_design <4)
        //    {
        //        isdesign= Result.isclose_design+ 1;
        //        email.tomail = market.EmailID;
        //        email.CCmail = UserManager.User.EmailID;
        //        email.Bccmail = "Anshu.khare@cylsys.com,Abhay.Rahangadale@cylsys.com";
        //        email.subject = "your job request has been completed :" + objModel.Requestid;
        //        email.body = "your request has been completed please check this job";
        //        //objModel.status = 3;
        //        if (isdesign == 4)
        //        {
        //        objModel.status = 19;

        //        }

        //    }
        //    if (UserManager.User.RoleID == 1027)
        //    {
        //        objModel.status = 2;
        //        allstatus = String.Format("Level 3 - CMO {0}", DateTime.Now);

        //    }

        //    /* using (SqlCommand cmdCheckEmail = new SqlCommand("SELECT COUNT(*) FROM tblMCompanyUser WHERE EmailID=@Email", con))
        //     {
        //         con.Open();
        //         cmdCheckEmail.Parameters.AddWithValue("@Email", objModel.Contact);
        //         emailExists = (int)cmdCheckEmail.ExecuteScalar() > 0;

        //     }*/
        //    /* if (objModel.status == 1 || objModel.status == 5)
        //       {

        //         if (emailExists)
        //         {*/
        //    try
        //    {
        //        var ass = (objModel.requestdate?.Date ?? (object)DBNull.Value);
        //        con.Open();
        //        SqlCommand cmd = new SqlCommand("sp_insert_close", con);
        //        cmd.CommandType = CommandType.StoredProcedure;

        //        cmd.Parameters.AddWithValue("@requestid", objModel.Requestid);
        //        cmd.Parameters.AddWithValue("@isclose_design", isdesign);
        //        cmd.Parameters.AddWithValue("@status", objModel.status);

        //        cmd.Parameters.AddWithValue("@created_by", UserManager.User.UserName);
        //        //cmd.Parameters.AddWithValue("@level1", objModel.NoOfCorrection);
        //        cmd.Parameters.AddWithValue("@correctiondate", objModel.correctiondate);
        //        cmd.Parameters.AddWithValue("@ismarketing", ismarketing);

        //        cmd.ExecuteNonQuery();
        //        Response.Message = MessageHelper.DealDataUpdated;
        //        Response.Status = true;
        //        if (Response.Status == true)
        //        {
        //            Commonemail obj=new Commonemail();
        //            {
        //                obj.SendEmail2(email);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ExceptionLogging.LogException(ex);
        //        Response.Status = false;
        //        Response.Message = MessageHelper.ExceptionMessage;
        //    }
        //    finally
        //    {
        //        con.Close();
        //        con.Dispose();
        //    }

        //    return Response;
        //}
        //#endregion
        //#region update deal details
        //public ResponseModel UpdateApproval(TicketlDataModel objModel)
        //{
        //    emailmodel email = new emailmodel();
        //    Boolean isapprove = false;
        //    int isdesign = 0;
        //    var allstatus = "";
        //    // bool emailExists;
        //    ResponseModel Response = new ResponseModel();
        //    var Result = GetSingleDealData(objModel.Requestid);
        //    SqlConnection con = new SqlConnection(CommonHelper.GetConnectionString);
        //    var CurrentUtcDate = CommonHelper.GetDate;

        //    if (UserManager.User.RoleID == 1027 && Result.status == 19)
        //    {

        //        if (objModel.isApproved) {
        //            objModel.status = 21;
        //            Response.Message = "ticket has been Approved.";

        //            email.tomail = "poonam.singh@cylsys.com";
        //            email.CCmail = UserManager.User.EmailID;
        //            email.Bccmail = "Anshu.khare@cylsys.com,Abhay.Rahangadale@cylsys.com";
        //            email.subject = "ticket Apprval Ticket Id" + objModel.Requestid;
        //            email.body = "this ticket has been Approve after Level-3 please unclock the ticket";
        //        }
        //        else
        //        {
        //            email.tomail = "poonam.singh@cylsys.com";
        //            email.CCmail = UserManager.User.EmailID;
        //            email.Bccmail = "Anshu.khare@cylsys.com , Abhay.Rahangadale@cylsys.com";
        //            email.subject = "ticket Rejection Ticket Id" + objModel.Requestid;
        //            email.body = "this ticket has been Reject after Level-3 please don't unclock the ticket";
        //            objModel.status = 20;
        //        }

        //    }

        //    else if (UserManager.User.RoleID == 1024 && Result.status == 1)
        //    {

        //        if (!objModel.isApproved) 
        //        {
        //            objModel.status = 20; // Rejected
        //            Response.Message = "Ticket Rejected by Designer Head! ";
        //            email.tomail = "poonam.singh@cylsys.com";
        //            email.CCmail = UserManager.User.EmailID;
        //            email.Bccmail = "Anshu.khare@cylsys.com , Abhay.Rahangadale@cylsys.com";
        //            email.subject = "ticket Rejection Ticket Id" + objModel.Requestid;
        //            email.body = "this ticket has been Reject after to designer head";
        //            objModel.status = 20;
        //        }

        //    }

        //    try
        //    {
        //        //var ass = (objModel.requestdate?.Date ?? (object)DBNull.Value);
        //        con.Open();
        //        SqlCommand cmd = new SqlCommand("sp_approve_rejcmo_mee", con);
        //        cmd.CommandType = CommandType.StoredProcedure;

        //        cmd.Parameters.AddWithValue("@requestid", objModel.Requestid);
        //        cmd.Parameters.AddWithValue("@remark", objModel.remark);
        //        cmd.Parameters.AddWithValue("@isapprove", objModel.isApproved);
        //        cmd.Parameters.AddWithValue("@status", objModel.status);
        //        cmd.Parameters.AddWithValue("@userRole", UserManager.User.RoleID);
        //        //cmd.Parameters.AddWithValue("@created_by", UserManager.User.UserName);
        //        //cmd.Parameters.AddWithValue("@level1", objModel.NoOfCorrection);
        //        //cmd.Parameters.AddWithValue("@correctiondate", Result.correctiondate);
        //        //cmd.Parameters.AddWithValue("@ismarketing", ismarketing);

        //        cmd.ExecuteNonQuery();
        //        Response.Message = MessageHelper.DealDataUpdated;
        //        Response.Status = true;
        //        if (Response.Status == true)
        //        {

        //            em.SendEmail2(email);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ExceptionLogging.LogException(ex);
        //        Response.Status = false;
        //        Response.Message = MessageHelper.ExceptionMessage;
        //    }
        //    finally
        //    {
        //        con.Close();
        //        con.Dispose();
        //    }
        //    /*}
        //    else
        //    {
        //        Response.Message = "This Email not Exist in contact Pleae Contact your Admin";
        //    }*/
        //    /* }
        //     else
        //       {
        //           Response.Status = false;
        //           Response.Message = "No access to updates before rejection or after approval";


        //       }*/

        //    return Response;
        //}
        #endregion







        #region update deal action 
        /*public ResponseModel UpdateDealAction(UpdateDealAction objModel)
        {
            ResponseModel Response = new ResponseModel();
            SqlConnection con = new SqlConnection(CommonHelper.GetConnectionString);
            try
            {
                var CurrentUtcDate = CommonHelper.GetDate;
                var CompanyUserID = UserManager.User.UserID;
                var CompanyID = UserManager.User.CompanyID;
                SqlCommand cmd = new SqlCommand("sproc_UpdatetblDealAction", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ActionID", objModel.ActionID);
                cmd.Parameters.AddWithValue("@CompanyUserID", CompanyUserID);
                cmd.Parameters.AddWithValue("@CompanyID", CompanyID);
                cmd.Parameters.AddWithValue("@DealID", objModel.DealID);
                con.Open();
                cmd.ExecuteNonQuery();
                Response.Status = true;
                Response.ID = objModel.DealID;
                Response.Message = MessageHelper.DealActionUpdated;
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                Response.Status = false;
                Response.Message = MessageHelper.ExceptionMessage;
            }
            finally
            {
                con.Close();
                con.Dispose();
            }
            return Response;
        }*/
        #endregion








        /* public List<TicketlDataModel> GetDealListforapproval(TicketlDataModel objModel)
         {
             List<TicketlDataModel> DealData = new List<TicketlDataModel>();
             SqlConnection con = new SqlConnection(CommonHelper.GetConnectionString);
             try
             {
                 var CompanyID = UserManager.User.CompanyID;
                 var CompanyUserID = UserManager.User.UserID;
                 var fullAccess = UserManager.User.RoleID > 0 ? UserManager.User.RoleRightDetails.Where(x => x.PageID == 4).FirstOrDefault().FullAccess : true;
                 SqlCommand cmd = new SqlCommand("sproc_GettblDealData_for_Approval", con);
                 cmd.CommandType = CommandType.StoredProcedure;
                 cmd.Parameters.AddWithValue("@CompanyID", CompanyID);
                 cmd.Parameters.AddWithValue("@CompanyUserID", CompanyUserID);
                 cmd.Parameters.AddWithValue("@FullAccess", fullAccess);
                 cmd.Parameters.AddWithValue("@DealActionID", objModel.DealActionID);
                 con.Open();
                 SqlDataAdapter da = new SqlDataAdapter();
                 da.SelectCommand = cmd;
                 DataSet ds = new DataSet();
                 da.Fill(ds);

                 for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                 {
                     TicketlDataModel deal = new TicketlDataModel();
                     deal.DealID = Convert.ToInt32(ds.Tables[0].Rows[i]["DealID"].ToString());
                     deal.DealData = ds.Tables[0].Rows[i]["DealData"].ToString();
                     deal.AddedDate = ds.Tables[0].Rows[i]["AddedDate"].ToString();
                     *//* deal.ClientID = ds.Tables[0].Rows[i]["ClientID"] != DBNull.Value ? Convert.ToInt32(ds.Tables[0].Rows[i]["ClientID"].ToString()) : 0;
                      deal.ClientPOCID = ds.Tables[0].Rows[i]["ClientPOCID"] != DBNull.Value ? Convert.ToInt32(ds.Tables[0].Rows[i]["ClientPOCID"].ToString()) : 0;*//*
                     deal.ClientName = ds.Tables[0].Rows[i]["ClientName"] != DBNull.Value ? ds.Tables[0].Rows[i]["ClientName"].ToString() : "";
                     deal.ClientPOCName = ds.Tables[0].Rows[i]["ClientPOCName"] != DBNull.Value ? ds.Tables[0].Rows[i]["ClientPOCName"].ToString() : "";
                     deal.DealName = ds.Tables[0].Rows[i]["DealName"] != DBNull.Value ? ds.Tables[0].Rows[i]["DealName"].ToString() : "";
                     deal.DealActionID = ds.Tables[0].Rows[i]["DealActionID"] != DBNull.Value ? Convert.ToInt32(ds.Tables[0].Rows[i]["DealActionID"].ToString()) : 0;
                     deal.DealActionName = ds.Tables[0].Rows[i]["DealActionName"] != DBNull.Value ? ds.Tables[0].Rows[i]["DealActionName"].ToString() : "";
                     deal.UserName = ds.Tables[0].Rows[i]["UserName"] != DBNull.Value ? ds.Tables[0].Rows[i]["UserName"].ToString() : "";
                     deal.Subject = ds.Tables[0].Rows[i]["Subject"] != DBNull.Value ? ds.Tables[0].Rows[i]["Subject"].ToString() : "";
                     deal.Contact = ds.Tables[0].Rows[i]["Contact"] != DBNull.Value ? ds.Tables[0].Rows[i]["Contact"].ToString() : "";
                     deal.Description = ds.Tables[0].Rows[i]["Description"] != DBNull.Value ? ds.Tables[0].Rows[i]["Description"].ToString() : "";
                     deal.Projectname = ds.Tables[0].Rows[i]["Projectname"] != DBNull.Value ? ds.Tables[0].Rows[i]["Projectname"].ToString() : "";
                     deal.status = ds.Tables[0].Rows[i]["status"] != DBNull.Value ? Convert.ToInt32(ds.Tables[0].Rows[i]["status"].ToString()) : 0;
                     deal.TicketStatus = ds.Tables[0].Rows[i]["TicketStatus"] != DBNull.Value ? ds.Tables[0].Rows[i]["TicketStatus"].ToString() : "";

                     DealData.Add(deal);
                 }

             }
             catch (Exception ex)
             {
                 ExceptionLogging.LogException(ex);
                 DealData = new List<TicketlDataModel>();
             }
             finally
             {
                 con.Close();
                 con.Dispose();
             }
             return DealData.OrderByDescending(x => x.DealID).ToList();
         }*/

        /* public ResponseModel UpdateApproval(TicketlDataModel objModel)
         {
             bool emailExists;

             var Approver = "";
             var Allemail = "";
             var error = "";
             var Tomail = "";
             var allstatus = "";
             var Approval_sub = "";


             var To_name = "";
             var datateamTo_name = "";
             ResponseModel Response = new ResponseModel();
             TemplateModel emailModel = new TemplateModel();
             Idalticket objDAlticket = new DAlticket();
             var Resultdeal = objDAlticket.GetSingleDealData(objModel.DealID);
         var Result1 = "";//getmaildetails(Resultdeal.Projectname);
             var username = UserManager.User.UserName;
             var CurrentUtcDate = CommonHelper.GetDate;
             var CompanyUserID = UserManager.User.UserID;
             var CompanyID = UserManager.User.CompanyID;
             var useremail = UserManager.User.EmailID;
             var UserName = UserManager.User.UserName;
             var secemailtemplate = "";
             var Req_sub = "";
             SqlConnection con = new SqlConnection(CommonHelper.GetConnectionString);
             try
             {

                 using (SqlCommand datateam = new SqlCommand("select username from tblMCompanyUser where emailid in (@MailCC)", con))
                 {
                     con.Open();
                    // datateam.Parameters.AddWithValue("@MailCC", Result1.MailCC);

                     using (SqlDataReader reader = datateam.ExecuteReader())
                     {
                         if (reader.Read())
                         {
                             datateamTo_name = reader["username"].ToString();

                         }
                     }
                 }


                 if (!(Resultdeal.status == objModel.status))
                 {
                     using (SqlCommand cmdCheckEmail = new SqlCommand("GetWorkFlowCount", con))
                     {
                         cmdCheckEmail.CommandType = CommandType.StoredProcedure;

                         cmdCheckEmail.Parameters.AddWithValue("@projectname", Resultdeal.Projectname);
                         cmdCheckEmail.Parameters.AddWithValue("@companyuserid", CompanyUserID);
                         cmdCheckEmail.Parameters.AddWithValue("@companyid", CompanyID);
                         cmdCheckEmail.Parameters.AddWithValue("@Allemail", Allemail);
                         emailExists = (int)cmdCheckEmail.ExecuteScalar() > 0;
                         bool mdcheck = objDAlticket.checkformddisplay().Status;

                         if (emailExists || mdcheck)
                         {
                             SqlCommand cmd = new SqlCommand("sp_UpdateTicketData", con);
                             cmd.CommandType = CommandType.StoredProcedure;

                             cmd.Parameters.AddWithValue("@Remark", objModel.Remark);
                             cmd.Parameters.AddWithValue("@UserID", CompanyUserID);
                             cmd.Parameters.AddWithValue("@CreatedDate", CurrentUtcDate);
                             cmd.Parameters.AddWithValue("@CompanyID", CompanyID);

                             cmd.Parameters.AddWithValue("@IsApproved", objModel.IsApproved);
                             cmd.Parameters.AddWithValue("@status", objModel.status);
                             cmd.Parameters.AddWithValue("@dealid", objModel.DealID);
                             cmd.Parameters.AddWithValue("@statuslevel", allstatus);


                             cmd.ExecuteNonQuery();
                             Response.Status = true;

                             if (Response.Status)
                             {

                                 Tomail = string.Join(";", new[] { Tomail }.Where(email => !string.IsNullOrWhiteSpace(email)));


                                 var CCmail = string.Join(",", new[] { Result1.MailCC }.Where(email => !string.IsNullOrWhiteSpace(email)));


                                 var Bccmail = Result1.MailBCC;

                                 var result = GetSingleTemplateDetails(emailModel);

                                 if (result != null)
                                 {
                                     var emailbody = result.templateDescription
                                     .Replace("{RequestedBy}", username)
                                     .Replace("{Remark}", objModel.Remark ?? string.Empty)
                                     .Replace("{Ticket_Number}", Convert.ToInt32(Resultdeal.DealID).ToString())
                                     .Replace("{Requester_Name}", Resultdeal.ClientName ?? string.Empty)
                                     .Replace("{first_Approver_Name}", Result1.ApprovalName ?? string.Empty)
                                     .Replace("{sec_Approver_Name}", Result1.secApprovalName ?? string.Empty)
                                     .Replace("{thrd_Approver_Name}", Result1.thrd_ApprovalName ?? string.Empty)

                                     .Replace("{Request_Date}", Resultdeal.requestdate2 ?? string.Empty)
                                     .Replace("{Project_Name}", Resultdeal.Projectname ?? string.Empty);

                                     SendEmail(Tomail, CCmail, Bccmail, emailbody, Approval_sub);
                                 }
                                 else
                                 {
                                     Response.Message = "Please Add Email Template ";

                                 }
                                 if (objModel.status != 5)
                                 {
                                     if (Resultdeal.ClientEmail.ToLower() == Resultdeal.Contact.ToLower())
                                     {

                                         Tomail = string.Join(";", Resultdeal.ClientEmail);
                                         To_name = Resultdeal.ClientName;
                                     }
                                     else
                                     {
                                         To_name = Resultdeal.ClientName;
                                         Tomail = string.Join(",", new[] { Resultdeal.ClientEmail, Resultdeal.Contact }.Where(email => !string.IsNullOrWhiteSpace(email)));
                                     }
                                     emailModel.templateTitle = secemailtemplate;
                                     result = GetSingleTemplateDetails(emailModel);

                                     if (result != null)
                                     {
                                         var secemailbody = result.templateDescription
                                .Replace("{RequestedBy}", username)
                                .Replace("{Remark}", objModel.Remark ?? string.Empty)
                                .Replace("{Ticket_Number}", Convert.ToInt32(Resultdeal.DealID).ToString())
                                .Replace("{Requester_Name}", Resultdeal.ClientName ?? string.Empty)
                                .Replace("{first_Approver_Name}", Result1.ApprovalName ?? string.Empty)
                                .Replace("{sec_Approver_Name}", Result1.secApprovalName ?? string.Empty)
                                .Replace("{thrd_Approver_Name}", Result1.thrd_ApprovalName ?? string.Empty)

                                .Replace("{Request_Date}", Resultdeal.requestdate2 ?? string.Empty)
                                .Replace("{Project_Name}", Resultdeal.Projectname ?? string.Empty);
                                         SendEmail(Tomail, CCmail, Bccmail, secemailbody, Req_sub);

                                     }
                                     else
                                     {
                                         Response.Message = "Please Add Email Template ";
                                         return Response;
                                     }
                                 }

                             }
                             Response.Message = "Ticket Successfully " + Approver;
                             return Response;
                         }
                         else
                         {
                             Response.Message = Resultdeal.Projectname + error;
                             return Response;
                         }
                     }
                 }
                 else
                 {
                     Response.Message = "Already" + Approver;

                 }
             }
             catch (Exception ex)
             {
                 ExceptionLogging.LogException(ex);
                 Response.Status = false;
                 Response.Message = MessageHelper.ExceptionMessage;
             }
             finally
             {
                 con.Close();
                 con.Dispose();
             }

             return Response;
         }*/

        public void SendEmail(string Tomail, string CCmail, string Bccmail, string body, string Subject)
        {
            try
            {
                var fromEmail = new MailAddress("ITSupportuat@cylsys.com", "ITSupportuat");//ITSupport@cylsys.com
                string fromPassword = "Cylsys@2";  //Cylsys@2

                var smtp = new SmtpClient
                {
                    Host = "smtp.office365.com",
                    Port = 587,
                    EnableSsl = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(fromEmail.Address, fromPassword)
                };

                string emailBody = body;

                using (var message = new MailMessage())
                {
                    message.From = fromEmail;
                    message.Subject = "Re: " + Subject;
                    message.Body = emailBody;
                    message.IsBodyHtml = true;

                    if (!string.IsNullOrWhiteSpace(Tomail))
                    {
                        foreach (var to in Tomail.Split(new[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
                        {
                            message.To.Add(to.Trim());
                        }
                    }
                    if (!string.IsNullOrWhiteSpace(CCmail))
                    {
                        foreach (var cc in CCmail.Split(new[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
                        {
                            message.CC.Add(cc.Trim());
                        }
                    }
                    if (!string.IsNullOrWhiteSpace(Bccmail))
                    {
                        foreach (var bcc in Bccmail.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries))
                        {
                            message.Bcc.Add(bcc.Trim());
                        }
                    }
                    // message.Headers.Add("In-Reply-To", Subject);
                    // message.Headers.Add("References", Subject);

                    smtp.Send(message);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Email could not be sent.", ex);
            }
        }

        /* public GMailWorkFlowModel getmaildetails(string Projectname)
         {

             GMailWorkFlowModel DeaLData = new GMailWorkFlowModel();

             SqlConnection con = new SqlConnection(CommonHelper.GetConnectionString);

             try
             {
                 var CompanyID = UserManager.User.CompanyID;
                 var CompanyUserID = UserManager.User.UserID;

                 SqlCommand cmd = new SqlCommand("sproc_GetApprovalData_forsendingemail", con);
                 cmd.CommandType = CommandType.StoredProcedure;
                 cmd.Parameters.AddWithValue("@CompanyID", CompanyID);
                 cmd.Parameters.AddWithValue("@Projectname", Projectname);
                 *//* cmd.Parameters.AddWithValue("@CompanyUserID", CompanyUserID);
                  cmd.Parameters.AddWithValue("@FullAccess", fullAccess);
                  cmd.Parameters.AddWithValue("@DealID", DealID);*//*
                 con.Open();
                 SqlDataAdapter da = new SqlDataAdapter();
                 da.SelectCommand = cmd;
                 DataSet ds = new DataSet();
                 da.Fill(ds);

                 for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                 {

                     DeaLData.WorkFlowId = Convert.ToInt32(ds.Tables[0].Rows[i]["WorkFlowId"].ToString());
                     DeaLData.ProjectName = ds.Tables[0].Rows[i]["ProjectName"].ToString();
                     DeaLData.category = ds.Tables[0].Rows[i]["category"].ToString();
                     *//* DeaLData.secApprovalName = ds.Tables[0].Rows[i]["ClientID"] != DBNull.Value ? Convert.ToInt32(ds.Tables[0].Rows[i]["ClientID"].ToString()) : 0;
                      DeaLData.thrd_ApprovalName = ds.Tables[0].Rows[i]["ClientPOCID"] != DBNull.Value ? Convert.ToInt32(ds.Tables[0].Rows[i]["ClientPOCID"].ToString()) : 0;*//*
                     DeaLData.ApprovalName = ds.Tables[0].Rows[i]["ApprovalName"] != DBNull.Value ? ds.Tables[0].Rows[i]["ApprovalName"].ToString() : "";
                     DeaLData.secApprovalName = ds.Tables[0].Rows[i]["secApprovalName"] != DBNull.Value ? ds.Tables[0].Rows[i]["secApprovalName"].ToString() : "";
                     DeaLData.thrd_ApprovalName = ds.Tables[0].Rows[i]["thrd_ApprovalName"] != DBNull.Value ? ds.Tables[0].Rows[i]["thrd_ApprovalName"].ToString() : "";
                     DeaLData.ToEmail = ds.Tables[0].Rows[i]["ToEmail"] != DBNull.Value ? ds.Tables[0].Rows[i]["ToEmail"].ToString() : "";
                     DeaLData.secToEmail = ds.Tables[0].Rows[i]["secToEmail"] != DBNull.Value ? ds.Tables[0].Rows[i]["secToEmail"].ToString() : "";
                     DeaLData.thrd_ToEmail = ds.Tables[0].Rows[i]["thrd_ToEmail"] != DBNull.Value ? ds.Tables[0].Rows[i]["thrd_ToEmail"].ToString() : "";
                     DeaLData.MailCC = ds.Tables[0].Rows[i]["MailCC"] != DBNull.Value ? ds.Tables[0].Rows[i]["MailCC"].ToString() : "";

                     DeaLData.MailBCC = ds.Tables[0].Rows[i]["MailBCC"] != DBNull.Value ? ds.Tables[0].Rows[i]["MailBCC"].ToString() : "";

                 }

             }
             catch (Exception ex)
             {
                 ExceptionLogging.LogException(ex);

             }
             finally
             {
                 con.Close();
                 con.Dispose();
             }
             return DeaLData;
         }*/

        public DataTable ConvertArrayToDataTable(int[] array)
        {
            DataTable table = new DataTable();
            table.Columns.Add("DealID", typeof(int));

            foreach (int id in array)
            {
                table.Rows.Add(id);
            }

            return table;
        }

        public ResponseModel checkstatus()
        {
            SqlConnection con = new SqlConnection(CommonHelper.GetConnectionString);
            ResponseModel Response = new ResponseModel();
            try
            {
                Boolean emailExists;
                var CompanyID = UserManager.User.CompanyID;
                var CompanyUserID = UserManager.User.UserID;
                using (SqlCommand cmdCheckEmail = new SqlCommand("select count(*) from tblMCompanyUser where role in(select RoleID from tblMRole where RoleName='Approver' and CompanyID=@companyid) and CompanyUserID=@companyuserid and CompanyID=@companyid", con))
                {

                    con.Open();
                    cmdCheckEmail.Parameters.AddWithValue("@companyid", CompanyID);
                    cmdCheckEmail.Parameters.AddWithValue("@companyuserid", CompanyUserID);
                    emailExists = (int)cmdCheckEmail.ExecuteScalar() > 0;

                }
                if (emailExists)
                {
                    Response.Status = true;
                }

            }
            catch
            {

            }
            return Response;
        }
        public ResponseModel checksdatateamtatus()
        {
            SqlConnection con = new SqlConnection(CommonHelper.GetConnectionString);
            ResponseModel Response = new ResponseModel();
            try
            {
                Boolean emailExists;
                var CompanyID = UserManager.User.CompanyID;
                var CompanyUserID = UserManager.User.UserID;
                using (SqlCommand cmdCheckEmail = new SqlCommand("select count(*) from tblMCompanyUser where role in(select RoleID from tblMRole where RoleName='Database Team' and CompanyID=@companyid) and CompanyUserID=@companyuserid and CompanyID=@companyid", con))
                {

                    con.Open();
                    cmdCheckEmail.Parameters.AddWithValue("@companyid", CompanyID);
                    cmdCheckEmail.Parameters.AddWithValue("@companyuserid", CompanyUserID);
                    emailExists = (int)cmdCheckEmail.ExecuteScalar() > 0;

                }
                if (emailExists)
                {
                    Response.Status = true;
                }

            }
            catch
            {

            }
            return Response;
        }
        public ResponseModel checkformddisplay()
        {
            SqlConnection con = new SqlConnection(CommonHelper.GetConnectionString);
            ResponseModel Response = new ResponseModel();
            try
            {
                Boolean emailExists;
                var CompanyID = UserManager.User.CompanyID;
                var CompanyUserID = UserManager.User.UserID;
                using (SqlCommand cmdCheckEmail = new SqlCommand("select count(*) from tblsharedFlow where toemail in (select  emailid  from tblMCompanyUser where CompanyUserID=@companyuserid and CompanyID=@companyid and category='share data team')", con))
                {

                    con.Open();
                    cmdCheckEmail.Parameters.AddWithValue("@companyid", CompanyID);
                    cmdCheckEmail.Parameters.AddWithValue("@companyuserid", CompanyUserID);
                    emailExists = (int)cmdCheckEmail.ExecuteScalar() > 0;

                }
                if (emailExists)
                {
                    Response.Status = true;
                }

            }
            catch
            {

            }
            return Response;
        }

        public TemplateModel GetSingleTemplateDetails(TemplateModel objModel)
        {
            TemplateModel TemplateDetails = new TemplateModel();
            SqlConnection con = new SqlConnection(CommonHelper.GetConnectionString);
            try
            {
                var CompanyID = UserManager.User.CompanyID;
                SqlCommand cmd = new SqlCommand("sproc_GettblTemplateListforsentemail", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CompanyID", CompanyID);
                cmd.Parameters.AddWithValue("@templateTitle", objModel.templateTitle);
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                DataSet ds = new DataSet();
                da.Fill(ds);
                if (ds.Tables[0].Rows.Count == 0)
                {
                    TemplateDetails = null;
                }
                else
                {
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {

                        TemplateDetails.templateID = Convert.ToInt32(ds.Tables[0].Rows[i]["TemplateID"].ToString());
                        TemplateDetails.templateTitle = ds.Tables[0].Rows[i]["TemplateTitle"].ToString();
                        TemplateDetails.templateDescription = ds.Tables[0].Rows[i]["TemplateDescription"].ToString();
                        TemplateDetails.templatePublish = Convert.ToBoolean(ds.Tables[0].Rows[i]["TemplatePublish"].ToString());
                        TemplateDetails.templatePublishDate = Convert.ToDateTime(ds.Tables[0].Rows[i]["TemplatePublishDate"].ToString());
                        TemplateDetails.templateLastModified = Convert.ToDateTime(ds.Tables[0].Rows[i]["TemplateLastModified"].ToString());
                        TemplateDetails.ProjectName = ds.Tables[0].Rows[i]["projectName"].ToString();

                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                TemplateDetails = null;
            }
            finally
            {
                con.Close();
                con.Dispose();
            }
            return TemplateDetails;
        }
        public List<categorymodel> getCategory(int categoryID)
        {
            List<categorymodel> category = new List<categorymodel>();
            SqlConnection con = new SqlConnection(CommonHelper.GetConnectionString);
            try
            {
                //var CompanyUserID = UserManager.User.UserID;
                //var CompanyID = UserManager.User.CompanyID;
                SqlCommand cmd = new SqlCommand("get_subcategory_by_categoryid", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CategoryID", categoryID);

                con.Open();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                DataSet ds = new DataSet();
                da.Fill(ds);
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    categorymodel cat = new categorymodel();
                    cat.SubCategoryID = Convert.ToInt32(ds.Tables[0].Rows[i]["SubCategoryID"].ToString());

                    cat.SubCategoryName = ds.Tables[0].Rows[i]["SubCategoryName"] != DBNull.Value ? ds.Tables[0].Rows[i]["SubCategoryName"].ToString() : "";
                    category.Add(cat);
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                category = null;
            }
            finally
            {
                con.Close();
                con.Dispose();
            }
            return category;
        }


        public List<TicketstatusModel> GetStstus(RequestModel objModel)
        {

            List<TicketstatusModel> ClientData = new List<TicketstatusModel>();
            SqlConnection con = new SqlConnection(CommonHelper.GetConnectionString);
            try
            {


                SqlCommand cmd = new SqlCommand("GetAllTicketStatus", con);

                con.Open();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                DataSet ds = new DataSet();
                da.Fill(ds);

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    TicketstatusModel client = new TicketstatusModel();
                    client.Id = Convert.ToInt32(ds.Tables[0].Rows[i]["Id"].ToString());

                    client.TicketStatus = ds.Tables[0].Rows[i]["TicketStatus"].ToString();

                    ClientData.Add(client);
                }

            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                ClientData = new List<TicketstatusModel>();
            }
            finally
            {
                con.Close();
                con.Dispose();
            }
            return ClientData;
        }
        #region

        public List<ProjectModel> Getproject()
        {

            List<ProjectModel> ClientData = new List<ProjectModel>();
            SqlConnection con = new SqlConnection(CommonHelper.GetConnectionString);
            try
            {


                SqlCommand cmd = new SqlCommand("GetAllproject", con);

                con.Open();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                DataSet ds = new DataSet();
                da.Fill(ds);

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    ProjectModel client = new ProjectModel();
                    client.id = Convert.ToInt32(ds.Tables[0].Rows[i]["Id"].ToString());

                    client.project_name = ds.Tables[0].Rows[i]["project_name"].ToString();

                    ClientData.Add(client);
                }

            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                ClientData = new List<ProjectModel>();
            }
            finally
            {
                con.Close();
                con.Dispose();
            }
            return ClientData;
        }

        public List<designermodel> Getdesigner(RequestModel objModel)
        {

            List<designermodel> ClientData = new List<designermodel>();
            SqlConnection con = new SqlConnection(CommonHelper.GetConnectionStringticket);
            try
            {


                SqlCommand cmd = new SqlCommand("Getdesigner", con);

                con.Open();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                DataSet ds = new DataSet();
                da.Fill(ds);

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    designermodel client = new designermodel();
                    client.role = Convert.ToInt32(ds.Tables[0].Rows[i]["role"].ToString());

                    client.Designer_name = ds.Tables[0].Rows[i]["Designer_name"].ToString();
                    client.Designer_email = ds.Tables[0].Rows[i]["EmailID"].ToString();



                    ClientData.Add(client);
                }

            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                ClientData = new List<designermodel>();
            }
            finally
            {
                con.Close();
                con.Dispose();
            }
            return ClientData;
        }






        //meeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeee
        public TicketlDataModel GetSingleDealDataRating(int requestid)
        {
            TicketlDataModel model = new TicketlDataModel();

            using (SqlConnection con = new SqlConnection(CommonHelper.GetConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_CalculateTicketRatings", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@RequestID", requestid);

                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            model.Requestid = Convert.ToInt32(reader["RequestID"]);
                            model.RequesterName = reader["Marketing_Person"].ToString();
                            model.MBPRating = reader["MBP_Rating"] != DBNull.Value ? Convert.ToInt32(reader["MBP_Rating"]) : 0;
                            model.DesignHead = reader["Design_Head"].ToString();
                            model.DHRating = reader["DH_Rating"] != DBNull.Value ? Convert.ToInt32(reader["DH_Rating"]) : 0;
                            model.Designer_name = reader["Designer"].ToString();
                            model.Designer_Email = reader["Designer_Email"].ToString();
                            model.DesignerRating = reader["Designer_Rating"] != DBNull.Value ? Convert.ToInt32(reader["Designer_Rating"]) : 0;
                            model.CurrentStatus = Convert.ToInt32(reader["Current_Status"]);
                            model.StatusName = reader["Status_Name"].ToString();
                            model.CompletionLevel = reader["Completion_Level"] != DBNull.Value ? Convert.ToInt32(reader["Completion_Level"]) : 0;
                            model.CorrectionsCount = reader["Corrections_Count"].ToString();
                            model.EscalationOccurred = reader["Escalation_Occurred"].ToString();
                            model.EscalationOwner = reader["Escalation_Owner"].ToString();
                            model.CreatedDate = reader["Created_Date"].ToString();
                            model.DeadlineDate = reader["Deadline_Date"].ToString();
                            model.CompletedDate = reader["Completed_Date"].ToString();
                        }
                    }
                }
            }

            return model;
        }



        public TemplateModel GetSingleTemplateDetail(string templateTitle)
        {
            TemplateModel TemplateDetails = new TemplateModel();
            SqlConnection con = new SqlConnection(CommonHelper.GetConnectionStringticket);
            try
            {
                var CompanyID = UserManager.User.CompanyID;
                SqlCommand cmd = new SqlCommand("sproc_GettblTemplateListforsentemail", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CompanyID", CompanyID);
                cmd.Parameters.AddWithValue("@templateTitle", templateTitle);
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                DataSet ds = new DataSet();
                da.Fill(ds);
                if (ds.Tables[0].Rows.Count == 0)
                {
                    TemplateDetails = null;
                }
                else
                {
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {

                        TemplateDetails.templateID = Convert.ToInt32(ds.Tables[0].Rows[i]["TemplateID"].ToString());
                        TemplateDetails.templateTitle = ds.Tables[0].Rows[i]["TemplateTitle"].ToString();
                        TemplateDetails.templateDescription = ds.Tables[0].Rows[i]["TemplateDescription"].ToString();
                        TemplateDetails.templatePublish = Convert.ToBoolean(ds.Tables[0].Rows[i]["TemplatePublish"].ToString());
                        TemplateDetails.templatePublishDate = Convert.ToDateTime(ds.Tables[0].Rows[i]["TemplatePublishDate"].ToString());
                        TemplateDetails.templateLastModified = Convert.ToDateTime(ds.Tables[0].Rows[i]["TemplateLastModified"].ToString());
                        TemplateDetails.ProjectName = ds.Tables[0].Rows[i]["projectName"].ToString();

                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                TemplateDetails = null;
            }
            finally
            {
                con.Close();
                con.Dispose();
            }
            return TemplateDetails;
        }







    }
}


#endregion;







/*public ResponseModel Moreinformation(TicketlDataModel objModel)
{
    bool emailExists;
    var Approver = "";
    var Allemail = "";
    var Tomail = "";
    var CCmail = "";
    var name = "";
    var Toname = "";
    ResponseModel Response = new ResponseModel();
    TemplateModel emailModel = new TemplateModel();
    SqlConnection con = new SqlConnection(CommonHelper.GetConnectionString);
    try
    {
        Idalticket objDAlticket = new DAlticket();
        var Resultdeal = objDAlticket.GetSingleDealData(objModel.DealID);
        var Result1 = getmaildetails(Resultdeal.Projectname);

        var CurrentUtcDate = CommonHelper.GetDate;
        var CompanyUserID = UserManager.User.UserID;
        var CompanyID = UserManager.User.CompanyID;
        var useremail = UserManager.User.EmailID;
        var UserName = UserManager.User.UserName;

        if (Resultdeal.status == 1)
        {

            Tomail = Resultdeal.Contact;

            CCmail = string.Join(",", new[] { Resultdeal.ClientEmail, Result1.MailCC }.Where(email => !string.IsNullOrWhiteSpace(email)));
            emailModel.templateTitle = "Information Requests";
            name = Result1.ApprovalName;
            Allemail = Result1.ToEmail;
            Toname = Resultdeal.ClientName;
        }
        else if (Resultdeal.status == 2)
        {
            Tomail = Resultdeal.Contact;

            CCmail = string.Join(",", new[] { Resultdeal.ClientEmail, Result1.MailCC }.Where(email => !string.IsNullOrWhiteSpace(email)));
            emailModel.templateTitle = "Information Requests";
            name = Result1.secApprovalName;
            Allemail = Result1.secToEmail;
            Toname = Resultdeal.ClientName;
        }
        else if (Resultdeal.status == 3)
        {
            Tomail = Resultdeal.Contact;

            CCmail = string.Join(",", new[] { Resultdeal.ClientEmail, Result1.MailCC }.Where(email => !string.IsNullOrWhiteSpace(email)));
            emailModel.templateTitle = "Information Requests";
            name = Result1.thrd_ApprovalName;
            Allemail = Result1.thrd_ToEmail;
            Toname = Resultdeal.ClientName;
        }
        else if (Resultdeal.status == 14)
        {
            Tomail = Resultdeal.Contact;
            //CCmail = string.Join(",", Result1.secToEmail, Result1.thrd_ToEmail, Result1.ToEmail, Resultdeal.ClientEmail, Result1.MailCC);
            CCmail = string.Join(",", new[] { Resultdeal.ClientEmail, Result1.MailCC }.Where(email => !string.IsNullOrWhiteSpace(email)));
            emailModel.templateTitle = "Information Requests";
            name = UserName;
            Allemail = useremail;
            Toname = Resultdeal.ClientName;
        }


        var Bccmail = Result1.MailBCC;
        using (SqlCommand cmdCheckEmail = new SqlCommand("GetWorkFlowCount", con))
        {
            cmdCheckEmail.CommandType = CommandType.StoredProcedure;
            con.Open();
            cmdCheckEmail.Parameters.AddWithValue("@projectname", Resultdeal.Projectname);
            cmdCheckEmail.Parameters.AddWithValue("@companyuserid", CompanyUserID);
            cmdCheckEmail.Parameters.AddWithValue("@Allemail", Allemail);
            cmdCheckEmail.Parameters.AddWithValue("@companyid", CompanyID);
            emailExists = (int)cmdCheckEmail.ExecuteScalar() > 0;
        }
        if (emailExists)
        {
            var result = GetSingleTemplateDetails(emailModel);
            if (result != null)
            {
                // var emailbody = result.templateDescription.Replace("{RequestedBy}", UserName).Replace("{Remark}", objModel.Remark).Replace("{Ticket_Number}", (Convert.ToInt32(objModel.DealID).ToString()).Replace("{Requester_Name}", Toname).Replace("{Request_Date}", objModel.requestdate2).Replace("{Project_Name}", objModel.Projectname));
                var emailbody = result.templateDescription
                  .Replace("{RequestedBy}", UserName)
                  .Replace("{Remark}", objModel.Remark ?? string.Empty)
                  .Replace("{Ticket_Number}", Convert.ToInt32(Resultdeal.DealID).ToString())
                  .Replace("{Requester_Name}", Resultdeal.ClientName ?? string.Empty)
                  .Replace("{first_Approver_Name}", Result1.ApprovalName ?? string.Empty)
                  .Replace("{sec_Approver_Name, }", Result1.secApprovalName ?? string.Empty)
                  .Replace("{thrd_Approver_Name,}", Result1.thrd_ApprovalName ?? string.Empty)

                  .Replace("{Request_Date}", Resultdeal.requestdate2 ?? string.Empty)
                  .Replace("{Project_Name}", Resultdeal.Projectname ?? string.Empty);
                SendEmail(Tomail, CCmail, Bccmail, emailbody, "Need more information of Data Sharing Request for " + " " + Resultdeal.Projectname);
            }
            else
            {
                Response.Message = "Please Add Email Template ";
                return Response;
            }

            Response.Message = "Request Sent Successfully " + Approver;
            Response.Status = true;
            return Response;
        }
        else
        {
            Response.Message = "No access to sent Request: " + Resultdeal.Projectname;
            Response.Status = true;
            return Response;

        }

    }
    catch (Exception ex)
    {
        ExceptionLogging.LogException(ex);
        Response.Status = false;
        Response.Message = MessageHelper.ExceptionMessage;
    }
    finally
    {
        con.Close();
        con.Dispose();
    }

    return Response;
}*/
/*public ResponseModel Ticketcloseing(TicketlDataModel objModel)
{
    bool emailExists;
    var Approver = "";
    var Allemail = "";
    var datteammail = "";
    var Tomail = "";
    var Toname = "";
    ResponseModel Response = new ResponseModel();
    TemplateModel emailModel = new TemplateModel();
    SqlConnection con = new SqlConnection(CommonHelper.GetConnectionString);
    try
    {
        Idalticket objDAlticket = new DAlticket();
        var Resultdeal = objDAlticket.GetSingleDealData(objModel.DealID);
        var Result1 = getmaildetails(Resultdeal.Projectname);

        var CurrentUtcDate = CommonHelper.GetDate;
        var CompanyUserID = UserManager.User.UserID;
        var CompanyID = UserManager.User.CompanyID;
        var username = UserManager.User.UserName;

        if (!(objModel.status == 12 && Resultdeal.status == 12))
        {
            objModel.IsApproved = true;
            Approver = "closed";
            objModel.status = 12;
            emailModel.templateTitle = "Close";
            Allemail = Result1.thrd_ToEmail;

            using (SqlCommand cmdCheckEmail = new SqlCommand("GetWorkFlowCount", con))
            {
                cmdCheckEmail.CommandType = CommandType.StoredProcedure;
                con.Open();
                cmdCheckEmail.Parameters.AddWithValue("@projectname", Resultdeal.Projectname);
                cmdCheckEmail.Parameters.AddWithValue("@companyuserid", CompanyUserID);
                cmdCheckEmail.Parameters.AddWithValue("@Allemail", Allemail);
                cmdCheckEmail.Parameters.AddWithValue("@companyid", CompanyID);
                emailExists = (int)cmdCheckEmail.ExecuteScalar() > 0;
                using (SqlCommand datateam = new SqlCommand("select ToEmail from tblsharedFlow where CompanyId=@companyuserid and category ='Database Team'", con))
                {
                    datateam.Parameters.AddWithValue("@companyuserid", CompanyID);

                    object result = datateam.ExecuteScalar();
                    if (result != null)
                    {
                        datteammail = result.ToString();
                    }
                }

                if (!emailExists && (Resultdeal.status == 4 || Resultdeal.status == 15) && Resultdeal.status != 14)
                {
                    SqlCommand cmd = new SqlCommand("sp_closeTicketData", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    *//* ;*//*
                    cmd.Parameters.AddWithValue("@UserID", CompanyUserID);
                    cmd.Parameters.AddWithValue("@CreatedDate", CurrentUtcDate);
                    cmd.Parameters.AddWithValue("@CompanyID", CompanyID);

                    cmd.Parameters.AddWithValue("@IsApproved", objModel.IsApproved);
                    cmd.Parameters.AddWithValue("@status", objModel.status);
                    cmd.Parameters.AddWithValue("@dealid", objModel.DealID);


                    cmd.ExecuteNonQuery();
                    Response.Status = true;

                    if (Response.Status)
                    {
                        if (Resultdeal.ClientEmail.ToLower() == Resultdeal.Contact.ToLower())
                        {
                            Tomail = string.Join(",", new[] { Resultdeal.ClientEmail }.Where(email => !string.IsNullOrWhiteSpace(email)));
                            Toname = Resultdeal.ClientName;
                        }
                        else
                        {
                            Tomail = string.Join(",", new[] { Resultdeal.ClientEmail, Resultdeal.Contact }.Where(email => !string.IsNullOrWhiteSpace(email)));
                            Toname = Resultdeal.ClientName;
                        }

                        var CCmail = string.Join(",", new[] { Result1.MailCC }.Where(email => !string.IsNullOrWhiteSpace(email)));
                        var Bccmail = Result1.MailBCC;

                        var result = GetSingleTemplateDetails(emailModel);
                        if (result != null)
                        {
                            // var emailbody = result.templateDescription.Replace("{RequestedBy}", username).Replace("{Remark}", objModel.Remark).Replace("{Ticket_Number}", (Convert.ToInt32(objModel.DealID).ToString()).Replace("{Requester_Name}", Toname).Replace("{Request_Date}", objModel.requestdate2).Replace("{Project_Name}", objModel.Projectname));
                            var emailbody = result.templateDescription
                              .Replace("{RequestedBy}", username)
                              .Replace("{Remark}", objModel.Remark ?? string.Empty)
                              .Replace("{Ticket_Number}", Convert.ToInt32(Resultdeal.DealID).ToString())
                              .Replace("{Requester_Name}", Resultdeal.ClientName ?? string.Empty)
                              .Replace("{first_Approver_Name}", Result1.ApprovalName ?? string.Empty)
                              .Replace("{sec_Approver_Name}", Result1.secApprovalName ?? string.Empty)
                              .Replace("{thrd_Approver_Name}", Result1.thrd_ApprovalName ?? string.Empty)

                              .Replace("{Request_Date}", Resultdeal.requestdate2 ?? string.Empty)
                              .Replace("{Project_Name}", Resultdeal.Projectname ?? string.Empty);
                            SendEmail(Tomail, CCmail, Bccmail, emailbody + objModel.Remark, "Ticket Closure: Data Sharing Request Completed");
                        }
                        else
                        {
                            Response.Message = "Please Add Email Template ";
                            return Response;
                        }
                    }
                    Response.Message = "Ticket Successfully " + Approver;
                    return Response;
                }
                else
                {
                    Response.Message = "No access to close this ticket final approval for: " + Resultdeal.Projectname;
                    return Response;
                }
            }

        }
        else
        {
            Response.Message = "Ticket Already closed";

        }



    }
    catch (Exception ex)
    {
        ExceptionLogging.LogException(ex);
        Response.Status = false;
        Response.Message = MessageHelper.ExceptionMessage;
    }
    finally
    {
        con.Close();
        con.Dispose();
    }

    return Response;
}
public ResponseModel specialrequest(TicketlDataModel objModel)
{
    bool emailExists;
    var Approver = "";
    var Allemail = "";
    var datteammail = "";
    var CCmail = "";
    ResponseModel Response = new ResponseModel();
    TemplateModel emailModel = new TemplateModel();
    SqlConnection con = new SqlConnection(CommonHelper.GetConnectionString);
    try
    {
        Idalticket objDAlticket = new DAlticket();
        var Resultdeal = objDAlticket.GetSingleDealData(objModel.DealID);
        var Result1 = getmaildetails(Resultdeal.Projectname);

        var CurrentUtcDate = CommonHelper.GetDate;
        var CompanyUserID = UserManager.User.UserID;
        var CompanyID = UserManager.User.CompanyID;
        var username = UserManager.User.UserName;
        if (!(objModel.status == 14 && Resultdeal.status == 14))
        {
            objModel.IsApproved = true;
            Approver = "closed";
            objModel.status = 14;
            emailModel.templateTitle = "Pending for Md Approval";
            // Allemail = Result1.thrd_ToEmail;

            using (SqlCommand cmdCheckEmail = new SqlCommand("GetWorkFlowCount", con))
            {
                cmdCheckEmail.CommandType = CommandType.StoredProcedure;
                con.Open();
                cmdCheckEmail.Parameters.AddWithValue("@projectname", Resultdeal.Projectname);
                cmdCheckEmail.Parameters.AddWithValue("@companyuserid", CompanyUserID);
                cmdCheckEmail.Parameters.AddWithValue("@Allemail", Allemail);
                cmdCheckEmail.Parameters.AddWithValue("@companyid", CompanyID);
                emailExists = (int)cmdCheckEmail.ExecuteScalar() > 0;
            }
            using (SqlCommand datateam = new SqlCommand("select ToEmail from tblsharedFlow where CompanyId=@companyuserid and category ='Database Team'", con))
            {
                datateam.Parameters.AddWithValue("@companyuserid", CompanyID);

                object result = datateam.ExecuteScalar();
                if (result != null)
                {
                    datteammail = result.ToString();
                }
            }

            if (!(emailExists && Resultdeal.status == 12))
            {
                SqlCommand cmd = new SqlCommand("sp_specialRequestTicketData", con);
                cmd.CommandType = CommandType.StoredProcedure;

                *//* ;*//*
                cmd.Parameters.AddWithValue("@UserID", CompanyUserID);
                cmd.Parameters.AddWithValue("@CreatedDate", CurrentUtcDate);
                cmd.Parameters.AddWithValue("@CompanyID", CompanyID);
                cmd.Parameters.AddWithValue("@sharedemail", objModel.sharedemail);
                cmd.Parameters.AddWithValue("@isshared", objModel.isshared);
                cmd.Parameters.AddWithValue("@IsApproved", objModel.IsApproved);
                cmd.Parameters.AddWithValue("@status", objModel.status);
                cmd.Parameters.AddWithValue("@dealid", objModel.DealID);


                cmd.ExecuteNonQuery();
                Response.Status = true;
                var Resultdeal2 = objDAlticket.GetSingleDealData(objModel.DealID);
                if (Response.Status)
                {
                    if (Resultdeal.ClientEmail == Resultdeal.Contact)
                    {
                        CCmail = string.Join(",", new[] { Resultdeal.ClientEmail, Result1.MailCC }.Where(email => !string.IsNullOrWhiteSpace(email)));
                    }
                    else
                    {
                        CCmail = string.Join(",", new[] { Resultdeal.ClientEmail, Resultdeal.Contact, Result1.MailCC }.Where(email => !string.IsNullOrWhiteSpace(email)));

                    }
                    var Tomail = string.Join(";", Resultdeal2.sharedtomail);

                    CCmail = string.Join(",", new[] { Resultdeal.ClientEmail, Result1.MailCC }.Where(email => !string.IsNullOrWhiteSpace(email)));
                    var Bccmail = Result1.MailBCC;

                    var result = GetSingleTemplateDetails(emailModel);
                    if (result != null)
                    {

                        // var emailbody = result.templateDescription.Replace("{RequestedBy}", usernaame).Replace("{Remark}", objModel.Remark);
                        var emailbody = result.templateDescription
                             .Replace("{RequestedBy}", username)
                             .Replace("{Remark}", objModel.Remark ?? string.Empty)
                             .Replace("{Ticket_Number}", Convert.ToInt32(Resultdeal.DealID).ToString())
                             .Replace("{Requester_Name}", Resultdeal.ClientName ?? string.Empty)
                             .Replace("{first_Approver_Name}", Result1.ApprovalName ?? string.Empty)
                             .Replace("{sec_Approver_Name}", Result1.secApprovalName ?? string.Empty)
                             .Replace("{thrd_Approver_Name}", Result1.thrd_ApprovalName ?? string.Empty)

                             .Replace("{Request_Date}", Resultdeal.requestdate2 ?? string.Empty)
                             .Replace("{Project_Name}", Resultdeal.Projectname ?? string.Empty);
                        SendEmail(Tomail, CCmail, Bccmail, emailbody, "Request for Special Approval: Data Sharing Request for" + " " + Resultdeal.Projectname);
                    }
                    else
                    {
                        Response.Message = "Please Add Email Template ";
                        return Response;
                    }
                }
                Response.Message = " Successfully share Request to MD " + Approver;
                return Response;
            }
            else
            {
                Response.Message = "No access to share Request to MD: " + Resultdeal.Projectname;
                return Response;
            }
        }

        else
        {
            Response.Message = "Already share Request to MD";

        }



    }
    catch (Exception ex)
    {
        ExceptionLogging.LogException(ex);
        Response.Status = false;
        Response.Message = MessageHelper.ExceptionMessage;
    }
    finally
    {
        con.Close();
        con.Dispose();
    }

    return Response;
}
*/