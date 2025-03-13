using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Dashboard()
        {
            return View(); // Admin Dashboard
        }
    }
}
