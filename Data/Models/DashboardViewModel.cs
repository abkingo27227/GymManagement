using GymManagement.Models;

namespace GymManagement.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalMembers { get; set; }
        public int TotalTrainers { get; set; }
        public int TotalClasses { get; set; }
        public decimal TotalPayments { get; set; }
        public decimal TotalAmountOwed { get; set; }
        public List<Payment> RecentPayments { get; set; }
        public List<Attendance> RecentAttendances { get; set; }
        public List<(Member Member, DateTime PaymentDate)> MembersWhoPaid { get; set; }
        public List<(Member Member, DateTime? NextPaymentDate)> MembersWhoHaventPaid { get; set; }
        public List<MonthlyPayment> MonthlyPayments { get; set; }
        public List<YearlyReport> YearlyReports { get; set; }
        public List<MonthlyReport> MonthlyReports { get; set; }
        public List<WeeklyReport> WeeklyReports { get; set; }
        public List<DailyReport> DailyReports { get; set; }
        public List<MemberPaymentInfo> MemberPaymentInfos { get; set; }
    }
    public class MemberPaymentStatus
    {
        public Member Member { get; set; }
        public DateTime? PaymentDate { get; set; }
        public DateTime? NextPaymentDate { get; set; }
        public bool IsOverdue { get; set; }
        public int DaysOverdue { get; set; }
        public decimal? SubscriptionAmount { get; set; }
        public string SubscriptionName { get; set; }
    }

    public class YearlyReport
    {
        public int Year { get; set; }
        public decimal TotalAmount { get; set; }
        public int TotalMembers { get; set; } // Add TotalMembers here
    }

    public class MonthlyReport
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public decimal TotalAmount { get; set; }
        public int TotalMembers { get; set; } // Add TotalMembers here
    }

    public class WeeklyReport
    {
        public int Year { get; set; }
        public int Week { get; set; }
        public decimal TotalAmount { get; set; }
        public int TotalMembers { get; set; } // Add TotalMembers here
    }

    public class DailyReport
    {
        public DateTime Date { get; set; }
        public decimal TotalAmount { get; set; }
        public int TotalMembers { get; set; } // Add TotalMembers here
    }

    public class MemberPaymentInfo
    {
        public string MemberName { get; set; }
        public decimal TotalPaid { get; set; }
        public decimal TotalOwed { get; set; }
    }
}
