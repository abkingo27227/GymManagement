using Microsoft.AspNetCore.Mvc;
using GymManagement.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GymManagement.Models.Repository.IRepositry;

namespace GymManagement.Controllers
{
    public class SubscriptionController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public SubscriptionController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IActionResult> Index(string searchString)
        {
            var subscriptions = await _unitOfWork.Subscription.GetAllAsync();
            var allAccessTypes = await _unitOfWork.AccessType.GetAllAsync();

            foreach (var subscription in subscriptions)
            {
                subscription.AccessTypes = allAccessTypes
                    .Where(a => subscription.SelectedAccessTypeIds.Contains(a.Id))
                    .ToList();
            }

            if (!string.IsNullOrEmpty(searchString))
            {
                subscriptions = subscriptions
                    .Where(s => s.PackageName.Contains(searchString, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            ViewData["CurrentFilter"] = searchString;
            return View(subscriptions);
        }

        public async Task<IActionResult> Upsert(int? id)
        {
            ViewBag.AccessTypes = await _unitOfWork.AccessType.GetAllAsync();
            Subscription subscription = new Subscription();

            if (id == null || id == 0)
            {
                return PartialView("_Upsert", subscription);
            }
            else
            {
                subscription = await _unitOfWork.Subscription.GetFirstOrDefaultAsync(s => s.Id == id);
                if (subscription == null)
                {
                    return NotFound();
                }

                ViewBag.SelectedAccessTypes = subscription.SelectedAccessTypeIds;
                return PartialView("_Upsert", subscription);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upsert(Subscription subscription, List<int> SelectedAccessTypeIds)
        {
            if (ModelState.IsValid)
            {
                subscription.CalculateFinalPrice();

                if (SelectedAccessTypeIds != null && SelectedAccessTypeIds.Any())
                {
                    subscription.SelectedAccessTypeIds = SelectedAccessTypeIds;
                    subscription.AccessTypes = (await _unitOfWork.AccessType.GetAllAsync())
                        .Where(a => SelectedAccessTypeIds.Contains(a.Id))
                        .ToList();
                }
                else
                {
                    subscription.AccessTypes = new List<AccessType>();
                }

                if (subscription.Id == 0)
                {
                    await _unitOfWork.Subscription.AddAsync(subscription);
                    TempData["success"] = "Subscription created successfully!";
                }
                else
                {
                    _unitOfWork.Subscription.Update(subscription);
                    TempData["success"] = "Subscription updated successfully!";
                }

                await _unitOfWork.SaveAsync();

                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return Json(new { success = true });
                }

                return RedirectToAction(nameof(Index));
            }

            ViewBag.AccessTypes = await _unitOfWork.AccessType.GetAllAsync();
            ViewBag.SelectedAccessTypes = subscription.SelectedAccessTypeIds;

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_Upsert", subscription);
            }

            return View(subscription);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var subscription = await _unitOfWork.Subscription.GetFirstOrDefaultAsync(s => s.Id == id);
            if (subscription == null)
            {
                return NotFound();
            }
            return PartialView("_DeletePartial", subscription);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var subscription = await _unitOfWork.Subscription.GetFirstOrDefaultAsync(s => s.Id == id);
            if (subscription == null)
            {
                return NotFound();
            }

            _unitOfWork.Subscription.Remove(subscription);
            await _unitOfWork.SaveAsync();
            TempData["success"] = "Subscription deleted successfully!";

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new { success = true });
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var subscription = await _unitOfWork.Subscription.GetFirstOrDefaultAsync(s => s.Id == id);
            if (subscription == null)
            {
                return NotFound();
            }
            return View(subscription);
        }
    }
}
