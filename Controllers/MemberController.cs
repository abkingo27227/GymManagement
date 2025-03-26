using Microsoft.AspNetCore.Mvc;
using GymManagement.Models;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;
using GymManagement.Models.Repository.IRepositry;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace GymManagement.Controllers
{
    public class MemberController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public MemberController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Dashboard()
        {
            return View();
        }

        // GET: Member/Index
        public async Task<IActionResult> Index(string searchString)
        {
            var members = await _unitOfWork.Member.GetAllAsync(includeProperties: "Trainer,Subscription");

            if (!string.IsNullOrEmpty(searchString))
            {
                members = members.Where(m =>
                    m.FullName.Contains(searchString, StringComparison.OrdinalIgnoreCase) ||
                    m.Email.Contains(searchString, StringComparison.OrdinalIgnoreCase) ||
                    m.PhoneNumber.Contains(searchString, StringComparison.OrdinalIgnoreCase)
                );
            }

            ViewData["CurrentFilter"] = searchString;

            return View(members);
        }

        // GET: Member/Upsert/5
        public async Task<IActionResult> Upsert(int? id)
        {
            Member member = new Member();

            ViewBag.Trainers = new SelectList(await _unitOfWork.Trainer.GetAllAsync(), "Id", "FullName");
            ViewBag.Subscriptions = new SelectList(await _unitOfWork.Subscription.GetAllAsync(), "Id", "PackageName");

            if (id == null || id == 0)
            {
                return PartialView("_Upsert", member);
            }
            else
            {
                member = await _unitOfWork.Member.GetAsync(id.Value);
                if (member == null)
                {
                    return NotFound();
                }

                return PartialView("_Upsert", member);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upsert(Member member, bool noTrainer)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (noTrainer)
                    {
                        member.TrainerId = null;
                    }

                    if (member.Id == 0)
                    {
                        await _unitOfWork.Member.AddAsync(member);
                        await _unitOfWork.SaveAsync();

                        var subscription = await _unitOfWork.Subscription.GetFirstOrDefaultAsync(
                            s => s.Id == member.SubscriptionId
                        );

                        // Calculate price after discount
                        decimal finalPrice = subscription?.Price ?? 0;
                        if (member.IsDiscountActive)
                        {
                            finalPrice = member.ApplyDiscountToPrice(finalPrice);
                        }

                        var payment = new Payment
                        {
                            MemberId = member.Id,
                            SubscriptionId = member.SubscriptionId ?? 0,
                            PaymentDate = DateTime.UtcNow,
                            PaymentMethod = "Cash",
                            IsRenewal = false, // Fixed typo (was "IsRecurring" with two 'r's)

                            Notes = "Initial payment for member registration"
                        };

                        // Calculate next payment date if subscription exists
                        if (subscription != null)
                        {
                            payment.ExpiryDate = payment.PaymentDate.AddMonths(subscription.DurationInMonths);
                            payment.Amount = subscription.Price;
                        }

                        await _unitOfWork.Payment.AddAsync(payment);
                        await _unitOfWork.SaveAsync();

                        TempData["success"] = "Member and payment created successfully!";
                    }
                    else
                    {
                        _unitOfWork.Member.Update(member);
                        await _unitOfWork.SaveAsync();
                        TempData["success"] = "Member updated successfully!";
                    }

                    if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    {
                        return Json(new { success = true });
                    }

                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError("", "An error occurred while saving.");
                }
            }

            ViewBag.Trainers = new SelectList(await _unitOfWork.Trainer.GetAllAsync(), "Id", "FullName");
            ViewBag.Subscriptions = new SelectList(await _unitOfWork.Subscription.GetAllAsync(), "Id", "PackageName");

            return PartialView("_Upsert", member);
        }

        // GET: Member/ApplyDiscount/5
        public async Task<IActionResult> ApplyDiscount(int id)
        {
            var member = await _unitOfWork.Member.GetAsync(id);
            if (member == null)
            {
                return NotFound();
            }

            return PartialView("_ApplyDiscount", member);
        }

        // POST: Member/ApplyDiscount/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApplyDiscount(int id, DiscountViewModel model)
        {
            var member = await _unitOfWork.Member.GetAsync(id);
            if (member == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                member.ApplyDiscount(
                    model.DiscountPercentage,
                    model.DiscountAmount,
                    model.DiscountReason,
                    model.DiscountStartDate,
                    model.DiscountEndDate
                );

                _unitOfWork.Member.Update(member);
                await _unitOfWork.SaveAsync();

                TempData["success"] = "Discount applied successfully!";

                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return Json(new { success = true });
                }

                return RedirectToAction(nameof(Details), new { id = member.Id });
            }

            return PartialView("_ApplyDiscount", model);
        }

        // POST: Member/RemoveDiscount/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveDiscount(int id)
        {
            var member = await _unitOfWork.Member.GetAsync(id);
            if (member == null)
            {
                return NotFound();
            }

            member.RemoveDiscount();
            _unitOfWork.Member.Update(member);
            await _unitOfWork.SaveAsync();

            TempData["success"] = "Discount removed successfully!";

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new { success = true });
            }

            return RedirectToAction(nameof(Details), new { id = member.Id });
        }

        // GET: Member/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var member = await _unitOfWork.Member.GetFirstOrDefaultAsync(
                m => m.Id == id,
                includeProperties: "Trainer,Subscription");

            if (member == null)
            {
                return NotFound();
            }

            return PartialView("_DeletePartial", member);
        }

        // POST: Member/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var member = await _unitOfWork.Member.GetAsync(id);
            if (member == null)
            {
                return NotFound();
            }

            _unitOfWork.Member.Remove(member);
            await _unitOfWork.SaveAsync();

            TempData["success"] = "Member deleted successfully!";

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new { success = true });
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Member/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var member = await _unitOfWork.Member.GetFirstOrDefaultAsync(
                m => m.Id == id,
                includeProperties: "Trainer,Subscription,Payments");

            if (member == null)
            {
                return NotFound();
            }

            // Calculate current subscription price with discount
            if (member.Subscription != null)
            {
                ViewBag.OriginalPrice = member.Subscription.Price;
                ViewBag.DiscountedPrice = member.ApplyDiscountToPrice(member.Subscription.Price);
            }

            return View(member);
        }
    }
}
