using CoreMvcInventoryManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace CoreMvcInventoryManagementSystem.Controllers
{
    public class CustomerController : Controller
    {
        CoreMvcInvoiceDbContext db;

        public CustomerController(CoreMvcInvoiceDbContext db)
        {
            this.db = db;
        }
        //public IActionResult Customer()
        //{
        //    ViewData["customers"] = db.TblCustomers.ToList();
        //    return View();
        //}

        //[HttpPost]
        //public IActionResult Customer(TblCustomer c)
        //{
        //    db.TblCustomers.Add(c);
        //    db.SaveChanges();
        //    ModelState.Clear();
        //    ViewBag.msg = "Customer Added Successfully";
        //    ViewData["customers"] = db.TblCustomers.ToList();
        //    return View();
        //}



        public IActionResult Customer1()
        {
            return View();
        }

        public JsonResult GetCustomers()       //cannot create instance of jsonresult so create jsonresult here and fetch list into json and display data using javascript on index view.
        {
            List < TblCustomer> lst = db.TblCustomers.ToList();
            return Json(lst);
        }

        [HttpPost]
        public JsonResult AddNewCustomer([FromBody] TblCustomer c)
        {
            db.TblCustomers.Add(c);
            db.SaveChanges();
            return Json(c);
        }

        public JsonResult GetCustomerById(int id)
        {
            TblCustomer c = db.TblCustomers.Find(id);
            return Json(c);
        }

        [HttpPost]
        public JsonResult UpdateCustomer([FromBody] TblCustomer c)
        {
            db.TblCustomers.Update(c);
            db.SaveChanges();
            return Json(c);
        }

        [HttpPost]
        public string DeleteCustomer(int id)
        {
            TblCustomer c = db.TblCustomers.Find(id);
            db.TblCustomers.Remove(c);
            db.SaveChanges();
            return "Customer Deleted Successfully";
        }
    }
}
