using GymManagement.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GymManagement.ViewModels
{
    public class DashboardViewModel
    {
        // Existing properties remain unchanged
        public int TotalMembers { get; set; }
        public int TotalTrainers { get; set; }
        public int TotalClasses { get; set; }
        public decimal TotalPayments { get; set; }
        public decimal TotalAmountOwed { get; set; }

        public List<Payment> RecentPayments { get; set; } = new List<Payment>();
        public List<MemberPaymentInfo> MemberPaymentInfos { get; set; } = new List<MemberPaymentInfo>();
        public List<MonthlyPayment> MonthlyPayments { get; set; }
        public List<Attendance> RecentAttendances { get; set; }

        public List<OverdueMember> OverdueMembers { get; set; } = new List<OverdueMember>();
        public List<Payment> RenewedPayments { get; set; } = new List<Payment>();
        public int RenewedSubscriptions => RenewedPayments.Count;

        public List<GymClassReport> GymClassReports { get; set; } = new List<GymClassReport>();
        public List<GymClass> GymClasses { get; set; } = new List<GymClass>();
        public int TotalClassAttendances => GymClassReports.Sum(g => g.AttendanceCount);
        public double AttendanceRate { get; set; }

        public List<DailyReport> DailyReports { get; set; } = new List<DailyReport>();
        public List<WeeklyReport> WeeklyReports { get; set; } = new List<WeeklyReport>();
        public List<MonthlyReport> MonthlyReports { get; set; } = new List<MonthlyReport>();
        public List<YearlyReport> YearlyReports { get; set; } = new List<YearlyReport>();

        public List<(Member Member, DateTime PaymentDate)> MembersWhoPaid { get; set; } = new List<(Member, DateTime)>();
        public List<(Member Member, DateTime? NextPaymentDate)> MembersWhoHaventPaid { get; set; } = new List<(Member, DateTime?)>();

        // Enhanced Financial Tracking
        [Display(Name = "Report Period")]
        public string SelectedPeriod { get; set; } = "month";
        public List<string> Periods { get; } = new List<string> { "day", "week", "month", "year" };

        [DataType(DataType.Date)]
        public DateTime CustomDate { get; set; } = DateTime.Today;

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal IncomeTotal { get; set; }
        public decimal ExpenseTotal { get; set; }
        public decimal NetProfit => IncomeTotal - ExpenseTotal;
        public List<Payment> FilteredPayments { get; set; } = new List<Payment>();
        public List<Expense> FilteredExpenses { get; set; } = new List<Expense>();

        // New Properties for Financial Visualization
        public decimal AverageDailyIncome => DailyReports.Any() ? DailyReports.Average(r => r.TotalAmount) : 0;
        public decimal AverageDailyExpense => DailyReports.Any() ? DailyReports.Average(r => r.ExpenseTotal) : 0;
        public List<ExpenseCategorySummary> ExpenseCategories { get; set; } = new List<ExpenseCategorySummary>();

        // Added property to check if there is expense data
        public bool HasExpenseData => ExpenseCategories != null && ExpenseCategories.Any();
    }

    public class ExpenseCategorySummary
    {
        public string CategoryName { get; set; }
        public decimal TotalAmount { get; set; }
    }

    // Report Classes (unchanged except for clarity)
    public class YearlyReport
    {
        public int Year { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal ExpenseTotal { get; set; }
        public int TotalMembers { get; set; }
        public decimal NetProfit => TotalAmount - ExpenseTotal;
    }

    public class MonthlyReport
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal ExpenseTotal { get; set; }
        public int TotalMembers { get; set; }
        public decimal NetProfit => TotalAmount - ExpenseTotal;
    }

    public class WeeklyReport
    {
        public int Year { get; set; }
        public int Week { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal ExpenseTotal { get; set; }
        public int TotalMembers { get; set; }
        public decimal NetProfit => TotalAmount - ExpenseTotal;
    }

    public class DailyReport
    {
        public DateTime Date { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal ExpenseTotal { get; set; }
        public int TotalMembers { get; set; }
        public decimal NetProfit => TotalAmount - ExpenseTotal;
    }

    public class OverdueMember
    {
        public Member Member { get; set; }
        public int DaysOverdue { get; set; }
        public decimal AmountOwed { get; set; }
        public DateTime? LastPaymentDate { get; set; }
    }

    public class GymClassReport
    {
        public string ClassName { get; set; }
        public int AttendanceCount { get; set; }
        public decimal TotalRevenue { get; set; }
    }

    public class MemberPaymentInfo
    {
        public string MemberName { get; set; }
        public decimal TotalPaid { get; set; }
        public decimal TotalOwed { get; set; }
    }
}