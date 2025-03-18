using System.Collections.Generic;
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
        public List<Payment> RecentPayments { get; set; } = new List<Payment>();
        public List<Attendance> RecentAttendances { get; set; } = new List<Attendance>();

        // Members who paid with their payment dates
        public List<(Member Member, DateTime PaymentDate)> MembersWhoPaid { get; set; } = new List<(Member, DateTime)>();

        // Members who haven't paid with their next payment due date
        public List<(Member Member, DateTime? NextPaymentDate)> MembersWhoHaventPaid { get; set; } = new List<(Member, DateTime?)>();
    }
}

