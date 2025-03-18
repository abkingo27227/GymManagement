using GymManagement.Models;
using System.Collections.Generic;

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
        public List<MonthlyPayment> MonthlyPayments { get; set; } // Changed to use MonthlyPayment model
    }
}