// Controllers/PaymentController.cs
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GymManagement.Data;
using GymManagement.Models;

namespace GymManagement.Controllers
{
    public class PaymentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PaymentController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Payment/Index
        public async Task<IActionResult> Index(string searchString, bool? showExpired)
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

            if (showExpired.HasValue && showExpired.Value)
            {
                paymentsQuery = paymentsQuery.Where(p => p.ExpiryDate < DateTime.UtcNow);
            }

            var payments = await paymentsQuery
                .OrderByDescending(p => p.ExpiryDate)
                .Select(p => new PaymentViewModel
                {
                    Id = p.Id,
                    MemberId = p.MemberId,
                    MemberName = p.Member.FullName,
                    SubscriptionId = p.SubscriptionId,
                    SubscriptionName = p.Subscription.PackageName,
                    SubscriptionPrice = p.Subscription.Price,
                    SubscriptionDuration = p.Subscription.DurationInMonths,
                    PaymentDate = p.PaymentDate,
                    ExpiryDate = p.ExpiryDate,
                    Amount = p.Amount,
                    PaymentMethod = p.PaymentMethod,
                    IsExpired = p.IsExpired,
                    IsRenewal = p.IsRenewal,
                    OriginalPaymentId = p.OriginalPaymentId,
                    Notes = p.Notes
                })
                .ToListAsync();

            ViewData["CurrentFilter"] = searchString;
            ViewData["ShowExpired"] = showExpired ?? false;

            return View(payments);
        }

        // GET: Payment/GetRenewalForm/5 (for modal)
        public async Task<IActionResult> GetRenewalForm(int id)
        {
            var originalPayment = await _context.Payments
                .Include(p => p.Member)
                .Include(p => p.Subscription)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (originalPayment == null)
            {
                return NotFound();
            }

            var renewalPayment = new PaymentViewModel
            {
                MemberId = originalPayment.MemberId,
                MemberName = originalPayment.Member.FullName,
                PaymentDate = DateTime.UtcNow,
                SubscriptionId = originalPayment.SubscriptionId,
                SubscriptionName = originalPayment.Subscription.PackageName,
                SubscriptionPrice = originalPayment.Subscription.Price,
                SubscriptionDuration = originalPayment.Subscription.DurationInMonths,
                Amount = originalPayment.Amount,
                PaymentMethod = originalPayment.PaymentMethod,
                IsRenewal = true,
                OriginalPaymentId = originalPayment.Id,
                Notes = $"Renewal of payment #{originalPayment.Id}",
                AvailableSubscriptions = await _context.Subscriptions.ToListAsync()
            };

            renewalPayment.ExpiryDate = renewalPayment.PaymentDate.AddMonths(renewalPayment.SubscriptionDuration);

            return PartialView("_RenewalModalPartial", renewalPayment);
        }

        // POST: Payment/Renew (via modal)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Renew(PaymentViewModel paymentVM)
        {
            if (ModelState.IsValid)
            {
                var subscription = await _context.Subscriptions.FindAsync(paymentVM.SubscriptionId);
                if (subscription == null)
                {
                    return NotFound("Selected subscription not found");
                }

                var newPayment = new Payment
                {
                    MemberId = paymentVM.MemberId,
                    SubscriptionId = paymentVM.SubscriptionId,
                    PaymentDate = paymentVM.PaymentDate,
                    ExpiryDate = paymentVM.PaymentDate.AddMonths(subscription.DurationInMonths),
                    Amount = subscription.Price,
                    PaymentMethod = paymentVM.PaymentMethod,
                    Notes = paymentVM.Notes,
                    IsRenewal = paymentVM.IsRenewal,
                    OriginalPaymentId = paymentVM.OriginalPaymentId
                };

                _context.Payments.Add(newPayment);
                await _context.SaveChangesAsync();

                return Json(new
                {
                    success = true,
                    message = "Payment renewed successfully!",
                    subscriptionName = subscription.PackageName
                });
            }

            // If validation fails, return the form with errors
            paymentVM.AvailableSubscriptions = await _context.Subscriptions.ToListAsync();
            return PartialView("_RenewalModalPartial", paymentVM);
        }

        // GET: Payment/GetDetails/5 (for modal)
        public async Task<IActionResult> GetDetails(int id)
        {
            var payment = await _context.Payments
                .Include(p => p.Member)
                .Include(p => p.Subscription)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (payment == null)
            {
                return NotFound();
            }

            var viewModel = new PaymentViewModel
            {
                Id = payment.Id,
                MemberId = payment.MemberId,
                MemberName = payment.Member.FullName,
                SubscriptionId = payment.SubscriptionId,
                SubscriptionName = payment.Subscription.PackageName,
                SubscriptionPrice = payment.Subscription.Price,
                SubscriptionDuration = payment.Subscription.DurationInMonths,
                PaymentDate = payment.PaymentDate,
                ExpiryDate = payment.ExpiryDate,
                Amount = payment.Amount,
                PaymentMethod = payment.PaymentMethod,
                IsExpired = payment.IsExpired,
                IsRenewal = payment.IsRenewal,
                OriginalPaymentId = payment.OriginalPaymentId,
                Notes = payment.Notes
            };

            return PartialView("_DetailsModalPartial", viewModel);
        }

        // POST: Payment/Delete/5 (via modal)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var payment = await _context.Payments.FindAsync(id);
            if (payment == null)
            {
                return NotFound();
            }

            _context.Payments.Remove(payment);
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Payment deleted successfully." });
        }
    }
}