using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using DesignTicketing_system.DataAccessLayer.IDAL.Deshbord;
using DesignTicketing_system.Models;
using DesignTicketing_system.Models.Deshbord;
using DesignTicketing_system.Models.Meeting;
using static Dapper.SqlMapper;
using DesignTicketing_system.CustomHelper;

namespace DesignTicketing_system.DataAccessLayer.DAL.Deshbord
{
    public class DALDeshbord : IDALDeshbord
    {
        public DeshbordModel DeshbordData()
        {
            DeshbordModel model = new DeshbordModel();
            try
            {
                using (SqlConnection con = new SqlConnection(CommonHelper.GetConnectionString))
                {
                     

                    using (SqlCommand cmd = new SqlCommand("sp_Deshbord_design_tickting_monthly_data", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        //cmd.Parameters.AddWithValue("@Year",  year);

                        con.Open();

                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            model.TotalTickets = Convert.ToInt32(reader["TotalTickets"]);
                            //model.Unresolved = Convert.ToInt32(reader["Unresolved"]);
                            //model.DueToday = Convert.ToInt32(reader["DueToday"]);
                            //model.WorkingProcesse = Convert.ToInt32(reader["WorkingProcesse"]);
                            //model.WorkingProcesse = Convert.ToInt32(reader["WorkingProcesse"]);  

                            //model.Overdue = Convert.ToInt32(reader["Overdue"]);
                            //model.Hold = Convert.ToInt32(reader["Hold"]);
                            model.Unassigned = Convert.ToInt32(reader["Unassigned"]);
                            //model.Rejected = Convert.ToInt32(reader["Rejected"]);
                            model.Approved = Convert.ToInt32(reader["Approved"]);
                            model.Closed = Convert.ToInt32(reader["Closed"]);
                            model.Open_Ticket = Convert.ToInt32(reader["Open_Ticket"]);
                        }
                    }
                }
                
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return model;

        }




        public List<MonthlyTicketSummaryModel> GetMonthlySummary(int year)
        {
            List<MonthlyTicketSummaryModel> list = new List<MonthlyTicketSummaryModel>();
            using (SqlConnection con = new SqlConnection(CommonHelper.GetConnectionString))


            {
                SqlCommand cmd = new SqlCommand("sp_DashboardTicketSummary", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Year", year);
                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    list.Add(new MonthlyTicketSummaryModel
                    {
                        MonthNumber = Convert.ToInt32(dr["MonthNum"]),
                        MonthName = dr["MonthName"].ToString(),
                        TotalTickets = Convert.ToInt32(dr["TicketCount"])
                    });
                }
                dr.Close();
            }
            return list;

        }





       

        public List<YearlyTicketSummaryModel> GetYearlyTicketSummary()
        {
            List<YearlyTicketSummaryModel> yearlyList = new List<YearlyTicketSummaryModel>();
            using (SqlConnection con = new SqlConnection(CommonHelper.GetConnectionString))


            {
                SqlCommand cmd = new SqlCommand("sp_DashboardTicketSummary", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Year", DateTime.Now.Year);
                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                // Skip monthly result set
                while (dr.Read()) { }
                dr.NextResult();

                while (dr.Read())
                {
                    yearlyList.Add(new YearlyTicketSummaryModel
                    {
                        YearNum = Convert.ToInt32(dr["YearNum"]),
                        TotalTickets = Convert.ToInt32(dr["TotalTickets"])
                    });
                }
                dr.Close();
            }
            return yearlyList;


        }


        }
}