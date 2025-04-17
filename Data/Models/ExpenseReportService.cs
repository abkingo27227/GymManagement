//// Services/ExpenseReportService.cs
//using GymManagement.Models;
//using GymManagement.Models.Repository.IRepositry;
//using System;
//using System.Collections.Generic;
//using System.Threading.Tasks;

//namespace GymManagement.Services
//{
//    public class ExpenseReportService
//    {
//        private readonly IExpenseRepository _expenseRepository;
//        private readonly IExpenseCategoryRepository _categoryRepository;

//        public ExpenseReportService(
//            IExpenseRepository expenseRepository,
//            IExpenseCategoryRepository categoryRepository)
//        {
//            _expenseRepository = expenseRepository;
//            _categoryRepository = categoryRepository;
//        }

//        public async Task<decimal> GetMonthlyExpensesAsync(int year, int month)
//        {
//            var startDate = new DateTime(year, month, 1);
//            var endDate = startDate.AddMonths(1).AddDays(-1);
//            return await _expenseRepository.GetTotalExpensesByDateRangeAsync(startDate, endDate);
//        }

//        public async Task<Dictionary<string, decimal>> GetExpensesByCategoryAsync(DateTime startDate, DateTime endDate)
//        {
//            var result = new Dictionary<string, decimal>();
//            var categories = await _categoryRepository.GetActiveCategoriesAsync();
//            var expenses = await _expenseRepository.GetExpensesByDateRangeAsync(startDate, endDate);

//            foreach (var category in categories)
//            {
//                var categoryExpenses = expenses
//                    .Where(e => e.ExpenseCategoryId == category.Id && e.Status == ExpenseStatus.Approved)
//                    .Sum(e => e.Amount);

//                result.Add(category.Name, categoryExpenses);
//            }

//            return result;
//        }

//        public async Task<FinancialSummary> GetFinancialSummaryAsync(DateTime startDate, DateTime endDate)
//        {
//            var totalExpenses = await _expenseRepository.GetTotalExpensesByDateRangeAsync(startDate, endDate);
//            // You would need to add a similar method for income (from payments)
//            // var totalIncome = await _paymentRepository.GetTotalPaymentsByDateRangeAsync(startDate, endDate);

//            return new FinancialSummary
//            {
//                TotalExpenses = totalExpenses,
//                // TotalIncome = totalIncome,
//                // NetProfit = totalIncome - totalExpenses
//            };
//        }
//    }

//    public class FinancialSummary
//    {
//        public decimal TotalExpenses { get; set; }
//        public decimal TotalIncome { get; set; }
//        public decimal NetProfit { get; set; }
//    }
//}