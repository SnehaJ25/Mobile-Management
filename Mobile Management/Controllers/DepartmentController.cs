using Mobile_Management.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Mobile_Management.Controllers
{
    public class DepartmentController : Controller
    {
        // GET: Department
        DatabaseContext db = new DatabaseContext();
        public ActionResult Dashboard()
        {
            return View();
        }

        public ActionResult MobileData()
        {
            return View();
        }
        [HttpPost]
        public JsonResult Add(AddMobile add_New_)
        {
            db.AddMobiles.Add(add_New_);
            db.SaveChanges();

            return Json(add_New_.Id);
        }

        [HttpGet]
        public JsonResult GetData()
        {
            List<AddMobile> add_s = db.AddMobiles.ToList();
            return Json(add_s, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetId(int id)
        {
            AddMobile rec = db.AddMobiles.Where(x => x.Id == id).FirstOrDefault();
            return Json(rec, JsonRequestBehavior.AllowGet);
        }


        public JsonResult Edit(AddMobile add)
        {
            if (add != null)
            {
                db.Entry(add).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();
            }
            return Json("", JsonRequestBehavior.AllowGet);
        }

        public JsonResult Delete(int id)
        {
            AddMobile AddDep = db.AddMobiles.Where(x => x.Id == id).FirstOrDefault();
            if (AddDep != null)
            {
                db.AddMobiles.Remove(AddDep);
                db.SaveChanges();
            }
            return Json("", JsonRequestBehavior.AllowGet);
        }
    }
}