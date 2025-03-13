using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Controllers
{
    public class ManagerController : Controller
    {
        public IActionResult Dashboard()
        {
            return View(); // Manager Dashboard
        }
    }
}
