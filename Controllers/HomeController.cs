using GymManagement.Data;
using GymManagement.Models;
using GymManagement.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Linq;

namespace GymManagement.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            var recentPayments = _context.Payments
                .Include(p => p.Member)
                .Include(p => p.Subscription)
                .OrderByDescending(p => p.PaymentDate)
                .Take(10)
                .ToList();

            // Total payments received
            var totalPayments = recentPayments.Sum(p => p.Subscription?.Price ?? 0);

            // Calculate total amount owed (Total Subscription Fees - Total Paid Amount)
            var totalSubscriptionFees = _context.Members
                .Where(m => m.SubscriptionId != null)
                .Sum(m => m.Subscription.Price);

            var totalPaidAmount = _context.Payments
                .Include(p => p.Subscription)
                .Sum(p => p.Subscription.Price);

            var totalAmountOwed = totalSubscriptionFees - totalPaidAmount;

            var viewModel = new DashboardViewModel
            {
                TotalMembers = _context.Members.Count(),
                TotalTrainers = _context.Trainers.Count(),
                TotalClasses = _context.GymClasses.Count(),
                TotalPayments = totalPayments,
                TotalAmountOwed = totalAmountOwed,
                RecentPayments = recentPayments,
                RecentAttendances = _context.Attendances
                    .Include(a => a.Member)
                    .Include(a => a.GymClass)
                    .OrderByDescending(a => a.AttendanceDate)
                    .Take(10)
                    .ToList()
            };

            return View(viewModel);
        }
    }
}
