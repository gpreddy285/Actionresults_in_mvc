using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Actionresults_in_mvc.Controllers
{
    public class EmployeeController : Controller
    {
        // viewresult
        public ActionResult Index()
        {
            return View();
        }
        //jsonresult
        public JsonResult getStudent()
        {
            var student = new {id=1,name="gp",college="rgm"};
            return Json(student,JsonRequestBehavior.AllowGet);
        }
        //redirect result
        public RedirectResult gotoinstagram()
        {
            return Redirect("https://www.instagram.com");
        }

        //redirecttoroute result
        public RedirectToRouteResult Home()
        {
            return RedirectToAction("Index","Employee");
        }
        
        //contentresult: returns plain text

        public ContentResult displaymessage()
        {
            return Content("Welcome to mvc");
        }

        //emptyresults: results nothing
        public ActionResult donothing()
        {
            return new EmptyResult();
        }

        //javascript result: returns java script

        public JavaScriptResult showalert()
        {
            return JavaScript("alert('hello from alert');");
        }

    }
}