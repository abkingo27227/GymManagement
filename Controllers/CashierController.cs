using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Controllers
{
    public class CashierController : Controller
    {
        // GET: /Cashier/Dashboard
        public IActionResult Dashboard()
        {
            return View(); // Create a Dashboard.cshtml view in Views/Cashier
        }
    }
}
