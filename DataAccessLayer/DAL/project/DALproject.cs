using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using DesignTicketing_system.CustomHelper;
using DesignTicketing_system.Models;
using Dapper;
using DesignTicketing_system.Models.Project;
using DesignTicketing_system.DataAccessLayer.IDAL.project;

namespace DesignTicketing_system.DataAccessLayer.DAL
{
    public class DALproject : IDALProject
    {
        public ResponseModel Addsharedlow(ProjectModel objModel)
        {
            var CompanyID = UserManager.User.CompanyID;
            
            ResponseModel Response = new ResponseModel();
            SqlConnection con = new SqlConnection(CommonHelper.GetConnectionString);
            try
            {
                con.Open();
                
                var CompanyUserID = UserManager.User.UserID;

                SqlCommand cmd = new SqlCommand("sp_manage_project_master", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@company_id", CompanyID);
                cmd.Parameters.AddWithValue("@project_name", objModel.project_name);
                cmd.Parameters.AddWithValue("@description", objModel.description);
                cmd.Parameters.AddWithValue("@action", "Add");
                cmd.Parameters.AddWithValue("@created_by", CompanyUserID);


                var id = cmd.ExecuteNonQuery();
                if (id != 0)
                {
                    Response.Status = true;
                    Response.Message = MessageHelper.mailActionworkFlow;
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
        public List<ProjectModel> GetsharedFlowList(int? start, int? length, string searchText, string sortColumn, string sortDirection)
        {
            List<ProjectModel> UserList = new List<ProjectModel>();
            SqlConnection con = new SqlConnection(CommonHelper.GetConnectionString);
            {


                try
                {
                    con.Open();
                    //var CompanyUserID = UserManager.User.UserID;
                    var CompanyID = UserManager.User.CompanyID;
                    // var cmd = new SqlCommand();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@start_index", start);
                    parameters.Add("@page_size", length);
                    parameters.Add("@search_text", searchText);
                    parameters.Add("@sort_column", sortColumn);
                    parameters.Add("@sort_direction", sortDirection);
                    parameters.Add("@CompanyID", CompanyID);
                    UserList = con.Query<ProjectModel>("EXEC sproc_GetprojectData @start_index,@page_size,@search_text,@sort_column,@sort_direction,@CompanyID", parameters).ToList();
                }

                catch (Exception ex)

                {
                    ExceptionLogging.LogException(ex);
                    Console.WriteLine(ex);


                }

                finally

                {

                    con.Close();

                    con.Dispose();

                }

                return UserList;
            }
        }
        public ResponseModel Activeshareflow(int id, bool Active)
        {
            ResponseModel res = new ResponseModel();
            SqlConnection con = new SqlConnection(CommonHelper.GetConnectionString);
            try
            {


                SqlCommand cmd = new SqlCommand("sproc_ActivesharedFlowData", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@Active", Active);


                con.Open();
                var Id = cmd.ExecuteNonQuery();
                if (Id > 0)
                {
                    res.Status = true;
                    res.Message = MessageHelper.MailActionDelete;
                }
                else
                {
                    res.Status = false;
                    res.Message = MessageHelper.ExceptionMessage;
                }

            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                res.Status = false;
                res.Message = MessageHelper.ExceptionMessage;
            }
            finally
            {
                con.Close();
                con.Dispose();
            }
            return res;

        }

        public ResponseModel Deleteshared(int id, bool Active)
        {
            ResponseModel res = new ResponseModel();
            SqlConnection con = new SqlConnection(CommonHelper.GetConnectionString);
            try
            {


                SqlCommand cmd = new SqlCommand("sp_manage_project_master", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@action", "Delete");


                con.Open();
                var Id = cmd.ExecuteNonQuery();
                if (Id != 0)
                {
                    res.Status = true;
                    res.Message = MessageHelper.MailActionDelete;
                }
                else
                {
                    res.Status = false;
                    res.Message = MessageHelper.ExceptionMessage;
                }

            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
                res.Status = false;
                res.Message = MessageHelper.ExceptionMessage;
            }
            finally
            {
                con.Close();
                con.Dispose();
            }
            return res;

        }

        public ResponseModel ActiveWork(int id, bool Active)
        {
            throw new NotImplementedException();
        }
    }
}