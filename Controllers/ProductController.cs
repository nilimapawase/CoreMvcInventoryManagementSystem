using CoreMvcInventoryManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace CoreMvcInventoryManagementSystem.Controllers
{
    public class ProductController : Controller
    {
        CoreMvcInvoiceDbContext db;

        public ProductController(CoreMvcInvoiceDbContext db)
        {
            this.db = db;
        }
        //public IActionResult Product()
        //{
        //    ViewData["products"] = db.TblProducts.ToList();
        //    return View();
        //}

        //[HttpPost]
        //public IActionResult Product(TblProduct p)
        //{
        //    db.TblProducts.Add(p);
        //    db.SaveChanges();
        //    ModelState.Clear();
        //    ViewBag.msg = "Product Added Successfully";
        //    ViewData["products"] = db.TblProducts.ToList();
        //    return View();
        //}



        public IActionResult Product1()
        {
            return View();
        }

        public JsonResult GetProducts()       //cannot create instance of jsonresult so create jsonresult here and fetch list into json and display data using javascript on index view.
        {
            List<TblProduct> lst = db.TblProducts.ToList();
            return Json(lst);
        }

        [HttpPost]
        public JsonResult AddNewProduct([FromBody] TblProduct p)
        {
            db.TblProducts.Add(p);
            db.SaveChanges();
            return Json(p);
        }

        public JsonResult GetProductById(int id)
        {
            TblProduct p = db.TblProducts.Find(id);
            return Json(p);
        }

        [HttpPost]
        public JsonResult UpdateProduct([FromBody] TblProduct p)
        {
            db.TblProducts.Update(p);
            db.SaveChanges();
            return Json(p);
        }

        [HttpPost]
        public string DeleteProduct(int id)
        {
            TblProduct p = db.TblProducts.Find(id);
            db.TblProducts.Remove(p);
            db.SaveChanges();
            return "Product Deleted Successfully";
        }
    }
}
