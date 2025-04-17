using Microsoft.AspNetCore.Mvc;
using GymManagement.Models;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;
using GymManagement.Models.Repository.IRepositry;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using System;
using System.Linq;
using Microsoft.Extensions.Logging;

namespace GymManagement.Controllers
{
    public class MemberController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<MemberController> _logger;

        public MemberController(IUnitOfWork unitOfWork, ILogger<MemberController> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<IActionResult> Index(string searchString)
        {
            try
            {
                var members = await _unitOfWork.Member.GetAllAsync(includeProperties: "Trainer,Subscription,Payments");

                if (!string.IsNullOrEmpty(searchString))
                {
                    members = members.Where(m =>
                        m.FullName.Contains(searchString, StringComparison.OrdinalIgnoreCase) ||
                        (m.Email != null && m.Email.Contains(searchString, StringComparison.OrdinalIgnoreCase)) ||
                        m.PhoneNumber.Contains(searchString, StringComparison.OrdinalIgnoreCase));
                }

                foreach (var member in members)
                {
                    var latestPayment = member.Payments?.OrderByDescending(p => p.ExpiryDate).FirstOrDefault();
                    if (latestPayment != null)
                    {
                        member.EndDate = latestPayment.ExpiryDate;
                        member.IsActive = member.EndDate > DateTime.UtcNow;
                        _unitOfWork.Member.Update(member);
                    }
                }
                await _unitOfWork.SaveAsync();

                ViewData["CurrentFilter"] = searchString;
                return View(members);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading member index");
                TempData["error"] = "Error loading members. Please try again.";
                return RedirectToAction("Index", "Home");
            }
        }

        public async Task<IActionResult> Upsert(int? id)
        {
            try
            {
                var member = id == null ? new Member() : await _unitOfWork.Member.GetAsync(id.Value);
                if (member == null) return NotFound();

                await LoadDropdowns();
                return PartialView("_Upsert", member);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading member upsert form");
                return StatusCode(500, "Error loading form");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upsert(Member member, bool noTrainer)
        {
            try
            {
                if (member.HasDiscount &&
                    member.DiscountPercentage == 0 &&
                    member.DiscountAmount == 0)
                {
                    ModelState.AddModelError("", "Either discount percentage or amount is required when discount is applied");
                }

                if (ModelState.IsValid)
                {
                    Member existingMember = null;
                    int? originalSubscriptionId = null;

                    if (member.Id != 0)
                    {
                        existingMember = await _unitOfWork.Member.GetAsync(member.Id);
                        if (existingMember == null) return NotFound();
                        originalSubscriptionId = existingMember.SubscriptionId;

                        existingMember.FullName = member.FullName;
                        existingMember.Gender = member.Gender;
                        existingMember.Email = member.Email;
                        existingMember.PhoneNumber = member.PhoneNumber;
                        existingMember.Address = member.Address;
                        existingMember.EmergencyContactName = member.EmergencyContactName;
                        existingMember.EmergencyContactNumber = member.EmergencyContactNumber;
                        existingMember.SubscriptionId = member.SubscriptionId;
                        existingMember.HasDiscount = member.HasDiscount;
                        existingMember.DiscountPercentage = member.DiscountPercentage;
                        existingMember.DiscountAmount = member.DiscountAmount;
                        existingMember.DiscountStartDate = member.DiscountStartDate;
                        existingMember.DiscountEndDate = member.DiscountEndDate;
                        existingMember.DiscountReason = member.DiscountReason;

                        if (noTrainer)
                        {
                            existingMember.TrainerId = null;
                            existingMember.NoTrainer = true;
                        }
                        else
                        {
                            existingMember.TrainerId = member.TrainerId;
                            existingMember.NoTrainer = false;
                        }

                        _unitOfWork.Member.Update(existingMember);
                        member = existingMember;
                    }
                    else
                    {
                        member.JoinDate = DateTime.UtcNow;
                        member.NoTrainer = noTrainer;
                        await _unitOfWork.Member.AddAsync(member);
                    }

                    await _unitOfWork.SaveAsync();

                    if (member.SubscriptionId.HasValue)
                    {
                        var subscription = await _unitOfWork.Subscription.GetAsync(member.SubscriptionId.Value);
                        if (subscription == null)
                        {
                            ModelState.AddModelError("SubscriptionId", "Invalid subscription selected");
                            await LoadDropdowns();
                            return PartialView("_Upsert", member);
                        }

                        var subscriptionChanged = originalSubscriptionId != member.SubscriptionId;
                        if (subscriptionChanged || member.Id == 0)
                        {
                            var payment = member.Id == 0
                                ? member.CreateInitialPayment()
                                : member.CreateRenewalPayment();

                            if (payment == null)
                            {
                                ModelState.AddModelError("", "Failed to create payment");
                                await LoadDropdowns();
                                return PartialView("_Upsert", member);
                            }

                            await _unitOfWork.Payment.AddAsync(payment);
                            await _unitOfWork.SaveAsync();
                        }
                    }

                    return Json(new
                    {
                        success = true,
                        message = $"Member {(member.Id == 0 ? "created" : "updated")} successfully!",
                        redirectUrl = Url.Action("Index")
                    });
                }

                await LoadDropdowns();
                return PartialView("_Upsert", member);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Database error saving member");

                if (ex.InnerException is SqlException sqlEx)
                {
                    if (sqlEx.Number == 2601 || sqlEx.Number == 2627)
                    {
                        ModelState.AddModelError("Email", "A member with this email already exists.");
                        ModelState.AddModelError("PhoneNumber", "A member with this phone number already exists.");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Database error saving member. Please try again.");
                    }
                }
                else
                {
                    ModelState.AddModelError("", "Error saving member. Please try again.");
                }

                await LoadDropdowns();
                return PartialView("_Upsert", member);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error saving member");
                ModelState.AddModelError("", "An unexpected error occurred. Please try again.");
                await LoadDropdowns();
                return PartialView("_Upsert", member);
            }
        }

        private async Task LoadDropdowns()
        {
            try
            {
                ViewBag.Trainers = new SelectList(
                    await _unitOfWork.Trainer.GetAllAsync(),
                    "Id",
                    "FullName");

                var subscriptions = await _unitOfWork.Subscription.GetAllAsync();
                ViewBag.Subscriptions = new SelectList(
                    subscriptions.Select(s => new {
                        s.Id,
                        DisplayText = $"{s.PackageName} (${s.Price:0.00})",
                        s.Price
                    }),
                    "Id",
                    "DisplayText");

                ViewBag.SubscriptionPrices = subscriptions.ToDictionary(s => s.Id.ToString(), s => s.Price);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading dropdown data");
                ViewBag.Trainers = new SelectList(Enumerable.Empty<SelectListItem>());
                ViewBag.Subscriptions = new SelectList(Enumerable.Empty<SelectListItem>());
                ViewBag.SubscriptionPrices = new Dictionary<string, decimal>();
            }
        }

        [HttpPost]
        public async Task<IActionResult> RenewSubscription(int memberId)
        {
            try
            {
                var member = await _unitOfWork.Member.GetAsync(memberId);
                if (member == null) return NotFound();

                if (!member.SubscriptionId.HasValue)
                    return BadRequest("Member has no active subscription");

                var payment = member.CreateRenewalPayment();
                await _unitOfWork.Payment.AddAsync(payment);
                await _unitOfWork.SaveAsync();

                return Json(new
                {
                    success = true,
                    newExpiryDate = payment.ExpiryDate.ToString("d"),
                    daysRemaining = (payment.ExpiryDate - DateTime.UtcNow).Days
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error renewing subscription");
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error renewing subscription"
                });
            }
        }

        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var member = await _unitOfWork.Member.GetFirstOrDefaultAsync(
                    m => m.Id == id,
                    includeProperties: "Trainer,Subscription,Payments");

                if (member == null) return NotFound();

                return PartialView("_DeletePartial", member);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading delete confirmation");
                return StatusCode(500, "Error loading delete confirmation");
            }
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var member = await _unitOfWork.Member.GetAsync(id);
                if (member == null)
                {
                    return Json(new { success = false, message = "Member not found" });
                }

                _unitOfWork.Member.Remove(member);
                await _unitOfWork.SaveAsync();

                return Json(new
                {
                    success = true,
                    message = "Member deleted successfully!",
                    redirectUrl = Url.Action("Index", "Member")
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting member");
                return Json(new
                {
                    success = false,
                    message = "Error deleting member: " + ex.Message
                });
            }
        }

        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var member = await _unitOfWork.Member.GetFirstOrDefaultAsync(
                    m => m.Id == id,
                    includeProperties: "Trainer,Subscription,Payments,Payments.Subscription");

                if (member == null)
                    return NotFound();

                return PartialView("_MemberDetailsPartial", member);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading member details");
                TempData["error"] = "Error loading member details.";
                return RedirectToAction("Index");
            }
        }
    }
}