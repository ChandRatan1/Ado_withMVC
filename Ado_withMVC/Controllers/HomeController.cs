using Ado_withMVC.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Ado_withMVC.Controllers
{
    public class HomeController : Controller
    {

        public ActionResult Index()
        {

            return View();

        }

        public JsonResult SaveEmp(Employee emp)
        {
            EMPdal dal = new EMPdal();
            string res = dal.SaveEmp(emp);
            if(res== "Success")
            {
            return Json(new { success = true, message = "Records saved successfuly " });
            }
            else
            {
                return Json(new { success = false, message = "Unable to save data." });
            }
        } 
        public JsonResult DeleteEmp(int id) 
        { 
            EMPdal dal=new EMPdal();
           string res = dal.DeleteEmp(id);

            if (res == "Success")
            {
                return Json(new { success = true, message = "Records saved successfuly " });
            }
            else
            {
                return Json(new { success = false, message = "Unable to save data." });
            }
            

            
        }
        public JsonResult SingleEmp(int id)
        {
            EMPdal dal = new EMPdal();
            DataTable res = dal.SingleEmp(id);

            var data =res.AsEnumerable().Select(row => new {
                ID = row["ID"],
                Name = row["name"],
                Email = row["email"],
                Age = row["age"]
            }).ToList();

            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetEmpInfo()
        {
            EMPdal dal = new EMPdal();
            List<Employee> employees = new List<Employee>();
            DataTable obj = dal.GetAllEmpInfo();

            var data = obj.AsEnumerable().Select(row => new{
                    ID = row["ID"],
                    Name = row["name"],
                    Email = row["email"],
                    Age = row["age"]
                    }).ToList();

            return Json(data, JsonRequestBehavior.AllowGet);
        }

    }
}