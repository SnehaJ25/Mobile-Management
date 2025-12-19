using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Mobile_Management.Controllers
{
    public class LayhomeController : Controller
    {
        // GET: Layhome
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            return View(); 
        }
        public ActionResult Home()
        {
            return View();
        }

        public ActionResult Contact()
        {
            return View();
        }
    }
}