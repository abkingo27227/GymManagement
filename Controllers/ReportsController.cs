//using GymManagement.Models;
//using GymManagement.Models.Repository.IRepositry;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using System;
//using System.Threading.Tasks;

//namespace GymManagement.Controllers
//{
//    [Authorize(Roles = "Admin,Manager")]
//    public class ReportsController : Controller
//    {
//        private readonly IPaymentRepository _paymentRepo;
//        private readonly IMemberRepository _memberRepo;
//        private readonly IExpenseActionRepository _expenseRepo;
//        private readonly IExpenseCategoryRepository _expenseCategoryRepo;

//        public ReportsController(
//            IPaymentRepository paymentRepo,
//            IExpenseActionRepository expenseRepo,
//IExpenseCategoryRepository expenseCategoryRepo,
//            IMemberRepository memberRepo)
//        {
//            _paymentRepo = paymentRepo;
//            _memberRepo = memberRepo;
//            _expenseRepo = expenseRepo;
//            _expenseCategoryRepo = expenseCategoryRepo;
//        }

//        public IActionResult Index()
//        {
//            return View();
//        }

//        public async Task<IActionResult> FinancialSummary(DateTime? startDate, DateTime? endDate)
//        {
//            // Default to current month if no dates specified
//            startDate ??= new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);
//            endDate ??= startDate.Value.AddMonths(1).AddDays(-1);

//            var model = new FinancialSummaryReport
//            {
//                StartDate = startDate.Value,
//                EndDate = endDate.Value,
//                TotalRevenue = await _paymentRepo.GetTotalRevenueAsync(startDate.Value, endDate.Value),
//                RevenueBySubscriptionType = await _paymentRepo.GetRevenueBySubscriptionTypeAsync(startDate.Value, endDate.Value),
//                MonthlyRevenueTrend = await _paymentRepo.GetMonthlyRevenueTrendAsync(6),
//                PaymentMethodDistribution = await _paymentRepo.GetPaymentMethodDistributionAsync(startDate.Value, endDate.Value),
//                RenewalCount = await _paymentRepo.GetRenewalCountAsync(startDate.Value, endDate.Value),
//                UpcomingExpirations = await _paymentRepo.GetExpiringPaymentsAsync(
//                    DateTime.UtcNow, DateTime.UtcNow.AddDays(30))
//            };

//            return View(model);
//        }

//        public async Task<IActionResult> MembershipStats()
//        {
//            var model = new MembershipReport
//            {
//                TotalActiveMembers = await _memberRepo.GetActiveMemberCountAsync(),
//                NewMembers = await _memberRepo.GetNewMemberCountAsync(
//                    DateTime.UtcNow.AddMonths(-1), DateTime.UtcNow),
//                MembersBySubscriptionType = await _memberRepo.GetMembersBySubscriptionTypeAsync(),
//                GenderDistribution = await _memberRepo.GetGenderDistributionAsync(),
//                NewMembersByMonth = await _memberRepo.GetNewMembersByMonthAsync(
//                    DateTime.UtcNow.AddMonths(-6), DateTime.UtcNow),
//                MembersWithTrainers = await _memberRepo.GetMembersWithTrainerCountAsync(),
//                MembersWithoutTrainers = await _memberRepo.GetActiveMemberCountAsync() -
//                                       await _memberRepo.GetMembersWithTrainerCountAsync()
//            };

//            return View(model);
//        }

//        public async Task<IActionResult> SubscriptionExpirations()
//        {
//            var now = DateTime.UtcNow;
//            var model = new SubscriptionExpirationReport
//            {
//                ReportDate = now,
//                ExpiringThisWeek = await _paymentRepo.GetExpiringPaymentsAsync(
//                    now, now.AddDays(7)),
//                ExpiringThisMonth = await _paymentRepo.GetExpiringPaymentsAsync(
//                    now.AddDays(7), now.AddMonths(1)),
//                RecentlyExpired = await _paymentRepo.GetExpiringPaymentsAsync(
//                    now.AddDays(-30), now)
//            };

//            return View(model);
//        }

//        [HttpPost]
//        public async Task<IActionResult> ExportFinancialReport(DateTime startDate, DateTime endDate, string format)
//        {
//            var data = new FinancialSummaryReport
//            {
//                StartDate = startDate,
//                EndDate = endDate,
//                TotalRevenue = await _paymentRepo.GetTotalRevenueAsync(startDate, endDate),
//                RevenueBySubscriptionType = await _paymentRepo.GetRevenueBySubscriptionTypeAsync(startDate, endDate),
//                PaymentMethodDistribution = await _paymentRepo.GetPaymentMethodDistributionAsync(startDate, endDate)
//            };

//            if (format.ToLower() == "excel")
//            {
//                return File(new byte[0],
//                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
//                    $"FinancialReport_{DateTime.UtcNow:yyyyMMdd}.xlsx");
//            }
//            else
//            {
//                return File(new byte[0], "application/pdf",
//                    $"FinancialReport_{DateTime.UtcNow:yyyyMMdd}.pdf");
//            }
//        }

//        public async Task<IActionResult> ExpenseSummary(DateTime? startDate, DateTime? endDate)
//        {
//            // Default to current month if no dates specified
//            startDate ??= new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);
//            endDate ??= startDate.Value.AddMonths(1).AddDays(-1);

//            var model = new ExpenseSummaryReport
//            {
//                StartDate = startDate.Value,
//                EndDate = endDate.Value,
//                TotalExpenses = await _expenseRepo.GetTotalExpensesAsync(startDate.Value, endDate.Value),
//                ExpensesByCategory = await _expenseRepo.GetExpensesByCategoryAsync(startDate.Value, endDate.Value),
//                MonthlyExpenseTrend = await _expenseRepo.GetMonthlyExpenseTrendAsync(6),
//                ExpensesByUser = await _expenseRepo.GetExpensesByUserAsync(startDate.Value, endDate.Value),
//                LargeExpenses = await _expenseRepo.GetLargeExpensesAsync(500, startDate.Value, endDate.Value)
//            };

//            return View(model);
//        }
//        public async Task<IActionResult> ExpenseCategoryAnalysis(int categoryId, DateTime? startDate, DateTime? endDate)
//        {
//            startDate ??= DateTime.UtcNow.AddMonths(-3);
//            endDate ??= DateTime.UtcNow;

//            var category = await _expenseCategoryRepo.GetFirstOrDefaultAsync(c => c.Id == categoryId);
//            if (category == null)
//            {
//                return NotFound();
//            }

//            var categoryExpenses = await _expenseRepo.GetAllAsync(
//                filter: e => e.CategoryId == categoryId && e.Date >= startDate && e.Date <= endDate,
//                includeProperties: "RecordedBy");

//            var totalExpenses = await _expenseRepo.GetTotalExpensesAsync(startDate.Value, endDate.Value);

//            var model = new ExpenseCategoryAnalysis
//            {
//                CategoryName = category.Name,
//                TotalAmount = categoryExpenses.Sum(e => e.Amount),
//                PercentageOfTotal = totalExpenses > 0 ?
//                    (categoryExpenses.Sum(e => e.Amount) / totalExpenses) * 100 : 0,
//                TransactionCount = categoryExpenses.Count(),
//                AverageAmount = categoryExpenses.Any() ?
//                    categoryExpenses.Average(e => e.Amount) : 0
//            };

//            return View(model);
//        }

//        [HttpPost]
//        public async Task<IActionResult> ExportExpenseReport(DateTime startDate, DateTime endDate, string format)
//        {
//            var data = new ExpenseSummaryReport
//            {
//                StartDate = startDate,
//                EndDate = endDate,
//                TotalExpenses = await _expenseRepo.GetTotalExpensesAsync(startDate, endDate),
//                ExpensesByCategory = await _expenseRepo.GetExpensesByCategoryAsync(startDate, endDate)
//            };

//            if (format.ToLower() == "excel")
//            {
//                return File(new byte[0],
//                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
//                    $"ExpenseReport_{DateTime.UtcNow:yyyyMMdd}.xlsx");
//            }
//            else
//            {
//                return File(new byte[0], "application/pdf",
//                    $"ExpenseReport_{DateTime.UtcNow:yyyyMMdd}.pdf");
//            }
//        }
//    }
//}