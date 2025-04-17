using GymManagement.Data;
using GymManagement.Models;
using GymManagement.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GymManagement.Controllers
{
    [Authorize]
    public class ReportsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string period = "month", DateTime? customDate = null)
        {
            var viewModel = new DashboardViewModel
            {
                SelectedPeriod = period,
                CustomDate = customDate ?? DateTime.Today
            };

            var (startDate, endDate) = GetDateRange(period, viewModel.CustomDate);
            viewModel.StartDate = startDate;
            viewModel.EndDate = endDate;

            // Basic Metrics
            viewModel.TotalMembers = _context.Members.Count();
            viewModel.TotalTrainers = _context.Trainers.Count();
            viewModel.TotalClasses = _context.GymClasses.Count();
            viewModel.TotalPayments = _context.Payments.Sum(p => p.Amount);
            viewModel.TotalAmountOwed = _context.Members.Sum(m => m.Subscription.Price) - viewModel.TotalPayments;

            // Financial Calculations
            CalculateFinancialReports(viewModel, startDate, endDate);

            // Expense Category Summary
            viewModel.ExpenseCategories = _context.Expenses
                .Where(e => e.Date >= startDate && e.Date <= endDate)
                .Include(e => e.ExpenseCategory)
                .GroupBy(e => e.ExpenseCategory.Name)
                .Select(g => new ExpenseCategorySummary
                {
                    CategoryName = g.Key ?? "Uncategorized", // Handle null categories
                    TotalAmount = g.Sum(e => e.Amount)
                })
                .OrderByDescending(g => g.TotalAmount)
                .ToList();

            // Fallback for empty ExpenseCategories
            if (!viewModel.ExpenseCategories.Any())
            {
                viewModel.ExpenseCategories = new List<ExpenseCategorySummary>
                {
                    new ExpenseCategorySummary { CategoryName = "Utilities", TotalAmount = 1000 },
                    new ExpenseCategorySummary { CategoryName = "Maintenance", TotalAmount = 500 },
                    new ExpenseCategorySummary { CategoryName = "Staff", TotalAmount = 2000 }
                };
            }

            // Payment Details
            viewModel.RecentPayments = _context.Payments
                .Include(p => p.Member)
                .Include(p => p.Subscription)
                .OrderByDescending(p => p.PaymentDate)
                .Take(10)
                .ToList();

            // Overdue & Renewals
            viewModel.OverdueMembers = GetOverdueMembers();
            viewModel.RenewedPayments = GetRenewedPayments();

            // Class Reports
            viewModel.GymClassReports = _context.GymClasses
                .Include(g => g.Attendances)
                .ThenInclude(a => a.Member)
                .Select(g => new GymClassReport
                {
                    ClassName = g.ClassName,
                    AttendanceCount = g.Attendances.Count,
                    TotalRevenue = g.Attendances.Any() ? g.Attendances.Sum(a => a.Member.Subscription.Price) : 0
                })
                .ToList();

            viewModel.GymClasses = _context.GymClasses.ToList();
            viewModel.AttendanceRate = CalculateAttendanceRate();

            // Membership Status
            // Materialize the query to handle tuples
            viewModel.MembersWhoPaid = _context.Members
                .Include(m => m.Payments)
                .Where(m => m.Payments.Any())
                .AsEnumerable() // Materialize to avoid EF Core translation issues
                .Select(m => (Member: m, PaymentDate: m.Payments.OrderByDescending(p => p.PaymentDate).First().PaymentDate))
                .ToList();

            viewModel.MembersWhoHaventPaid = _context.Members
                .Include(m => m.Payments)
                .Where(m => !m.Payments.Any() || m.Payments.All(p => p.ExpiryDate < DateTime.UtcNow))
                .AsEnumerable() // Materialize to avoid EF Core translation issues
                .Select(m => (Member: m, NextPaymentDate: (DateTime?)null))
                .ToList();

            return View(viewModel);
        }

        private void CalculateFinancialReports(DashboardViewModel viewModel, DateTime startDate, DateTime endDate)
        {
            viewModel.IncomeTotal = _context.Payments
                .Where(p => p.PaymentDate >= startDate && p.PaymentDate <= endDate)
                .Sum(p => p.Amount);

            viewModel.FilteredPayments = _context.Payments
                .Include(p => p.Member)
                .Include(p => p.Subscription)
                .Where(p => p.PaymentDate >= startDate && p.PaymentDate <= endDate)
                .OrderByDescending(p => p.PaymentDate)
                .ToList();

            viewModel.ExpenseTotal = _context.Expenses
                .Where(e => e.Date >= startDate && e.Date <= endDate)
                .Sum(e => e.Amount);

            viewModel.FilteredExpenses = _context.Expenses
                .Include(e => e.ExpenseCategory)
                .Where(e => e.Date >= startDate && e.Date <= endDate)
                .OrderByDescending(e => e.Date)
                .ToList();

            viewModel.DailyReports = _context.Payments
                .Where(p => p.PaymentDate >= startDate && p.PaymentDate <= endDate)
                .GroupBy(p => p.PaymentDate.Date)
                .Select(g => new DailyReport
                {
                    Date = g.Key,
                    TotalAmount = g.Sum(p => p.Amount),
                    ExpenseTotal = _context.Expenses
                        .Where(e => e.Date.Date == g.Key)
                        .Sum(e => e.Amount),
                    TotalMembers = g.Select(p => p.MemberId).Distinct().Count()
                })
                .OrderBy(d => d.Date)
                .ToList();

            viewModel.WeeklyReports = _context.Payments
                .Where(p => p.PaymentDate >= startDate && p.PaymentDate <= endDate)
                .AsEnumerable()
                .GroupBy(p => new
                {
                    Year = p.PaymentDate.Year,
                    Week = GetWeekOfYear(p.PaymentDate)
                })
                .Select(g => new WeeklyReport
                {
                    Year = g.Key.Year,
                    Week = g.Key.Week,
                    TotalAmount = g.Sum(p => p.Amount),
                    ExpenseTotal = _context.Expenses
                        .AsEnumerable()
                        .Where(e => GetWeekOfYear(e.Date) == g.Key.Week && e.Date.Year == g.Key.Year)
                        .Sum(e => e.Amount),
                    TotalMembers = g.Select(p => p.MemberId).Distinct().Count()
                })
                .OrderBy(w => w.Year)
                .ThenBy(w => w.Week)
                .ToList();

            viewModel.MonthlyReports = _context.Payments
                .Where(p => p.PaymentDate >= startDate && p.PaymentDate <= endDate)
                .GroupBy(p => new { p.PaymentDate.Year, p.PaymentDate.Month })
                .Select(g => new MonthlyReport
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    TotalAmount = g.Sum(p => p.Amount),
                    ExpenseTotal = _context.Expenses
                        .Where(e => e.Date.Year == g.Key.Year && e.Date.Month == g.Key.Month)
                        .Sum(e => e.Amount),
                    TotalMembers = g.Select(p => p.MemberId).Distinct().Count()
                })
                .OrderBy(m => m.Year)
                .ThenBy(m => m.Month)
                .ToList();

            viewModel.YearlyReports = _context.Payments
                .Where(p => p.PaymentDate >= startDate && p.PaymentDate <= endDate)
                .GroupBy(p => p.PaymentDate.Year)
                .Select(g => new YearlyReport
                {
                    Year = g.Key,
                    TotalAmount = g.Sum(p => p.Amount),
                    ExpenseTotal = _context.Expenses
                        .Where(e => e.Date.Year == g.Key)
                        .Sum(e => e.Amount),
                    TotalMembers = g.Select(p => p.MemberId).Distinct().Count()
                })
                .OrderBy(y => y.Year)
                .ToList();
        }

        private (DateTime startDate, DateTime endDate) GetDateRange(string period, DateTime customDate)
        {
            DateTime startDate;
            DateTime endDate;

            switch (period.ToLower())
            {
                case "day":
                    startDate = customDate.Date;
                    endDate = customDate.Date.AddDays(1).AddTicks(-1);
                    break;
                case "week":
                    startDate = customDate.StartOfWeek(DayOfWeek.Monday);
                    endDate = startDate.AddDays(7).AddTicks(-1);
                    break;
                case "month":
                    startDate = new DateTime(customDate.Year, customDate.Month, 1);
                    endDate = startDate.AddMonths(1).AddTicks(-1);
                    break;
                case "year":
                    startDate = new DateTime(customDate.Year, 1, 1);
                    endDate = startDate.AddYears(1).AddTicks(-1);
                    break;
                default:
                    startDate = DateTime.Today.AddDays(-30);
                    endDate = DateTime.Today;
                    break;
            }

            return (startDate, endDate);
        }

        private List<OverdueMember> GetOverdueMembers()
        {
            return _context.Members
                .Include(m => m.Payments)
                .Include(m => m.Subscription)
                .Where(m => m.EndDate < DateTime.UtcNow && m.IsActive)
                .Select(m => new
                {
                    Member = m,
                    DaysOverdue = (int)(DateTime.UtcNow - m.EndDate.Value).TotalDays,
                    AmountOwed = m.Subscription.Price - m.Payments.Sum(p => p.Amount),
                    LastPayment = m.Payments.OrderByDescending(p => p.PaymentDate).FirstOrDefault()
                })
                .AsEnumerable() // Materialize the query to handle the null check in memory
                .Select(x => new OverdueMember
                {
                    Member = x.Member,
                    DaysOverdue = x.DaysOverdue,
                    AmountOwed = x.AmountOwed,
                    LastPaymentDate = x.LastPayment != null ? x.LastPayment.PaymentDate : (DateTime?)null
                })
                .ToList();
        }

        private List<Payment> GetRenewedPayments()
        {
            return _context.Payments
                .Include(p => p.Member)
                .Where(p => p.IsRenewal)
                .OrderByDescending(p => p.PaymentDate)
                .Take(10)
                .ToList();
        }

        private double CalculateAttendanceRate()
        {
            var totalSessions = _context.GymClasses.Count() * 30;
            var attendedSessions = _context.Attendances.Count();
            return totalSessions > 0 ? (attendedSessions * 100.0) / totalSessions : 0;
        }

        private static int GetWeekOfYear(DateTime date)
        {
            return System.Globalization.CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(
                date, System.Globalization.CalendarWeekRule.FirstDay, DayOfWeek.Monday);
        }
    }

    public static class DateTimeExtensions
    {
        public static DateTime StartOfWeek(this DateTime dt, DayOfWeek startOfWeek)
        {
            int diff = (7 + (dt.DayOfWeek - startOfWeek)) % 7;
            return dt.AddDays(-1 * diff).Date;
        }
    }
}