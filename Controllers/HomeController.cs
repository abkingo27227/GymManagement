using GymManagement.Data;
using GymManagement.Models;
using GymManagement.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GymManagement.Controllers
{
    [Authorize]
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
            // Recent payments
            var recentPayments = _context.Payments
                .Include(p => p.Member)
                .Include(p => p.Subscription)
                .OrderByDescending(p => p.PaymentDate)
                .Take(10)
                .ToList();

            // Total payments received
            var totalPayments = _context.Payments
                .Include(p => p.Subscription)
                .Sum(p => p.Subscription != null ? p.Subscription.Price : 0);

            // Calculate total amount owed (Total Subscription Fees - Total Paid Amount)
            var totalSubscriptionFees = _context.Members
                .Where(m => m.SubscriptionId != null)
                .Sum(m => m.Subscription.Price);

            var totalPaidAmount = _context.Payments
                .Include(p => p.Subscription)
                .Sum(p => p.Subscription.Price);

            var totalAmountOwed = totalSubscriptionFees - totalPaidAmount;

            // Get members who have made payments with their payment dates
            var membersWithPayments = _context.Payments
                .Include(p => p.Member)
                .Select(p => new { p.Member, p.PaymentDate })
                .Distinct()
                .ToList();

            // Get all members
            var allMembers = _context.Members
                .Include(m => m.Subscription) // Include subscription details
                .ToList();

            // Identify members who have paid and those who haven't
            var membersWhoPaid = membersWithPayments
                .Select(m => (m.Member, m.PaymentDate))
                .ToList();

            var membersWhoHaventPaid = allMembers
                .Where(m => !membersWithPayments.Any(p => p.Member.Id == m.Id))
                .Select(m => (m, CalculateNextPaymentDate(m))) // Calculate next payment date
                .ToList();

            // Calculate monthly payments
            var monthlyPayments = _context.Payments
                .Include(p => p.Subscription)
                .AsEnumerable()
                .GroupBy(p => new { p.PaymentDate.Year, p.PaymentDate.Month })
                .Select(g => new MonthlyPayment
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    TotalAmount = g.Sum(p => p.Subscription.Price)
                })
                .OrderBy(mp => mp.Year)
                .ThenBy(mp => mp.Month)
                .ToList();

            var viewModel = new DashboardViewModel
            {
                TotalMembers = allMembers.Count(),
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
                    .ToList(),
                MembersWhoPaid = membersWhoPaid,
                MembersWhoHaventPaid = membersWhoHaventPaid,
                MonthlyPayments = monthlyPayments
            };

            return View(viewModel);
        }

        // Helper method to calculate the next payment date
        private DateTime? CalculateNextPaymentDate(Member member)
        {
            if (member.Subscription == null || member.JoinDate == null)
                return null;

            // Calculate the next payment date based on subscription duration
            return member.JoinDate.AddMonths(member.Subscription.DurationInMonths);
        }
    }
}