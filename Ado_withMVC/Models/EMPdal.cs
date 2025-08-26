using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Data.SqlClient;

namespace Ado_withMVC.Models
{
    public class EMPdal
    {
        private string conn = null;
        public EMPdal()
        {
            conn = ConfigurationManager.ConnectionStrings["ConStr"].ConnectionString;
        }

        public DataTable SingleEmp(int id)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(conn))
            {
                using (SqlCommand cmd = new SqlCommand("EmpInfo", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@flag", "singleEmp");
                    cmd.Parameters.AddWithValue("@Id", id);
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            return dt;
        }

        public string SaveEmp(Employee emp)
        {

            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(conn))
                {
                    using (SqlCommand cmd = new SqlCommand("EmpInfo", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@flag", "Create");
                        cmd.Parameters.AddWithValue("@Id", emp.ID);
                        cmd.Parameters.AddWithValue("@name", emp.Name);
                        cmd.Parameters.AddWithValue("@age", emp.Age);
                        cmd.Parameters.AddWithValue("@email", emp.Email);
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                return "Success";
            }
            catch (Exception ex)
            {
                return "Fail";
            }


        }

        public DataTable GetAllEmpInfo()
        {

            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(conn))
            {
                using (SqlCommand cmd = new SqlCommand("GeStudentInfot", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }

                }
            }
            return dt;

        }


        public string DeleteEmp(int id)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(conn))
                {
                    using (SqlCommand cmd = new SqlCommand("EmpInfo", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Id", id);
                        cmd.Parameters.AddWithValue("@flag", "Delete");
                        con.Open();
                        cmd.ExecuteNonQuery();

                    }
                }
                return "Success";
            }
            catch (Exception ex)
            {
                return "Fail";
            }
        }




    }


    public class Employee
    {
        public string ID { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Age { get; set; }
    }

}