using Mobile_Management.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using System.Web.UI.WebControls;
using System.Data.Entity;

namespace Mobile_Management.Controllers
{
    public class CustomerController : Controller
    {
        // GET: Customer
        DatabaseContext db = new DatabaseContext();
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public JsonResult InsertData(Customer customer)
        {
            try
            {
                db.Customer.Add(customer);
                db.SaveChanges();
                //return Json(customer.Id);
                return Json(new { success = true, id = customer.Id });

            }
            catch (Exception)
            {

                throw;
            }


        }

        public JsonResult GetId(int id)
        {
            Customer customer = db.Customer.Where(x => x.Id == id).FirstOrDefault();
            return Json(customer, JsonRequestBehavior.AllowGet);
        }


        public JsonResult Edit(Customer Cs)
        {
            try
            {
                if (Cs != null)
                {
                    db.Entry(Cs).State = System.Data.Entity.EntityState.Modified;
                    db.SaveChanges();
                }
                return Json("", JsonRequestBehavior.AllowGet);

            }
            catch (Exception)
            {

                throw;
            }
            
        }

        public JsonResult Delete(int id)
        {
            Customer customer = db.Customer.Where(x => x.Id == id).FirstOrDefault();
            if (customer != null)
            {
                db.Customer.Remove(customer);
                db.SaveChanges();
            }
            return Json("", JsonRequestBehavior.AllowGet);
        }


        public JsonResult GetData()
        {

            var list = db.Customer.ToList();
            return Json(list, JsonRequestBehavior.AllowGet);
        }


    }
}