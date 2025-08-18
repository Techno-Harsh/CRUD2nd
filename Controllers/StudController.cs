using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CRUD2nd.DAL;
using CRUD2nd.Models;
using System.Configuration;

namespace CRUD2nd.Controllers
{
    public class StudController : Controller
    {
        Student_DAL _Stud = new Student_DAL();
        // GET: Stud
        public ActionResult Index()
        {
            var Studlist = _Stud.GetStudents();
            return View(Studlist);
        }

        // GET: Stud/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: Stud/Create
        public ActionResult Create()
        {
            string conn = ConfigurationManager.ConnectionStrings["constr"].ToString();

            using (SqlConnection con = new SqlConnection(conn))
            {
                con.Open();

                // Get Departments using stored procedure
                SqlCommand cmd1 = new SqlCommand("Sp_GetDepartments", con);
                cmd1.CommandType = CommandType.StoredProcedure;
                SqlDataReader rdr1 = cmd1.ExecuteReader();

                List<SelectListItem> departments = new List<SelectListItem>();

                while (rdr1.Read())
                {
                    departments.Add(new SelectListItem
                    {
                        Value = rdr1["Dept_id"].ToString(),
                        Text = rdr1["Dept_name"].ToString()
                    });
                }
                rdr1.Close();

                // Get Courses using stored procedure
                SqlCommand cmd2 = new SqlCommand("Sp_GetCourses", con);
                cmd2.CommandType = CommandType.StoredProcedure;
                SqlDataReader rdr2 = cmd2.ExecuteReader();
                List<SelectListItem> courses = new List<SelectListItem>();


                while (rdr2.Read())
                {
                    courses.Add(new SelectListItem
                    {
                        Value = rdr2["Course_id"].ToString(),
                        Text = rdr2["Course_name"].ToString()
                    });
                }
                rdr2.Close();

                ViewBag.Departments = departments;
                ViewBag.Courses = courses;
            }
            return View();
        }

        // POST: Stud/Create
        [HttpPost]
        public ActionResult Create(Student student)
        {
            bool Isinserted = false;
            try
            {
                // TODO: Add insert logic here
                if (ModelState.IsValid)
                {
                    Isinserted = _Stud.insert(student);

                    if (Isinserted)
                    {
                        TempData["ErrorMessage"] = "Not-Inserted";
                    }
                    else
                    {
                        TempData["SuccessMessage"] = "Inserted";
                    }
                }
                return RedirectToAction("Index");
            }
            catch(Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return View();
            }
        }

        // GET: Stud/Edit/5
        public ActionResult Edit(int id)
        {
            var stud = _Stud.GetStudentsbyid(id).FirstOrDefault();

            if (stud == null)
            {
                TempData["InfoMessage"] = "Student not available" + id.ToString();
                return RedirectToAction("Index");
            }
            return View(stud);
        }

        // POST: Stud/Edit/5
        [HttpPost, ActionName("Edit")]
        public ActionResult Update(Student student)
        {
            try
            {
                // TODO: Add update logic here
                if (ModelState.IsValid)
                {
                    bool Isupdate = _Stud.Update(student);

                    if(Isupdate)
                    {
                        TempData["SuccessMessage"] = "Updated";
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "Not-Updated";
                    }
                }
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return View();
            }
        }

        // GET: Stud/Delete/5
        public ActionResult Delete(int id)
        {
            try
            {
                var stud2 = _Stud.GetStudentsbyid(id).FirstOrDefault();

                if (stud2 == null)
                {
                    TempData["InfoMessage"] = "Student not available" + id.ToString();
                    return RedirectToAction("Index");
                }
                return View(stud2);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return View();
            }
        }

        // POST: Stud/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add delete logic here
                bool Isdelete = _Stud.delete(id);
                if (Isdelete)
                {
                    TempData["SuccessMessage"] = "Deleted";
                }
                else
                {
                    TempData["ErrorMessage"] = "Try Again";
                }
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return View();
            }
        }
    }
}
