using CoreMvcInventoryManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace CoreMvcInventoryManagementSystem.Controllers
{
    public class InvoiceController : Controller
    {
        CoreMvcInvoiceDbContext db;

        public InvoiceController(CoreMvcInvoiceDbContext db)
        {
            this.db = db;
        }

        public IActionResult Invoice()
        {
            ViewData["invoices"] = GetAllCustomers();
            return View();
        }

        public JsonResult GetCustomers()
        {
            List<TblCustomer> customers = db.TblCustomers.ToList();
            return Json(customers);
        }

        public JsonResult GetProducts()
        {
            List<TblProduct> products = db.TblProducts.ToList();
            return Json(products);
        }


        //[HttpPost]
        //public string AddInvoice([FromBody] TblInvoiceDetail invoice)
        //{
        //    db.TblInvoiceDetails.Add(invoice);
        //    db.SaveChanges();

        //    foreach (TblInvoiceProduct p in invoice.TblInvoiceProducts.ToList())
        //    {
        //        p.InvoiceId = invoice.InvoiceId;
        //        db.TblInvoiceProducts.Add(p);

        //        var product=db.TblProducts.Find(p.ProductId);
        //        if(product != null && p.Quantity.HasValue)
        //        {
        //            product.StockQuantity-=p.Quantity.Value;
        //        }
        //    }
        //    db.SaveChanges();
        //    return "Invoice Added Successfully";
        //}

        [HttpPost]
        public async Task<IActionResult> AddInvoice([FromBody] TblInvoiceDetail invoice)
        {
            // ── 1. INPUT VALIDATION ──────────────────────────────────────────────
            if (invoice == null)
                return BadRequest(new { success = false, message = "Invalid request data." });

            if (invoice.CustomerId == null || invoice.CustomerId == 0)
                return BadRequest(new { success = false, message = "Customer is required." });

            if (invoice.TblInvoiceProducts == null || !invoice.TblInvoiceProducts.Any())
                return BadRequest(new { success = false, message = "At least one product is required." });

            if (invoice.InvoiceDate == null)
                return BadRequest(new { success = false, message = "Invoice date is required." });

            // ── 2. USE TRANSACTION FOR DATA SAFETY ──────────────────────────────
            using var transaction = await db.Database.BeginTransactionAsync();

            try
            {
                decimal grandTotal = 0;

                // ── 3. VALIDATE STOCK BEFORE DOING ANYTHING ─────────────────────
                foreach (TblInvoiceProduct item in invoice.TblInvoiceProducts)
                {
                    if (item.ProductId == null || item.Quantity == null || item.Quantity <= 0)
                        return BadRequest(new { success = false, message = "Invalid product or quantity." });

                    TblProduct product = await db.TblProducts.FindAsync(item.ProductId);

                    if (product == null)
                        return BadRequest(new { success = false, message = $"Product ID {item.ProductId} not found." });

                    if (product.StockQuantity < item.Quantity)
                        return BadRequest(new
                        {
                            success = false,
                            message = $"Insufficient stock for '{product.ProductName}'. Available: {product.StockQuantity}, Requested: {item.Quantity}"
                        });
                }

                // ── 4. CREATE NEW INVOICE (always new — each submit = new invoice) 
                TblInvoiceDetail newInvoice = new TblInvoiceDetail
                {
                    CustomerId = invoice.CustomerId,
                    InvoiceDate = invoice.InvoiceDate,
                    TotalAmount = 0,    // will update after calculation
                    Status = "Pending"
                };

                db.TblInvoiceDetails.Add(newInvoice);
                await db.SaveChangesAsync(); // generates InvoiceId

                // ── 5. ADD PRODUCTS + CALCULATE TOTAL + DEDUCT STOCK ────────────
                foreach (TblInvoiceProduct item in invoice.TblInvoiceProducts)
                {
                    TblProduct product = await db.TblProducts.FindAsync(item.ProductId);

                    decimal rate = (decimal)(product.Rate ?? 0);
                    decimal gstPct = (decimal)(product.Gst ?? 0);
                    int qty = item.Quantity ?? 0;

                    // Formula: Total = (Rate × Qty) + GST Amount
                    decimal lineTotal = (rate * qty) + (rate * qty * gstPct / 100);
                    grandTotal += lineTotal;

                    // Add invoice product row
                    TblInvoiceProduct invoiceProduct = new TblInvoiceProduct
                    {
                        InvoiceId = newInvoice.InvoiceId,
                        ProductId = item.ProductId,
                        Quantity = qty
                    };
                    db.TblInvoiceProducts.Add(invoiceProduct);

                    // Deduct stock safely
                    product.StockQuantity -= qty;
                }

                // ── 6. SAVE GRAND TOTAL ──────────────────────────────────────────
                newInvoice.TotalAmount = (int)Math.Round(grandTotal); // keep decimal if column allows
                await db.SaveChangesAsync();

                // ── 7. COMMIT TRANSACTION ────────────────────────────────────────
                await transaction.CommitAsync();

                return Ok(new
                {
                    success = true,
                    message = "Invoice created successfully.",
                    invoiceId = newInvoice.InvoiceId,
                    grandTotal = grandTotal
                });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new
                {
                    success = false,
                    message = "Something went wrong. Invoice not saved.",
                    error = ex.Message
                });
            }
        }

        public List<TblCustomer> GetAllCustomers()
        {
            List<TblCustomer> lst = new List<TblCustomer>();
            foreach (TblCustomer t in db.TblCustomers.ToList())
            {
                List<TblInvoiceDetail> details = db.TblInvoiceDetails.Where(x => x.CustomerId.Equals(t.CustomerId)).ToList();
                foreach(var detail in details)
                {
                    detail.TblInvoiceProducts = db.TblInvoiceProducts.Where(x => x.InvoiceId.Equals(detail.InvoiceId)).ToList();
                    foreach(var prod in detail.TblInvoiceProducts)
                    {
                        prod.Product = db.TblProducts.Find(prod.ProductId);
                    }
                }
                t.TblInvoiceDetails = details;
                lst.Add(t);
            }
            return lst;
        }
    }
}
