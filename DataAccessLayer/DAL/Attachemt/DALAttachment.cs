using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using DesignTicketing_system.DataAccessLayer.IDAL.Attachment;
using DesignTicketing_system.Models;
using DesignTicketing_system.CustomHelper;

namespace DesignTicketing_system.DataAccessLayer.DAL.Attachemt
{
    public class DALAttachment : IDALAttachment
    {


        #region get attachemnt list
        public List<AttachmentModel> GetAttachmentList(Int32 PageID, Int32 ReleventID, Int32? AttachmentID = null)
        {
            List<AttachmentModel> AttachmentList = new List<AttachmentModel>();
            SqlConnection con = new SqlConnection(CommonHelper.GetConnectionString);
            try
            {
                var CompanyID = UserManager.User.CompanyID;
                SqlCommand cmd = new SqlCommand("sproc_GettblAttachmentdetails", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PageID", PageID);
                cmd.Parameters.AddWithValue("@RelevenID", ReleventID);
                cmd.Parameters.AddWithValue("@CompanyID", CompanyID);
                cmd.Parameters.AddWithValue("@AttachementID", AttachmentID);
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                DataSet ds = new DataSet();
                da.Fill(ds);

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    AttachmentModel Attachment = new AttachmentModel();
                    Attachment.AttachementID = Convert.ToInt32(ds.Tables[0].Rows[i]["AttachementID"].ToString());
                    Attachment.GoogleID = Convert.ToInt32(ds.Tables[0].Rows[i]["GoogleID"].ToString());
                   // Attachment.DocumentID = Convert.ToInt32(ds.Tables[0].Rows[i]["DocumentID"].ToString());
                    Attachment.PageID = Convert.ToInt32(ds.Tables[0].Rows[i]["PageID"].ToString());
                    Attachment.RelevantID = Convert.ToInt32(ds.Tables[0].Rows[i]["RelevantID"].ToString());
                    Attachment.CreatedDate = Convert.ToDateTime(ds.Tables[0].Rows[i]["CreatedDate"].ToString()).ToString();
                    Attachment.AttachmentName = ds.Tables[0].Rows[i]["AttachmentName"].ToString();
                    //Attachment.DocumnentType = ds.Tables[0].Rows[i]["DocumentType"].ToString();
                    Attachment.UserName = ds.Tables[0].Rows[i]["UserName"].ToString();
                    Attachment.AttachmentPath = ds.Tables[0].Rows[i]["AttachmentPath"].ToString();
                    AttachmentList.Add(Attachment);
                }

            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                AttachmentList = new List<AttachmentModel>();
            }
            finally
            {
                con.Close();
                con.Dispose();
            }
            return AttachmentList;
        }
        #endregion


        #region get single attachemnt 
        public AttachmentModel GetSingleAttachment(Int32? AttachmentID = null)
        {
            AttachmentModel Attachment = new AttachmentModel();
            SqlConnection con = new SqlConnection(CommonHelper.GetConnectionString);
            try
            {
                var CompanyID = UserManager.User.CompanyID;
                SqlCommand cmd = new SqlCommand("sproc_GettblAttachmentdetailsSingle", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CompanyID", CompanyID);
                cmd.Parameters.AddWithValue("@AttachementID", AttachmentID);
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                DataSet ds = new DataSet();
                da.Fill(ds);

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {

                    Attachment.AttachementID = Convert.ToInt32(ds.Tables[0].Rows[i]["AttachementID"].ToString());
                    Attachment.GoogleID = Convert.ToInt32(ds.Tables[0].Rows[i]["GoogleID"].ToString());
                    Attachment.DocumentID = Convert.ToInt32(ds.Tables[0].Rows[i]["DocumentID"].ToString());
                    Attachment.PageID = Convert.ToInt32(ds.Tables[0].Rows[i]["PageID"].ToString());
                    Attachment.RelevantID = Convert.ToInt32(ds.Tables[0].Rows[i]["RelevantID"].ToString());
                    Attachment.CreatedDate = Convert.ToDateTime(ds.Tables[0].Rows[i]["CreatedDate"].ToString()).ToString();
                    Attachment.AttachmentName = ds.Tables[0].Rows[i]["AttachmentName"].ToString();
                    Attachment.DocumnentType = ds.Tables[0].Rows[i]["DocumentType"].ToString();
                    Attachment.UserName = ds.Tables[0].Rows[i]["UserName"].ToString();
                    Attachment.AttachmentPath = ds.Tables[0].Rows[i]["AttachmentPath"].ToString();
                }

            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                Attachment = new AttachmentModel();
            }
            finally
            {
                con.Close();
                con.Dispose();
            }
            return Attachment;
        }
        #endregion

        #region add attachemnt
        public ResponseModel AddAttachment(AttachmentModel objModel)
        {
            ResponseModel Response = new ResponseModel();
            SqlConnection con = new SqlConnection(CommonHelper.GetConnectionString);
            try
            {
                var CurrentUtcDate = CommonHelper.GetDate;
                var CompanyUserID = UserManager.User.UserID;
                var CompanyUsername = UserManager.User.UserName;
                var companyUserEmail = UserManager.User.EmailID;
                var CompanyID = UserManager.User.CompanyID;
                SqlCommand cmd = new SqlCommand("sproc_InserttblAttachment", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@GoogleID", objModel.GoogleID);
                cmd.Parameters.AddWithValue("@DocumentID", objModel.DocumentID);
                cmd.Parameters.AddWithValue("@PageID", objModel.PageID);
                cmd.Parameters.AddWithValue("@RelevantID", objModel.RelevantID);
                cmd.Parameters.AddWithValue("@CompanyUserID", CompanyUserID);
                cmd.Parameters.AddWithValue("@username", CompanyUsername);
                cmd.Parameters.AddWithValue("@CompanyID", CompanyID);
                cmd.Parameters.AddWithValue("@CreatedDate", CurrentUtcDate);
                cmd.Parameters.AddWithValue("@AttachmentName", objModel.AttachmentName);
                cmd.Parameters.AddWithValue("@AttachmentPath", objModel.AttachmentPath);
                con.Open();
                cmd.ExecuteNonQuery();
                Response.Status = true;
                Response.Message = MessageHelper.AttachmentAdded;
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

        #region delete attachment
        public ResponseModel DeleteAttachment(Int32 AttachmentID, Int32 PageID)
        {
            ResponseModel Response = new ResponseModel();
            SqlConnection con = new SqlConnection(CommonHelper.GetConnectionString);
            try
            {
                var CurrentUtcDate = CommonHelper.GetDate;
                var CompanyUserID = UserManager.User.UserID;
                var CompanyID = UserManager.User.CompanyID;
                SqlCommand cmd = new SqlCommand("sproc_DeletetblAttachmentdetails", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@AttachementID", AttachmentID);
                cmd.Parameters.AddWithValue("@PageID", PageID);
                cmd.Parameters.AddWithValue("@CompanyID", CompanyID);
                con.Open();
                cmd.ExecuteNonQuery();
                Response.Status = true;
                Response.Message = MessageHelper.AttachmentDeleted;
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
    }
}