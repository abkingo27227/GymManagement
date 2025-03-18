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

        // GET: Payment/Upsert/5 (Edit)
        // GET: Payment/Upsert (Create)
        public async Task<IActionResult> Upsert(int? id)
        {
            var members = await _context.Members.ToListAsync(); // Asynchronous call  
            var subscriptions = await _context.Subscriptions.ToListAsync(); // Asynchronous call  

            ViewBag.Members = members;
            ViewBag.Subscriptions = subscriptions;

            PaymentViewModel paymentViewModel = new PaymentViewModel();

            if (id.HasValue)
            {
                var payment = await _context.Payments
                    .Include(p => p.Subscription)
                    .Include(p => p.Member)
                    .FirstOrDefaultAsync(p => p.Id == id.Value);

                if (payment == null)
                {
                    return NotFound();
                }

                paymentViewModel = new PaymentViewModel
                {
                    Id = payment.Id,
                    MemberName = payment.Member.FullName,
                    SubscriptionName = payment.Subscription?.PackageName ?? "N/A",
                    SubscriptionPrice = payment.Subscription?.Price ?? 0,
                    PaymentDate = payment.PaymentDate,
                    PaymentMethod = payment.PaymentMethod,
                    IsRecurring = payment.IsRecurring,
                    NextPaymentDate = payment.NextPaymentDate,
                    EndDate = payment.EndDate,
                    Description = payment.Description,
                    IsTrialPayment = payment.IsTrialPayment,
                    Price = payment.Subscription?.Price ?? 0
                };
            }

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_Upsert", paymentViewModel);
            }

            return View(paymentViewModel); // Return the full view for non-AJAX requests
        }

        // POST: Payment/Upsert
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upsert(PaymentViewModel paymentViewModel)
        {
            if (ModelState.IsValid)
            {
                // Automatically set the PaymentDate to current date if it's not provided
                if (paymentViewModel.PaymentDate == default)
                {
                    paymentViewModel.PaymentDate = DateTime.UtcNow;
                }

                // Calculate the next payment date based on the selected subscription  
                var nextPaymentDate = await CalculateNextPaymentDate(paymentViewModel.SubscriptionName);

                var payment = new Payment
                {
                    Id = paymentViewModel.Id,
                    MemberId = _context.Members.FirstOrDefault(m => m.FullName == paymentViewModel.MemberName)?.Id ?? 0,
                    SubscriptionId = _context.Subscriptions.FirstOrDefault(s => s.PackageName == paymentViewModel.SubscriptionName)?.Id,
                    PaymentDate = paymentViewModel.PaymentDate,  // Use the automatically set PaymentDate
                    PaymentMethod = paymentViewModel.PaymentMethod,
                    IsRecurring = paymentViewModel.IsRecurring,
                    NextPaymentDate = nextPaymentDate,
                    EndDate = paymentViewModel.EndDate,
                    Description = paymentViewModel.Description,
                    IsTrialPayment = paymentViewModel.IsTrialPayment
                };

                if (payment.Id == 0)
                {
                    _context.Payments.Add(payment);
                    TempData["success"] = "Payment created successfully!";
                }
                else
                {
                    _context.Payments.Update(payment);
                    TempData["success"] = "Payment updated successfully!";
                }

                await _context.SaveChangesAsync();

                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return Json(new { success = true });
                }

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Members = await _context.Members.ToListAsync();
            ViewBag.Subscriptions = await _context.Subscriptions.ToListAsync();

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_Upsert", paymentViewModel);
            }

            return View(paymentViewModel);
        }
        public async Task<IActionResult> Index(string searchString)
        {
            // Fetch payments from the context
            var paymentsQuery = _context.Payments
                .Include(p => p.Member)
                .Include(p => p.Subscription)
                .AsQueryable();

            // Filter by search string if provided
            if (!string.IsNullOrEmpty(searchString))
            {
                paymentsQuery = paymentsQuery.Where(p => p.Member.FullName.Contains(searchString) ||
                                                         p.Member.Email.Contains(searchString) ||
                                                         p.Member.PhoneNumber.Contains(searchString));
            }

            var payments = await paymentsQuery
                .Select(p => new PaymentViewModel
                {
                    Id = p.Id,
                    MemberName = p.Member.FullName,
                    SubscriptionName = p.Subscription != null ? p.Subscription.PackageName : "N/A",
                    SubscriptionPrice = p.Subscription != null ? p.Subscription.Price : 0,
                    PaymentDate = p.PaymentDate,
                    PaymentMethod = p.PaymentMethod,
                    IsRecurring = p.IsRecurring,
                    NextPaymentDate = p.NextPaymentDate,
                    EndDate = p.EndDate,
                    Description = p.Description,
                    IsTrialPayment = p.IsTrialPayment,
                    Price = (p.Subscription != null) ? p.Subscription.Price : 0
                }).ToListAsync(); // Asynchronous fetching  

            // Store the current filter to be displayed in the search bar
            ViewData["CurrentFilter"] = searchString;

            return View(payments);
        }

        // GET: Payment/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var payment = await _context.Payments
                .Include(p => p.Member)
                .Include(p => p.Subscription)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (payment == null)
            {
                return NotFound();
            }

            var paymentViewModel = new PaymentViewModel
            {
                Id = payment.Id,
                MemberName = payment.Member.FullName,
                SubscriptionName = payment.Subscription?.PackageName ?? "N/A",
                SubscriptionPrice = payment.Subscription?.Price ?? 0,
                PaymentDate = payment.PaymentDate,
                PaymentMethod = payment.PaymentMethod,
                IsRecurring = payment.IsRecurring,
                NextPaymentDate = payment.NextPaymentDate,
                EndDate = payment.EndDate,
                Description = payment.Description,
                IsTrialPayment = payment.IsTrialPayment,
                Price = payment.Subscription?.Price ?? 0
            };

            return PartialView("_DetailsPartial", paymentViewModel);
        }

        // GET: Payment/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var payment = await _context.Payments
                .Include(p => p.Member)
                .Include(p => p.Subscription)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (payment == null)
            {
                return NotFound();
            }

            return PartialView("_DeletePartial", payment);
        }

        // POST: Payment/DeleteConfirmed/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var payment = await _context.Payments
                .FirstOrDefaultAsync(p => p.Id == id);

            if (payment == null)
            {
                return NotFound();
            }

            _context.Payments.Remove(payment);
            await _context.SaveChangesAsync();

            TempData["success"] = "Payment deleted successfully!";

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new { success = true });
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task<DateTime?> CalculateNextPaymentDate(string subscriptionName)
        {
            if (string.IsNullOrEmpty(subscriptionName)) return null;

            var subscription = await _context.Subscriptions
                .FirstOrDefaultAsync(s => s.PackageName == subscriptionName);

            return subscription != null
                ? DateTime.UtcNow.AddMonths(subscription.DurationInMonths)
                : (DateTime?)null;
        }
    }
}
