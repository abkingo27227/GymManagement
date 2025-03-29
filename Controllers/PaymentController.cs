using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GymManagement.Models;
using GymManagement.Data;
using System.Collections.Generic;
using GymManagement.ViewModels;

namespace GymManagement.Controllers
{
    public class PaymentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PaymentController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string searchString, PaymentStatus? statusFilter)
        {
            var paymentsQuery = _context.Payments
                .Include(p => p.Member)
                .Include(p => p.Subscription)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                paymentsQuery = paymentsQuery.Where(p =>
                    p.Member.FullName.Contains(searchString) ||
                    p.PaymentMethod.Contains(searchString) ||
                    p.Subscription.PackageName.Contains(searchString));
            }

            var now = DateTime.UtcNow;
            if (statusFilter.HasValue)
            {
                paymentsQuery = statusFilter.Value switch
                {
                    PaymentStatus.Active => paymentsQuery.Where(p => p.ExpiryDate > now.AddDays(7)),
                    PaymentStatus.UpcomingRenewal => paymentsQuery.Where(p => p.ExpiryDate <= now.AddDays(7)
                                                                        && p.ExpiryDate >= now),
                    PaymentStatus.Expired => paymentsQuery.Where(p => p.ExpiryDate < now),
                    _ => paymentsQuery
                };
            }

            var payments = await paymentsQuery
                .OrderByDescending(p => p.ExpiryDate)
                .ToListAsync();

            ViewData["CurrentFilter"] = searchString;
            ViewData["StatusFilter"] = statusFilter;

            return View(payments);
        }

        public async Task<IActionResult> ProcessExpiredSubscriptions()
        {
            var now = DateTime.UtcNow;
            var expiredPayments = await _context.Payments
                .Where(p => p.ExpiryDate < now && !p.IsRenewal)
                .Include(p => p.Member)
                .Include(p => p.Subscription)
                .ToListAsync();

            var renewalPayments = new List<Payment>();
            var notificationList = new List<string>();

            foreach (var payment in expiredPayments)
            {
                var renewal = payment.CreateRenewal();
                renewalPayments.Add(renewal);
                notificationList.Add($"Created renewal for {payment.Member.FullName}'s {payment.Subscription.PackageName} subscription");

                // Update member's end date
                payment.Member.EndDate = renewal.ExpiryDate;
            }

            if (renewalPayments.Any())
            {
                await _context.Payments.AddRangeAsync(renewalPayments);
                await _context.SaveChangesAsync();
            }

            return Json(new
            {
                success = true,
                count = renewalPayments.Count,
                notifications = notificationList
            });
        }

        public async Task<IActionResult> AutoRenew(int id)
        {
            var originalPayment = await _context.Payments
                .Include(p => p.Member)
                .Include(p => p.Subscription)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (originalPayment == null) return NotFound();

            var renewalPayment = originalPayment.CreateRenewal();
            _context.Payments.Add(renewalPayment);

            // Update member's end date
            originalPayment.Member.EndDate = renewalPayment.ExpiryDate;

            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                message = $"Subscription for {originalPayment.Member.FullName} automatically renewed",
                newExpiryDate = renewalPayment.ExpiryDate.ToString("d")
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Renew(PaymentViewModel paymentVM)
        {
            if (ModelState.IsValid)
            {
                var subscription = await _context.Subscriptions.FindAsync(paymentVM.SubscriptionId);
                if (subscription == null) return NotFound("Selected subscription not found");

                var member = await _context.Members.FindAsync(paymentVM.MemberId);
                if (member == null) return NotFound("Member not found");

                // Calculate discounted price
                var finalPrice = subscription.CalculateFinalPrice();
                var discountedPrice = member.ApplyDiscountToPrice(finalPrice);

                var newPayment = new Payment
                {
                    MemberId = paymentVM.MemberId,
                    SubscriptionId = paymentVM.SubscriptionId,
                    PaymentDate = paymentVM.PaymentDate,
                    DurationInMonths = subscription.DurationInMonths,
                    Amount = discountedPrice,
                    PaymentMethod = paymentVM.PaymentMethod,
                    Notes = paymentVM.Notes,
                    IsRenewal = paymentVM.IsRenewal,
                    OriginalPaymentId = paymentVM.OriginalPaymentId
                };
                newPayment.CalculateExpiryDate();

                _context.Payments.Add(newPayment);

                // Update member's end date
                member.EndDate = newPayment.ExpiryDate;

                await _context.SaveChangesAsync();

                return Json(new
                {
                    success = true,
                    message = "Payment renewed successfully!",
                    subscriptionName = subscription.PackageName
                });
            }

            paymentVM.AvailableSubscriptions = await _context.Subscriptions.ToListAsync();
            return PartialView("_RenewalModalPartial", paymentVM);
        }
        public async Task<IActionResult> GetDetails(int id)
        {
            var payment = await _context.Payments
                .Include(p => p.Member)
                .Include(p => p.Subscription)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (payment == null) return NotFound();

            return PartialView("_DetailsModalPartial", payment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var payment = await _context.Payments.FindAsync(id);
            if (payment == null) return NotFound();

            _context.Payments.Remove(payment);
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Payment deleted successfully." });
        }

        // Other actions remain unchanged...
    }
}