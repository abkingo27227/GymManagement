using System.Collections.Generic;
using GymManagement.Models;

namespace GymManagement.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalMembers { get; set; }
        public int TotalTrainers { get; set; }
        public int TotalClasses { get; set; }
        public decimal TotalPayments { get; set; } // Total payments received
        public decimal TotalAmountOwed { get; set; } // Total amount owed by members
        public List<Payment> RecentPayments { get; set; }
        public List<Attendance> RecentAttendances { get; set; }
    }
}
