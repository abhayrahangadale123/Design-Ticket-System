using DesignTicketing_system.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace DesignTicketing_system.CustomHelper
{
    public class LogHelper
    {
        #region insert user login logs
        public static ResponseModel InsertInUserLoginLogs(string sessionId, string Ip_address)
        {
            ResponseModel Response = new ResponseModel();
            SqlConnection con = new SqlConnection(CommonHelper.GetConnectionString);
            try
            {

                SqlCommand cmd = new SqlCommand("sproc_InserttblUserLoginLogs", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@EmailID", UserManager.User.EmailID);
                cmd.Parameters.AddWithValue("@LoginDateTime", UserManager.User.LoginTime);
                cmd.Parameters.AddWithValue("@SessionID", sessionId);
                cmd.Parameters.AddWithValue("@IpAddress", Ip_address);


                con.Open();
                cmd.ExecuteNonQuery();

                Response.Status = true;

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


        #region insert user page access logs
        public static ResponseModel InsertInUserPageAccessLog(string page_name, string sessionId, string Ip_address)
        {
            ResponseModel Response = new ResponseModel();
            SqlConnection con = new SqlConnection(CommonHelper.GetConnectionString);
            try
            {

                SqlCommand cmd = new SqlCommand("sproc_InserttblUserPageAccessLogs", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EmailID", UserManager.User.EmailID);
                cmd.Parameters.AddWithValue("@AccessDateTime", DateTime.UtcNow.AddMinutes(330));
                cmd.Parameters.AddWithValue("@PageName", page_name);
                cmd.Parameters.AddWithValue("@LoginDateTime", UserManager.User.LoginTime);
                cmd.Parameters.AddWithValue("@SessionID", sessionId);
                cmd.Parameters.AddWithValue("@IpAddress", Ip_address);


                con.Open();
                cmd.ExecuteNonQuery();

                Response.Status = true;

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


        #region update user login logs
        public static ResponseModel UpdateUserLoginLogs()
        {
            ResponseModel Response = new ResponseModel();
            SqlConnection con = new SqlConnection(CommonHelper.GetConnectionString);
            try
            {

                SqlCommand cmd = new SqlCommand("sproc_UpdatetblUserLoginLogs", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EmailID", UserManager.User.EmailID);
                cmd.Parameters.AddWithValue("@LoginDateTime", UserManager.User.LoginTime);
                cmd.Parameters.AddWithValue("@LogoutDateTime", DateTime.UtcNow.AddMinutes(330));


                con.Open();
                cmd.ExecuteNonQuery();

                Response.Status = true;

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


        /*#region get login logs list
        public static List<LoginLogsModel> GetLoginList()
        {
            List<LoginLogsModel> LoginData = new List<LoginLogsModel>();
            SqlConnection con = new SqlConnection(CommonHelper.GetConnectionString);
            try
            {

                
                SqlCommand cmd = new SqlCommand("sproc_GetLoginLogs", con);
                cmd.CommandType = CommandType.StoredProcedure;
                
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                DataSet ds = new DataSet();
                da.Fill(ds);

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {

                    LoginLogsModel login = new LoginLogsModel();
                    login.ID= Convert.ToInt32(ds.Tables[0].Rows[i]["ID"].ToString());
                    login.UserName = ds.Tables[0].Rows[i]["Username"] != DBNull.Value ? ds.Tables[0].Rows[i]["Username"].ToString() : "";
                    login.EmailID = ds.Tables[0].Rows[i]["EmailID"].ToString();
                    login.LoginTime = ds.Tables[0].Rows[i]["LoginDateTime"] == DBNull.Value ? null : (DateTime?)ds.Tables[0].Rows[i]["LoginDateTime"];
                    login.LogoutTime = ds.Tables[0].Rows[i]["LogoutDateTime"] == DBNull.Value ? null : (DateTime?)ds.Tables[0].Rows[i]["LogoutDateTime"];
                    login.SessionId = ds.Tables[0].Rows[i]["SessionID"].ToString();
                    login.IpAddress = ds.Tables[0].Rows[i]["IpAddress"].ToString();
                }

            }
            
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                LoginData = new List<LoginLogsModel>();
            }
            finally
            {
                con.Close();
                con.Dispose();
            }
            return LoginData*//*.OrderByDescending(x => x.ID).ToList()*//*;
        }
        #endregion


        #region get user page access list
        public static List<UserPageAccessLogsModel> GetUserPageAccessList()
        {
            List<UserPageAccessLogsModel> UserPageAccessData = new List<UserPageAccessLogsModel>();
            SqlConnection con = new SqlConnection(CommonHelper.GetConnectionString);
            try
            {


                SqlCommand cmd = new SqlCommand("sproc_GetUserPageAccessLogs", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                DataSet ds = new DataSet();
                da.Fill(ds);

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {

                    UserPageAccessLogsModel login = new UserPageAccessLogsModel();
                    login.ID = Convert.ToInt32(ds.Tables[0].Rows[i]["ID"].ToString());
                    login.UserName = ds.Tables[0].Rows[i]["Username"] != DBNull.Value ? ds.Tables[0].Rows[i]["Username"].ToString() : "";
                    login.EmailID = ds.Tables[0].Rows[i]["EmailID"].ToString();
                    login.AccessTime = ds.Tables[0].Rows[i]["AccessDateTime"] == DBNull.Value ? null : (DateTime?)ds.Tables[0].Rows[i]["AccessDateTime"];
                    login.PageName = ds.Tables[0].Rows[i]["PageName"].ToString();
                    login.LoginTime = ds.Tables[0].Rows[i]["LoginDateTime"] == DBNull.Value ? null : (DateTime?)ds.Tables[0].Rows[i]["LoginDateTime"];
                    login.SessionId = ds.Tables[0].Rows[i]["SessionID"].ToString();
                    login.IpAddress = ds.Tables[0].Rows[i]["IpAddress"].ToString();
                }

            }

            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                UserPageAccessData = new List<UserPageAccessLogsModel>();
            }
            finally
            {
                con.Close();
                con.Dispose();
            }
            return UserPageAccessData*//*.OrderByDescending(x => x.ID).ToList()*//*;
        }
        #endregion*/


    }
}