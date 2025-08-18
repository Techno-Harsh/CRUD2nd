using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using CRUD2nd.Models;
using System.Xml.Linq;

namespace CRUD2nd.DAL
{
    public class Student_DAL
    {
        string conn = ConfigurationManager.ConnectionStrings["constr"].ToString();

        //GET STUDENT

        public List<Student> GetStudents() 
        { 
            List<Student> list = new List<Student>();

            using (SqlConnection con = new SqlConnection(conn))
            {
                SqlCommand cmd = new SqlCommand("Sp_select",con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Sp_select";


                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();

                con.Open();
                da.Fill(dt);
                con.Close();

                foreach (DataRow dr in dt.Rows)
                {
                    list.Add(new Student
                    {
                        Stud_ID = Convert.ToInt32(dr["Stud_ID"]),
                        Stude_name = dr["Stude_Name"].ToString(),
                        Email = dr["Email"].ToString(),
                        Phone = dr["Phone"].ToString(),
                        Dept_id = Convert.ToInt32(dr["Dept_id"]),
                        Course_id = Convert.ToInt32(dr["Course_id"]),
                    });
                }
            }
            return list;
        }

        //Insert

        public bool insert(Student student)
        {
            int id = 0;
            using (SqlConnection con = new SqlConnection(conn))
            {
                SqlCommand cmd = new SqlCommand("Sp_Insert", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Stude_name", student.Stude_name);
                cmd.Parameters.AddWithValue("@Email", student.Email);
                cmd.Parameters.AddWithValue("@Phone", student.Phone);
                cmd.Parameters.AddWithValue("@Dept_id", student.Dept_id);
                cmd.Parameters.AddWithValue("@Course_id", student.Course_id);

                con.Open();
                id = cmd.ExecuteNonQuery();
                con.Close();
            }

            if (id > 0)
            {
                return true;
            }
            else
            {
                return false;
            }

        }

        //SELECT BY ID

        public List<Student> GetStudentsbyid(int Stud_ID)
        {
            List<Student> list = new List<Student>();

            using (SqlConnection con = new SqlConnection(conn))
            {
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Sp_selectbyid";
                cmd.Parameters.AddWithValue("@Stud_ID", Stud_ID);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();

                con.Open();
                da.Fill(dt);
                con.Close();

                foreach (DataRow dr in dt.Rows)
                {
                    list.Add(new Student
                    {
                        Stud_ID = Convert.ToInt32(dr["Stud_ID"]),
                        Stude_name = dr["Stude_Name"].ToString(),
                        Email = dr["Email"].ToString(),
                        Phone = dr["Phone"].ToString(),
                        Dept_id = Convert.ToInt32(dr["Dept_id"]),
                        Course_id = Convert.ToInt32(dr["Course_id"]),
                    });
                }
            }
            return list;
        }

        //UPDATE

        public bool Update(Student student)
        {
            int i = 0;
            using (SqlConnection con = new SqlConnection(conn))
            {
                SqlCommand cmd = new SqlCommand("Sp_update", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Stud_ID", student.Stud_ID);
                cmd.Parameters.AddWithValue("@Stude_name", student.Stude_name);
                cmd.Parameters.AddWithValue("@Email", student.Email);
                cmd.Parameters.AddWithValue("@Phone", student.Phone);
                cmd.Parameters.AddWithValue("@Dept_id", student.Dept_id);
                cmd.Parameters.AddWithValue("@Course_id", student.Course_id);

                con.Open();
                i = cmd.ExecuteNonQuery();
                con.Close();
            }

            if (i > 0)
            {
                return true;
            }
            else
            {
                return false;
            }

        }

        //DELETE
        public bool delete(int stud_id)
        {
            using (SqlConnection con = new SqlConnection(conn))
            {
                SqlCommand cmd = new SqlCommand("Sp_Delete", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Stud_ID",stud_id);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }
            return true;
        }
    }
}