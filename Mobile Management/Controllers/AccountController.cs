using Mobile_Management.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using System.Web.UI.WebControls;
using Login = Mobile_Management.Models.Login;

namespace Mobile_Management.Controllers
{
    public class AccountController : Controller
    {
        // GET: Account
        DatabaseContext db = new DatabaseContext();
        public ActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(Register register)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    db.Registers.Add(register);
                    db.SaveChanges();
                    return RedirectToAction("Login");
                }

            }
            catch (Exception)
            {

                throw;
            }
            return View(register);
        }

        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Login(Login login)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    bool check = db.Registers.Where(x => x.Username == login.Username && x.Password == login.Password).Any();
                    if (check)
                    {
                        FormsAuthentication.SetAuthCookie(login.Username, false);
                        return RedirectToAction("Dashboard", "Department");
                    }
                    ModelState.AddModelError("", "User name and password invalid");

                }

            }
            catch (Exception)
            {

                throw;
            }
            return RedirectToAction("login");
        }
        [HttpGet]
        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Login", "Account");
        }

    }
}