using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using DesignTicketing_system.CustomHelper;
using DesignTicketing_system.Models.Meeting;
using DesignTicketing_system.DataAccessLayer.IDAL.Meeting;
using System.Linq;
using DesignTicketing_system.Models;
using DesignTicketing_system.DataAccessLayer.DAL.Sendemail;

namespace DesignTicketing_system.DataAccessLayer.DAL.Meeting
{
    public class DALMeeting : IDALMetting
    {




        //public MeetingModel GetMeetingById (int RequesterId)

        //{
        //    MeetingModel meeting = null;

        //    var participants = new List<Participants>();

        //    try
        //    {
        //        using (SqlConnection con = new SqlConnection(CommonHelper.GetConnectionStringticket))
        //        {
        //            con.Open();

        //            using (SqlCommand cmd = new SqlCommand("sproc_GetMeetingByTicketId", con))
        //            {
        //                cmd.CommandType = CommandType.StoredProcedure;
        //                cmd.Parameters.AddWithValue("@TicketId", RequesterId);

        //                SqlDataAdapter da = new SqlDataAdapter(cmd);
        //                DataSet ds = new DataSet();
        //                da.Fill(ds);

        //                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
        //                {
        //                    meeting = new MeetingModel();

        //                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
        //                    {
        //                        DataRow row = ds.Tables[0].Rows[i];

        //                        if (i == 0)
        //                        {
        //                            meeting.MeetingId = Convert.ToInt32(row["MeetingId"]);
        //                            meeting.RequesterName = row["RequesterName"]?.ToString();
        //                            meeting.MeetingTitle = row["MeetingTitle"]?.ToString();
        //                            meeting.MeetingPurpose = row["MeetingPurpose"]?.ToString();
        //                            meeting.ClientName = row["ClientName"]?.ToString();
        //                            meeting.MeetingDateTime = Convert.ToDateTime(row["MeetingDateTime"]);
        //                            meeting.projectid = row["ProjectId"] == DBNull.Value ? 0 : Convert.ToInt32(row["ProjectId"]);
        //                            meeting.MeetingMode = row["MeetingMode"]?.ToString();
        //                            meeting.MeetingUrl = row["MeetingUrl"]?.ToString();
        //                            meeting.MeetingPlatform = row["MeetingPlatform"]?.ToString();
        //                            meeting.MeetingLocation = row["Location"]?.ToString();
        //                            //meeting.Agenda = row["Agenda"]?.ToString();
        //                            //meeting.AgendaContent = row["AgendaContent"]?.ToString();
        //                            meeting.TicketId = row["TicketId"] == DBNull.Value ? (int?)null : Convert.ToInt32(row["TicketId"]);
        //                        }

        //                        if (row["Name"] != DBNull.Value)
        //                        {
        //                            participants.Add(new Participants
        //                            {
        //                                MeetingId = meeting.MeetingId,
        //                                Names = new List<string> { row["Name"].ToString() },
        //                                Emails = new List<string> { row["Email"]?.ToString() },
        //                                PhoneNumbers = new List<string> { row["PhoneNumber"]?.ToString() }
        //                            });
        //                        }
        //                    }

        //                    if (meeting != null)
        //                    {
        //                        meeting.Participants = new Participants
        //                        {
        //                            MeetingId = meeting.MeetingId,
        //                            Names = participants.SelectMany(p => p.Names).ToList(),
        //                            Emails = participants.SelectMany(p => p.Emails).ToList(),
        //                            PhoneNumbers = participants.SelectMany(p => p.PhoneNumbers).ToList()
        //                        };
        //                    }
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ExceptionLogging.LogException(ex);
        //    }

        //    return meeting;
        //}



        public List<MeetingModel> GetMeetingById (int RequesterId)
        {
            var meetings = new List<MeetingModel>();

            try
            {
                using (SqlConnection con = new SqlConnection(CommonHelper.GetConnectionStringticket))
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand("sproc_GetMeetingByTicketId", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@TicketId", RequesterId);

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataSet ds = new DataSet();
                        da.Fill(ds);

                        if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                        {
                            foreach (DataRow row in ds.Tables[0].Rows)
                            {
                                var meeting = new MeetingModel
                                {
                                    MeetingId = Convert.ToInt32(row["MeetingId"]),
                                    RequesterName = row["RequesterName"]?.ToString(),
                                    //RequesterID = Convert.ToInt32(row["RequesterId"]) ,// row me column hona chahiye

                                    MeetingTitle = row["MeetingTitle"]?.ToString(),
                                    MeetingPurpose = row["MeetingPurpose"]?.ToString(),
                                    ClientName = row["ClientName"]?.ToString(),
                                    MeetingDateTime = Convert.ToDateTime(row["MeetingDateTime"]),
                                    projectid = row["ProjectId"] == DBNull.Value ? 0 : Convert.ToInt32(row["ProjectId"]),
                                    MeetingMode = row["MeetingMode"]?.ToString(),
                                    MeetingUrl = row["MeetingUrl"]?.ToString(),
                                    MeetingPlatform = row["MeetingPlatform"]?.ToString(),
                                    MeetingLocation = row["Location"]?.ToString(),
                                    TicketId = row["TicketId"] == DBNull.Value ? (int?)null : Convert.ToInt32(row["TicketId"])
                                };

                                // Add participant details if available
                                if (row["Name"] != DBNull.Value)
                                {
                                    meeting.Participants = new Participants
                                    {
                                        MeetingId = meeting.MeetingId,
                                        Names = new List<string> { row["Name"].ToString() },
                                        Emails = new List<string> { row["Email"]?.ToString() ?? string.Empty },
                                        PhoneNumbers = new List<string> { row["PhoneNumber"]?.ToString() ?? string.Empty }
                                    };
                                }

                                meetings.Add(meeting);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
            }

            return meetings;
        }






        public ResponseModel AddMeeting(MeetingModel objModel)
        {
            ResponseModel response = new ResponseModel();
            var currentUtcDate = CommonHelper.GetDate;
            var companyUserID = UserManager.User.UserID;
            var companyID = UserManager.User.CompanyID;
            //var usermail = UserManager.User.EmailID;

            try
            {
                using (SqlConnection con = new SqlConnection(CommonHelper.GetConnectionStringticket))
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand("sproc_InsertMeeting", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@ProjectId", (object)objModel.projectid ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@MeetingMode", (object)objModel.MeetingMode ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@RequesterName", (object)objModel.RequesterName ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@MeetingUrl", (object)objModel.MeetingUrl ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@MeetingPlatform", (object)objModel.MeetingPlatform ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@MeetingTitle", (object)objModel.MeetingTitle ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@MeetingPurpose", (object)objModel.MeetingPurpose ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@MeetingDateTime", (object)objModel.MeetingDateTime ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@ClientName", (object)objModel.ClientName ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Location", (object)objModel.MeetingLocation ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@TicketId", (object)objModel.TicketId ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@CompanyID", companyID);
                        cmd.Parameters.AddWithValue("@CreatedBy", companyUserID);
                        cmd.Parameters.AddWithValue("@CreatedDate", currentUtcDate);


                        // Prepare DataTable for participants
                        DataTable dtParticipants = new DataTable();
                        dtParticipants.Columns.Add("Name", typeof(string));
                        dtParticipants.Columns.Add("Email", typeof(string));
                        dtParticipants.Columns.Add("PhoneNumber", typeof(string));

                        if (objModel.Participants != null && objModel.Participants.Names != null)
                        {
                            for (int i = 0; i < objModel.Participants.Names.Count; i++)
                            {
                                dtParticipants.Rows.Add(
                                    objModel.Participants.Names[i],
                                    objModel.Participants.Emails[i],
                                    objModel.Participants.PhoneNumbers[i]
                                );
                            }
                        }

                        SqlParameter participantParam = cmd.Parameters.AddWithValue("@Participants", dtParticipants);
                        participantParam.SqlDbType = SqlDbType.Structured;
                        participantParam.TypeName = "MeetingParticipantType";

                        SqlParameter outParam = new SqlParameter("@MeetingId", SqlDbType.Int);
                        outParam.Direction = ParameterDirection.Output;
                        cmd.Parameters.Add(outParam);

                        cmd.ExecuteNonQuery();

                        int meetingId = (int)cmd.Parameters["@MeetingId"].Value;

                        if (meetingId > 0)
                        {
                            // Send Email after meeting is successfully added
                            string toEmails = UserManager.User.EmailID;  // Your "To" email address
                            string ccEmails = string.Join(";", objModel.Participants.Emails); 
                            string subject = "Meeting Confirmation: " + objModel.MeetingTitle;
                            string body = objModel.Agenda;  

                           
                            var emailSender = new Commonemail();   
                            emailSender.SendEmail(
                                toEmails,                  
                                ccEmails,                  
                                "",                        
                                body,                      
                                subject                    
                            );

                            response.Status = true;
                            response.Message = "Meeting added successfully and email sent.";
                        }
                        else
                        {
                            response.Status = false;
                            response.Message = "Error while adding meeting.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                response.Status = false;
                response.Message = MessageHelper.ExceptionMessage;
            }

            return response;
        }







        //public ResponseModel DeleteMeeting(int meetingId)
        //{
        //    ResponseModel response = new ResponseModel();

        //    try
        //    {
        //        using (SqlConnection con = new SqlConnection(CommonHelper.GetConnectionStringticket))

        //        {
        //            con.Open();
        //            using (SqlTransaction transaction = con.BeginTransaction())
        //            {
        //                try
        //                {
        //                    using (SqlCommand cmd = new SqlCommand("sproc_DeleteMeeting", con, transaction))
        //                    {
        //                        cmd.CommandType = CommandType.StoredProcedure;
        //                        cmd.Parameters.AddWithValue("@MeetingId", meetingId);

        //                        cmd.ExecuteNonQuery();
        //                    }

        //                    transaction.Commit();
        //                    response.Status = true;

        //                    response.Message = "Meeting deleted successfully.";
        //                }
        //                catch (Exception ex)
        //                {
        //                    transaction.Rollback();
        //                    ExceptionLogging.LogException(ex);
        //                    response.Status = false;
        //                    response.Message = MessageHelper.ExceptionMessage;
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ExceptionLogging.LogException(ex);
        //        response.Status = false;
        //        response.Message = MessageHelper.ExceptionMessage;
        //    }

        //    return response;
        //}




        public ResponseModel DeleteMeeting(int meetingId)
        {
            ResponseModel response = new ResponseModel();

            try
            {
                using (SqlConnection con = new SqlConnection(CommonHelper.GetConnectionStringticket))
                {
                    con.Open();
                    using (SqlTransaction transaction = con.BeginTransaction())
                    {
                        try
                        {
                            // Step 1: Get Meeting Info + Participants before delete
                            string meetingTitle = "", meetingDateTime = "", meetingUrl = "";
                            List<string> participantEmails = new List<string>();

                            using (SqlCommand getMeetingCmd = new SqlCommand("sproc_GetMeetingDetailsForEmail", con, transaction))
                            {
                                getMeetingCmd.CommandType = CommandType.StoredProcedure;
                                getMeetingCmd.Parameters.AddWithValue("@MeetingId", meetingId);

                                using (SqlDataReader reader = getMeetingCmd.ExecuteReader())
                                {
                                    if (reader.Read())
                                    {
                                        meetingTitle = reader["MeetingTitle"]?.ToString();
                                        meetingDateTime = reader["MeetingDateTime"]?.ToString();
                                        meetingUrl = reader["MeetingUrl"]?.ToString();
                                    }

                                    if (reader.NextResult())
                                    {
                                        while (reader.Read())
                                        {
                                            participantEmails.Add(reader["Email"]?.ToString());
                                        }
                                    }
                                }
                            }

                            // Step 2: Disable MeetingUrl (optional but recommended)
                            using (SqlCommand disableUrlCmd = new SqlCommand("UPDATE  tbl_Meetings SET MeetingUrl = NULL WHERE MeetingId = @MeetingId", con, transaction))
                            {
                                disableUrlCmd.Parameters.AddWithValue("@MeetingId", meetingId);
                                disableUrlCmd.ExecuteNonQuery();
                            }

                            // Step 3: Delete the Meeting
                            using (SqlCommand cmd = new SqlCommand("sproc_DeleteMeeting", con, transaction))
                            {
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@MeetingId", meetingId);
                                cmd.ExecuteNonQuery();
                            }

                            // Step 4: Send Email to Participants
                            foreach (var email in participantEmails)
                            {
                                string subject = $"[Cancelled] Meeting: {meetingTitle}";
                                string body = $@"
                            <p>Dear Participant,</p>
                            <p>The meeting titled <strong>{meetingTitle}</strong> scheduled on <strong>{meetingDateTime}</strong> has been <span style='color:red;'>cancelled</span>.</p>
                            <p>Please ignore the previous meeting link: <i>{meetingUrl}</i></p>
                            <br/><p>Regards,<br/>Meeting Coordination Team</p>";

                                var emailSender = new Commonemail();
                                emailSender.SendEmail(email, "", "", body, subject);
                            }

                            transaction.Commit();
                            response.Status = true;
                            response.Message = "Meeting deleted successfully and cancellation emails sent.";
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            ExceptionLogging.LogException(ex);
                            response.Status = false;
                            response.Message = MessageHelper.ExceptionMessage;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                response.Status = false;
                response.Message = MessageHelper.ExceptionMessage;
            }

            return response;
        }









        //public ResponseModel UpdateMeeting(MeetingModel model)
        //{
        //    ResponseModel response = new ResponseModel();
        //    var currentUtcDate = CommonHelper.GetDate;

        //    try
        //    {
        //        using (SqlConnection con = new SqlConnection(CommonHelper.GetConnectionString))
        //        {
        //            con.Open();
        //            using (SqlTransaction transaction = con.BeginTransaction())
        //            {
        //                try
        //                {
        //                    using (SqlCommand cmd = new SqlCommand("sproc_UpdateMeeting", con, transaction))
        //                    {
        //                        cmd.CommandType = CommandType.StoredProcedure;

        //                        cmd.Parameters.AddWithValue("@MeetingId", model.MeetingId);
        //                        cmd.Parameters.AddWithValue("@ProjectId", (object)model.projectid?? DBNull.Value);
        //                        cmd.Parameters.AddWithValue("@Agenda", (object)model.Agenda ?? DBNull.Value);
        //                        cmd.Parameters.AddWithValue("@MeetingMode", (object)model.MeetingMode ?? DBNull.Value);
        //                        cmd.Parameters.AddWithValue("@Location", (object)model.MeetingLocation ?? DBNull.Value);
        //                        cmd.Parameters.AddWithValue("@RequesterName", (object)model.RequesterName ?? DBNull.Value);
        //                        //cmd.Parameters.AddWithValue("@RequestTime", (object)model.RequestTime ?? DBNull.Value);
        //                        //cmd.Parameters.AddWithValue("@RequestDate", (object)model.RequestDate ?? DBNull.Value);
        //                        cmd.Parameters.AddWithValue("@MeetingUrl", (object)model.MeetingUrl ?? DBNull.Value);
        //                        cmd.Parameters.AddWithValue("@MeetingPlatform", (object)model.MeetingPlatform ?? DBNull.Value);
        //                        cmd.Parameters.AddWithValue("@MeetingTitle", (object)model.MeetingTitle ?? DBNull.Value);
        //                        cmd.Parameters.AddWithValue("@ClientName", (object)model.ClientName ?? DBNull.Value);
        //                        cmd.Parameters.AddWithValue("@Duration", (object)model.Duration ?? DBNull.Value);
        //                        //cmd.Parameters.AddWithValue("@ProjectName", (object)model.ProjectName ?? DBNull.Value);
        //                        cmd.Parameters.AddWithValue("@AgendaContent", (object)model.AgendaContent ?? DBNull.Value);
        //                        cmd.Parameters.AddWithValue("@ModifiedBy", UserManager.User.UserID);
        //                        cmd.Parameters.AddWithValue("@ModifiedDate", currentUtcDate);

        //                        cmd.ExecuteNonQuery();

        //                        // Delete existing participants
        //                        using (SqlCommand deleteCmd = new SqlCommand("DELETE FROM MeetingParticipants WHERE MeetingId = @MeetingId", con, transaction))
        //                        {
        //                            deleteCmd.Parameters.AddWithValue("@MeetingId", model.MeetingId);
        //                            deleteCmd.ExecuteNonQuery();
        //                        }

        //                        // Insert new participants
        //                        if (model.Participants != null && model.Participants.Names != null && model.Participants.Names.Any())
        //                        {
        //                            using (SqlCommand participantCmd = new SqlCommand(
        //                                "INSERT INTO MeetingParticipants (MeetingId, Name, Email, PhoneNumber) VALUES (@MeetingId, @Name, @Email, @PhoneNumber)", con, transaction))
        //                            {
        //                                for (int i = 0; i < model.Participants.Names.Count; i++)
        //                                {
        //                                    participantCmd.Parameters.Clear();
        //                                    participantCmd.Parameters.AddWithValue("@MeetingId", model.MeetingId);
        //                                    participantCmd.Parameters.AddWithValue("@Name", (object)model.Participants.Names[i] ?? DBNull.Value);
        //                                    participantCmd.Parameters.AddWithValue("@Email", (object)model.Participants.Emails[i] ?? DBNull.Value);
        //                                    participantCmd.Parameters.AddWithValue("@PhoneNumber", (object)model.Participants.PhoneNumbers[i] ?? DBNull.Value);
        //                                    participantCmd.ExecuteNonQuery();
        //                                }
        //                            }
        //                        }

        //                        transaction.Commit();
        //                        response.Status = true;
        //                        response.Message = "Meeting updated successfully.";
        //                    }
        //                }
        //                catch (Exception ex)
        //                {
        //                    transaction.Rollback();
        //                    ExceptionLogging.LogException(ex);
        //                    response.Status = false;
        //                    response.Message = MessageHelper.ExceptionMessage;
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ExceptionLogging.LogException(ex);
        //        response.Status = false;
        //        response.Message = MessageHelper.ExceptionMessage;
        //    }

        //    return response;
        //}



    }
}