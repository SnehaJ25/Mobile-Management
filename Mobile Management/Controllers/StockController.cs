using Mobile_Management.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;

namespace Mobile_Management.Controllers
{
    public class StockController : Controller
    {
        // GET: Stock
       DatabaseContext db = new DatabaseContext();
        public ActionResult stockview()
        {
            return View();
        }

        [HttpGet]
        public JsonResult GetCompany()
        {
            List<Company> com = db.Company.ToList();
            return Json(com, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetModel(int CId)
        {
            List<Model> Mo = db.Model
                               .Where(m => m.CId == CId)
                               .ToList();

            return Json(Mo, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetQuan(int modelId)   
        {
            var Q = db.Quantity
                      .Where(q => q.ModelId == modelId)   
                      .Select(q => new { q.QId, q.QuantityTotal, q.ModelId })
                      .ToList();

            return Json(Q, JsonRequestBehavior.AllowGet);
        }

        public JsonResult LoadStock()
        {
            var data =
                from s in db.Stocks
                join c in db.Company on s.CompanyName equals c.CompanyName
                join q in db.Quantity on s.ModelId equals q.ModelId
                select new
                {
                    s.Id,
                    s.ModelId,
                    c.CompanyName,
                    s.ModelName,
                    q.QuantityTotal
                };

            return Json(data.ToList(), JsonRequestBehavior.AllowGet);
        }


       

     
        [HttpPost]        
        public JsonResult InsertData(Stock user, int CId, int QId)
        {
          
            if (ModelState.IsValid)
            {
                
                var modelData = db.Model.FirstOrDefault(m => m.ModelId == user.ModelId);

                if (modelData != null)
                {
                    user.ModelName = modelData.ModelName; 

                 
                    var companyData = db.Company.FirstOrDefault(c => c.CId == CId);
                    if (companyData != null)
                    {
                        user.CompanyName = companyData.CompanyName; 
                    }
                }               
                var quantityData = db.Quantity.FirstOrDefault(q => q.QId == QId);

                if (quantityData != null)
                {
                    user.QuantityTotal = quantityData.QuantityTotal; 
                }              
                db.Stocks.Add(user);
                db.SaveChanges(); 
            }
            return Json("", JsonRequestBehavior.AllowGet);
        }

        public JsonResult Edit(Stock add)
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
            Stock AddDep = db.Stocks.Where(x => x.Id == id).FirstOrDefault();
            if (AddDep != null)
            {
                db.Stocks.Remove(AddDep);
                db.SaveChanges();
            }
            return Json("", JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetId(int id)
        {
            Stock rec = db.Stocks.Where(x => x.Id == id).FirstOrDefault();
            return Json(rec, JsonRequestBehavior.AllowGet);
        }

    }
}