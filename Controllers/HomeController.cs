using GymManagement.Data;
using GymManagement.Models;
using GymManagement.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Globalization;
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

            // Total payments received (handle null Subscription)
            var totalPayments = _context.Payments
                .Include(p => p.Subscription)
                .Sum(p => p.Subscription != null ? p.Subscription.Price : 0);

            // Calculate total amount owed (Total Subscription Fees - Total Paid Amount)
            var totalSubscriptionFees = _context.Members
                .Where(m => m.SubscriptionId != null)
                .Sum(m => m.Subscription != null ? m.Subscription.Price : 0);

            var totalPaidAmount = _context.Payments
                .Include(p => p.Subscription)
                .Sum(p => p.Subscription != null ? p.Subscription.Price : 0);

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

            // Calculate monthly payments (handle null Subscription)
            var monthlyPayments = _context.Payments
                .Include(p => p.Subscription)
                .AsEnumerable()
                .GroupBy(p => new { p.PaymentDate.Year, p.PaymentDate.Month })
                .Select(g => new MonthlyPayment
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    TotalAmount = g.Sum(p => p.Subscription != null ? p.Subscription.Price : 0) // Handle null Subscription
                })
                .OrderBy(mp => mp.Year)
                .ThenBy(mp => mp.Month)
                .ToList();

            // Calculate Yearly Reports with TotalMembers
            var yearlyReports = CalculateYearlyReports();

            // Calculate Monthly Reports with TotalMembers
            var monthlyReports = CalculateMonthlyReports();

            // Calculate Weekly Reports with TotalMembers
            var weeklyReports = CalculateWeeklyReports();

            // Calculate Daily Reports with TotalMembers
            var dailyReports = CalculateDailyReports();

            // Calculate member payment info (handle null Subscription)
            var memberPaymentInfos = _context.Members
                .Include(m => m.Subscription)
                .Select(m => new MemberPaymentInfo
                {
                    MemberName = m.FullName,
                    TotalPaid = _context.Payments
                        .Where(p => p.MemberId == m.Id)
                        .Sum(p => p.Subscription != null ? (decimal?)p.Subscription.Price : 0) ?? 0, // Handle null case

                    TotalOwed = (m.Subscription != null ? m.Subscription.Price : 0) -
                        (_context.Payments
                            .Where(p => p.MemberId == m.Id)
                            .Sum(p => p.Subscription != null ? (decimal?)p.Subscription.Price : 0) ?? 0) // Handle null case
                })
                .ToList();

            // Create the view model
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
                MonthlyPayments = monthlyPayments,
                YearlyReports = yearlyReports,
                MonthlyReports = monthlyReports,
                WeeklyReports = weeklyReports,
                DailyReports = dailyReports,
                MemberPaymentInfos = memberPaymentInfos
            };

            return View(viewModel);
        }

        private List<YearlyReport> CalculateYearlyReports()
        {
            var paymentYears = _context.Payments.Select(p => p.PaymentDate.Year).Distinct().ToList();
            var memberYears = _context.Members.Select(m => m.JoinDate.Year).Distinct().ToList();
            var allYears = paymentYears.Union(memberYears).Distinct().OrderBy(y => y).ToList();

            var yearlyReports = new List<YearlyReport>();
            foreach (var year in allYears)
            {
                var totalAmount = _context.Payments
                    .Where(p => p.PaymentDate.Year == year)
                    .Include(p => p.Subscription)
                    .Sum(p => p.Subscription != null ? p.Subscription.Price : 0);

                var totalMembers = _context.Members
                    .Count(m => m.JoinDate.Year == year);

                yearlyReports.Add(new YearlyReport
                {
                    Year = year,
                    TotalAmount = totalAmount,
                    TotalMembers = totalMembers
                });
            }

            return yearlyReports.OrderBy(yr => yr.Year).ToList();
        }

        private List<MonthlyReport> CalculateMonthlyReports()
        {
            var paymentMonths = _context.Payments
                .Select(p => new { p.PaymentDate.Year, p.PaymentDate.Month })
                .Distinct()
                .ToList();

            var memberMonths = _context.Members
                .Select(m => new { m.JoinDate.Year, m.JoinDate.Month })
                .Distinct()
                .ToList();

            var allMonths = paymentMonths.Union(memberMonths)
                .Distinct()
                .OrderBy(m => m.Year)
                .ThenBy(m => m.Month)
                .ToList();

            var monthlyReports = new List<MonthlyReport>();
            foreach (var month in allMonths)
            {
                var totalAmount = _context.Payments
                    .Where(p => p.PaymentDate.Year == month.Year && p.PaymentDate.Month == month.Month)
                    .Include(p => p.Subscription)
                    .Sum(p => p.Subscription != null ? p.Subscription.Price : 0);

                var totalMembers = _context.Members
                    .Count(m => m.JoinDate.Year == month.Year && m.JoinDate.Month == month.Month);

                monthlyReports.Add(new MonthlyReport
                {
                    Year = month.Year,
                    Month = month.Month,
                    TotalAmount = totalAmount,
                    TotalMembers = totalMembers
                });
            }

            return monthlyReports.OrderBy(mr => mr.Year).ThenBy(mr => mr.Month).ToList();
        }

        private List<WeeklyReport> CalculateWeeklyReports()
        {
            var paymentWeeks = _context.Payments
                .AsEnumerable()
                .Select(p => new
                {
                    Year = p.PaymentDate.Year,
                    Week = CultureInfo.InvariantCulture.Calendar.GetWeekOfYear(p.PaymentDate, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday)
                })
                .Distinct()
                .ToList();

            var memberWeeks = _context.Members
                .AsEnumerable()
                .Select(m => new
                {
                    Year = m.JoinDate.Year,
                    Week = CultureInfo.InvariantCulture.Calendar.GetWeekOfYear(m.JoinDate, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday)
                })
                .Distinct()
                .ToList();

            var allWeeks = paymentWeeks.Union(memberWeeks)
                .Distinct()
                .OrderBy(w => w.Year)
                .ThenBy(w => w.Week)
                .ToList();

            var weeklyReports = new List<WeeklyReport>();
            foreach (var week in allWeeks)
            {
                var totalAmount = _context.Payments
                    .AsEnumerable()
                    .Where(p =>
                    {
                        var paymentWeek = CultureInfo.InvariantCulture.Calendar.GetWeekOfYear(p.PaymentDate, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
                        return p.PaymentDate.Year == week.Year && paymentWeek == week.Week;
                    })
                    .Sum(p => p.Subscription?.Price ?? 0);

                var totalMembers = _context.Members
                    .AsEnumerable()
                    .Count(m =>
                    {
                        var joinWeek = CultureInfo.InvariantCulture.Calendar.GetWeekOfYear(m.JoinDate, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
                        return m.JoinDate.Year == week.Year && joinWeek == week.Week;
                    });

                weeklyReports.Add(new WeeklyReport
                {
                    Year = week.Year,
                    Week = week.Week,
                    TotalAmount = totalAmount,
                    TotalMembers = totalMembers
                });
            }

            return weeklyReports.OrderBy(wr => wr.Year).ThenBy(wr => wr.Week).ToList();
        }

        private List<DailyReport> CalculateDailyReports()
        {
            var paymentDates = _context.Payments.Select(p => p.PaymentDate.Date).Distinct().ToList();
            var memberDates = _context.Members.Select(m => m.JoinDate.Date).Distinct().ToList();
            var allDates = paymentDates.Union(memberDates).Distinct().OrderBy(d => d).ToList();

            var dailyReports = new List<DailyReport>();
            foreach (var date in allDates)
            {
                var totalAmount = _context.Payments
                    .Where(p => p.PaymentDate.Date == date)
                    .Include(p => p.Subscription)
                    .Sum(p => p.Subscription != null ? p.Subscription.Price : 0);

                var totalMembers = _context.Members
                    .Count(m => m.JoinDate.Date == date);

                dailyReports.Add(new DailyReport
                {
                    Date = date,
                    TotalAmount = totalAmount,
                    TotalMembers = totalMembers
                });
            }

            return dailyReports.OrderBy(dr => dr.Date).ToList();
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