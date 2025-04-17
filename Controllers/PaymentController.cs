using Microsoft.AspNetCore.Mvc;
using GymManagement.Models;
using GymManagement.Models.Repository.IRepositry;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace GymManagement.Controllers
{
    public class PaymentController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<PaymentController> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public PaymentController(IUnitOfWork unitOfWork, ILogger<PaymentController> logger, IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<IActionResult> Index(string searchString)
        {
            try
            {
                var payments = await _unitOfWork.Payment.GetAllAsync(
                    filter: null,
                    orderBy: null,
                    includeProperties: "Member,Subscription");

                if (!string.IsNullOrEmpty(searchString))
                {
                    payments = payments.Where(p =>
                        p.Member.FullName.Contains(searchString, StringComparison.OrdinalIgnoreCase) ||
                        p.Subscription.PackageName.Contains(searchString, StringComparison.OrdinalIgnoreCase));
                }

                ViewData["CurrentFilter"] = searchString;
                return View(payments);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading payments");
                TempData["error"] = "Error loading payments.";
                return RedirectToAction("Index", "Home");
            }
        }

        public async Task<IActionResult> ExpiredMembers()
        {
            try
            {
                var members = await _unitOfWork.Member.GetAllAsync(
                    filter: m => !m.IsSubscriptionActive,
                    includeProperties: "Subscription,Payments");

                return View(members);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading expired members");
                TempData["error"] = "Error loading expired members.";
                return RedirectToAction("Index");
            }
        }

        public async Task<IActionResult> Renew(int memberId)
        {
            try
            {
                var member = await _unitOfWork.Member.GetAsync(
                    id: memberId,
                    includeProperties: "Subscription,Payments");

                if (member == null)
                    return NotFound();

                if (!member.IsEligibleForRenewal())
                {
                    TempData["error"] = "Member is not eligible for renewal.";
                    return RedirectToAction("ExpiredMembers");
                }

                var model = new PaymentViewModel
                {
                    MemberId = member.Id,
                    MemberName = member.FullName,
                    SubscriptionId = member.SubscriptionId ?? 0,
                    Amount = member.Subscription?.CalculateFinalPrice() ?? 0,
                    PaymentMethod = "Cash",
                    DurationInMonths = member.Subscription?.DurationInMonths ?? 1
                };

                await LoadDropdowns();
                return PartialView("_RenewPartial", model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading renewal form");
                return StatusCode(500, "Error loading renewal form");
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Renew(PaymentViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    await LoadDropdowns();
                    return PartialView("_RenewPartial", model);
                }

                var member = await _unitOfWork.Member.GetAsync(
                    id: model.MemberId,
                    includeProperties: "Subscription,Payments");

                if (member == null)
                    return NotFound();

                if (!member.SubscriptionId.HasValue)
                {
                    ModelState.AddModelError("", "Member has no active subscription.");
                    await LoadDropdowns();
                    return PartialView("_RenewPartial", model);
                }

                // Check for active payment to prevent duplicates
                var existingPayment = member.Payments?.FirstOrDefault(p =>
                    p.SubscriptionId == member.SubscriptionId && p.IsActive);

                if (existingPayment != null)
                {
                    ModelState.AddModelError("", "An active payment already exists for this subscription.");
                    await LoadDropdowns();
                    return PartialView("_RenewPartial", model);
                }

                var payment = new Payment
                {
                    MemberId = member.Id,
                    SubscriptionId = member.SubscriptionId.Value,
                    Amount = member.ApplyDiscountToPrice(model.Amount),
                    PaymentDate = DateTime.UtcNow,
                    DurationInMonths = model.DurationInMonths,
                    PaymentMethod = model.PaymentMethod,
                    IsRenewal = true,
                    OriginalPaymentId = member.CurrentPayment?.Id,
                    Notes = model.Notes ?? "Renewal payment",
                    Status = PaymentStatus.Paid,
                    ModifiedBy = _httpContextAccessor.HttpContext.User.Identity.Name ?? "System"
                };

                payment.CalculateExpiryDate();
                payment.MarkAsPaid();

                await _unitOfWork.Payment.AddAsync(payment);

                member.EndDate = payment.ExpiryDate;
                member.IsActive = true;
                _unitOfWork.Member.Update(member);

                await _unitOfWork.SaveAsync();

                return Json(new
                {
                    success = true,
                    message = "Subscription renewed successfully!",
                    redirectUrl = Url.Action("Index") // Changed from "ExpiredMembers" to "Index"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing renewal");
                ModelState.AddModelError("", "Error processing renewal.");
                await LoadDropdowns();
                return PartialView("_RenewPartial", model);
            }
        }

        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var payment = await _unitOfWork.Payment.GetFirstOrDefaultAsync(
                    filter: p => p.Id == id,
                    includeProperties: "Member,Subscription,OriginalPayment");

                if (payment == null)
                    return NotFound();

                return PartialView("_PaymentDetailsPartial", payment);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading payment details");
                TempData["error"] = "Error loading payment details.";
                return RedirectToAction("Index");
            }
        }

        private async Task LoadDropdowns()
        {
            try
            {
                ViewBag.Subscriptions = new SelectList(
                    await _unitOfWork.Subscription.GetAllAsync(),
                    "Id",
                    "PackageName");

                ViewBag.PaymentMethods = new SelectList(
                    new[] { "Cash", "Credit Card", "Debit Card", "Online" },
                    "Cash");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading dropdowns");
                ViewBag.Subscriptions = new SelectList(Enumerable.Empty<SelectListItem>());
                ViewBag.PaymentMethods = new SelectList(Enumerable.Empty<SelectListItem>());
            }
        }
    }

    public class PaymentViewModel
    {
        [Required(ErrorMessage = "Member ID is required.")]
        public int MemberId { get; set; }

        [Required(ErrorMessage = "Member name is required.")]
        public string MemberName { get; set; }

        [Required(ErrorMessage = "Subscription is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid subscription.")]
        public int SubscriptionId { get; set; }

        [Required(ErrorMessage = "Amount is required.")]
        [RegularExpression(@"^\d+(\.\d{1,2})?$", ErrorMessage = "Amount must have up to 2 decimal places.")]
        public decimal Amount { get; set; }

        [Required(ErrorMessage = "Duration is required.")]
        [Range(1, 12, ErrorMessage = "Duration must be between 1 and 12 months.")]
        public int DurationInMonths { get; set; }

        [Required(ErrorMessage = "Payment method is required.")]
        [RegularExpression("^(Cash|Credit Card|Debit Card|Online)$", ErrorMessage = "Invalid payment method.")]
        public string PaymentMethod { get; set; }

        [StringLength(500, ErrorMessage = "Notes cannot exceed 500 characters.")]
        public string Notes { get; set; }
    }
}