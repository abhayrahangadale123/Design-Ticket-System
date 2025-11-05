using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using Newtonsoft.Json;
using DesignTicketing_system.Models.RoleManagement;
using DesignTicketing_system.CustomHelper;
using DesignTicketing_system.Models.usermanagement;
using DesignTicketing_system.DataAccessLayer.IDAL.user;

namespace DesignTicketing_system.DataAccessLayer.DAL.user
{
    public class DALUserManagement : IDALUserManagement
    {
        public LoginDetailModel ValidateUser(string emailid)
        {
            // bool IsAdLogin = Convert.ToBoolean(ConfigurationManager.AppSettings["IsADLogin"].ToString());
            LoginDetailModel UserDetail = new LoginDetailModel();
            SqlConnection con = new SqlConnection(CommonHelper.GetConnectionStringticket);
            //SqlConnection con = new SqlConnection(CommonHelper.GetConnectionString);
            try
            {
                // var EncryptedPassword = AesGenerator.Encrypt(objModel.Password);

                // var dec = AesGenerator.Decrypt(objModel.Password);


                SqlCommand cmd = new SqlCommand("informa_common_all_login", con);
                cmd.CommandType = CommandType.StoredProcedure;

                //cmd.Parameters.AddWithValue("@EmailID", emailid);
                cmd.Parameters.Add("@EmailID", SqlDbType.NVarChar, 500).Value = emailid.Trim();
                //cmd.Parameters.AddWithValue("@Password", EncryptedPassword);
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                DataSet ds = new DataSet();
                da.Fill(ds);

                if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                //if (ds.Tables.Count == 0)
                {
                    UserDetail = null;
                }
                else
                {

                    UserDetail = GetUserDetails(ds);
                }
                /*}*/
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                UserDetail = null;
            }
            finally
            {
                con.Close();
                con.Dispose();
            }
            return UserDetail;
        }
        public static LoginDetailModel GetUserDetails(DataSet ds)
        {
            LoginDetailModel UserDetail = new LoginDetailModel();
            int num = 0;
            try
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    UserDetail.UserID = Convert.ToInt32(ds.Tables[0].Rows[i]["CompanyUserID"].ToString());
                    UserDetail.CompanyID = Convert.ToInt32(ds.Tables[0].Rows[i]["CompanyID"].ToString());
                    UserDetail.CompanyName = ds.Tables[0].Rows[i]["CompanyName"].ToString();
                    UserDetail.EmailID = ds.Tables[0].Rows[i]["EmailID"].ToString();
                    UserDetail.UserName = ds.Tables[0].Rows[i]["UserName"].ToString();
                    UserDetail.RoleID = Convert.ToInt32(ds.Tables[0].Rows[i]["Role"].ToString());
                    UserDetail.RoleRights = ds.Tables[0].Rows[i]["RoleRights"].ToString();
                    UserDetail.PhotoURL = ds.Tables[0].Rows[i]["PhotoURL"].ToString();
                    UserDetail.companyurl = ds.Tables[0].Rows[i]["companyurl"].ToString();
                    UserDetail.RoleName = ds.Tables[0].Rows[i]["RoleName"].ToString();

                }

                if (UserDetail.RoleID > 0)
                {
                    if (!string.IsNullOrEmpty(UserDetail.RoleRights))
                    {
                        UserDetail.RoleRightDetails = JsonConvert.DeserializeObject<List<RoleRightDetailModel>>(UserDetail.RoleRights);
                    }
                    else
                    {
                        UserDetail = null;
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                UserDetail = null;
            }
            finally
            {

            }
            return UserDetail;


        }

        public  LoginDetailModel getemail(string name)
        {
            LoginDetailModel UserDetail = new LoginDetailModel();
            SqlConnection con = new SqlConnection(CommonHelper.GetConnectionStringticket);
            //SqlConnection con = new SqlConnection(CommonHelper.GetConnectionString);
            try
            {
                SqlCommand cmd = new SqlCommand("All_email_by_name", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@name", name);

                con.Open();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                DataSet ds = new DataSet();
                da.Fill(ds);


                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    UserDetail.UserID = Convert.ToInt32(ds.Tables[0].Rows[i]["CompanyUserID"].ToString());
                    UserDetail.CompanyID = Convert.ToInt32(ds.Tables[0].Rows[i]["CompanyID"].ToString());
                    //UserDetail.CompanyName = ds.Tables[0].Rows[i]["CompanyName"].ToString();
                    UserDetail.EmailID = ds.Tables[0].Rows[i]["EmailID"].ToString();
                    UserDetail.UserName = ds.Tables[0].Rows[i]["UserName"].ToString();
                    

                }

                if (UserDetail.RoleID > 0)
                {
                    if (!string.IsNullOrEmpty(UserDetail.RoleRights))
                    {
                        UserDetail.RoleRightDetails = JsonConvert.DeserializeObject<List<RoleRightDetailModel>>(UserDetail.RoleRights);
                    }
                    else
                    {
                        UserDetail = null;
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                UserDetail = null;
            }
            finally
            {

            }
            return UserDetail;
        }

    }
}


        
    
