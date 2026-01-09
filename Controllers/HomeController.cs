using Softhouse.SigaMobile.Management;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebApi.Controllers
{
    [SessionTimeout]
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            ViewBag.Title = "Principal";

            return View();
        }
        [HttpGet]
        public EmptyResult SetResolutionScreen(string width, string height, string orientation)
        {
            Session["screenwidth"] = width;
            Session["screenheight"] = height;
            Session["screenorientation"] = orientation;
            return new EmptyResult();
        }
    }

}
