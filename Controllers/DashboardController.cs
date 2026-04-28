using Microsoft.AspNetCore.Mvc;

namespace CoreMvcInventoryManagementSystem.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Dashboard()
        {
            return View();
        }
    }
}
