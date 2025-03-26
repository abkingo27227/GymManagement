using System;
using System.Collections.Generic;

namespace GymManagement.Models
{
    public class FinancialSummaryReport
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal TotalRevenue { get; set; }
        public Dictionary<string, decimal> RevenueBySubscriptionType { get; set; }
        public Dictionary<string, decimal> MonthlyRevenueTrend { get; set; }
        public Dictionary<string, int> PaymentMethodDistribution { get; set; }
        public int RenewalCount { get; set; }
        public IEnumerable<Payment> UpcomingExpirations { get; set; }
    }

    public class MembershipReport
    {
        public int TotalActiveMembers { get; set; }
        public int NewMembers { get; set; }
        public Dictionary<string, int> MembersBySubscriptionType { get; set; }
        public Dictionary<string, int> GenderDistribution { get; set; }
        public Dictionary<string, int> NewMembersByMonth { get; set; }
        public int MembersWithTrainers { get; set; }
        public int MembersWithoutTrainers { get; set; }
    }

    public class SubscriptionExpirationReport
    {
        public DateTime ReportDate { get; set; }
        public IEnumerable<Payment> ExpiringThisWeek { get; set; }
        public IEnumerable<Payment> ExpiringThisMonth { get; set; }
        public IEnumerable<Payment> RecentlyExpired { get; set; }
    }
    public class ExpenseSummaryReport
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal TotalExpenses { get; set; }
        public Dictionary<string, decimal> ExpensesByCategory { get; set; }
        public Dictionary<string, decimal> MonthlyExpenseTrend { get; set; }
        public Dictionary<string, decimal> ExpensesByUser { get; set; }
        //public IEnumerable<ExpenseAction> LargeExpenses { get; set; }
    }

    public class ExpenseCategoryAnalysis
    {
        public string CategoryName { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal PercentageOfTotal { get; set; }
        public int TransactionCount { get; set; }
        public decimal AverageAmount { get; set; }
    }
}