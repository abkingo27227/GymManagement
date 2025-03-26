using GymManagement.Data;
using GymManagement.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace GymManagement.Services
{
    public class PaymentReminderService
    {
        private readonly ApplicationDbContext _context;

        public PaymentReminderService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task SendPaymentRemindersAsync()
        {
            var upcomingPayments = await _context.Payments
                .Include(p => p.Member)
                .Include(p => p.Subscription)
                .Where(p => p.ExpiryDate <= DateTime.UtcNow.AddDays(7) && p.ExpiryDate > DateTime.UtcNow)
                .ToListAsync();

            foreach (var payment in upcomingPayments)
            {
                SendReminder(payment);
            }
        }

        private void SendReminder(Payment payment)
        {
            var reminderMessage = $"Hello {payment.Member.FullName},\n\n" +
                                  $"Your subscription ({payment.Subscription.PackageName}) expires on {payment.ExpiryDate:yyyy-MM-dd}. " +
                                  "Please renew to continue your membership.\n\n" +
                                  "Thank you,\nGym Management";

            Console.WriteLine(reminderMessage);
            // Replace Console.WriteLine with actual email or SMS sending logic.
        }
    }
}
