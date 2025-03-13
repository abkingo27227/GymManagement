using GymManagement.Data;
using GymManagement.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace GymManagement.Models
{
    public class PaymentReminderService
    {
        private readonly ApplicationDbContext _context;

        public PaymentReminderService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Method to check for upcoming payment reminders
        public async Task SendPaymentReminderAsync()
        {
            // Get all payments that are due in the next 7 days
            var upcomingPayments = await _context.Payments
                .Include(p => p.Member) // Include member data
                .Include(p => p.Subscription) // Include subscription data
                .Where(p => p.NextPaymentDate.HasValue &&
                            p.NextPaymentDate.Value <= DateTime.UtcNow.AddDays(7) &&
                            p.NextPaymentDate.Value > DateTime.UtcNow &&
                            p.IsRecurring) // Only consider recurring payments
                .ToListAsync();

            foreach (var payment in upcomingPayments)
            {
                // Send reminder for the member associated with the payment
                SendReminder(payment);
            }
        }

        // Method to send the reminder (e.g., email or SMS)
        private void SendReminder(Payment payment)
        {
            // Implement the reminder logic here, e.g., send an email or SMS.
            // Here's an example of how to send an email reminder:

            var reminderMessage = $"Hello {payment.Member.FullName},\n\n" +
                $"Your payment is due on {payment.NextPaymentDate.Value.ToShortDateString()}. " +
                $"Please make your payment to continue your membership.\n\n" +
                $"Thank you,\nGym Management";

            Console.WriteLine(reminderMessage);
            // You could replace Console.WriteLine with actual email sending code.
        }
    }
}
