using Dapper;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using DesignTicketing_system.Models;
using DesignTicketing_system.CustomHelper;
using DesignTicketing_system.Models.categorymodel;
using DesignTicketing_system.DataAccessLayer.IDAL.category;
using DesignTicketing_system.Models.Project;

namespace DesignTicketing_system.DataAccessLayer.DAL.category
{
    public class DALCategory : IDALCategory
    {
        public ResponseModel Addsharedlow(categorymodel objModel)
        {
            int CompanyID = UserManager.User.CompanyID;

            ResponseModel Response = new ResponseModel();
            SqlConnection con = new SqlConnection(CommonHelper.GetConnectionString);
            try
            {
                con.Open();

                var CompanyUserID = UserManager.User.UserID;

                SqlCommand cmd = new SqlCommand("sp_ManageSubCategory", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@companyid", CompanyID);
                cmd.Parameters.AddWithValue("@SubCategoryName", objModel.SubCategoryName);
                //cmd.Parameters.AddWithValue("@SubCategoryID", objModel.id);
                cmd.Parameters.AddWithValue("@CategoryID", objModel.CategoryID);
                cmd.Parameters.AddWithValue("@action", "Add");
                cmd.Parameters.AddWithValue("@createdby", CompanyUserID);
                //cmd.Parameters.AddWithValue("@decription", objModel.decription);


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
        public List<categorymodel> GetsharedFlowList(int? start, int? length, string searchText, string sortColumn, string sortDirection)
        {
            List<categorymodel> UserList = new List<categorymodel>();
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
                    UserList = con.Query<categorymodel>("EXEC sproc_GetcategoryData @start_index,@page_size,@search_text,@sort_column,@sort_direction,@CompanyID", parameters).ToList();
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


                SqlCommand cmd = new SqlCommand("sp_ManageSubCategory", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SubCategoryID", id);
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