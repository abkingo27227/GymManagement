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
            // Fetch all subscriptions
            var subscriptions = await _unitOfWork.Subscription.GetAllAsync();

            // Fetch all access types in one query to reduce database calls
            var allAccessTypes = await _unitOfWork.AccessType.GetAllAsync();

            // Assign access types to subscriptions efficiently
            foreach (var subscription in subscriptions)
            {
                subscription.AccessTypes = allAccessTypes
                    .Where(a => subscription.SelectedAccessTypeIds.Contains(a.Id))
                    .ToList();
            }

            // Filter based on the search string if provided
            if (!string.IsNullOrEmpty(searchString))
            {
                subscriptions = subscriptions
                    .Where(s => s.PackageName.Contains(searchString, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            // Pass the search value back to the view
            ViewData["CurrentFilter"] = searchString;

            return View(subscriptions);
        }


        // GET: Subscription/Upsert
        public async Task<IActionResult> Upsert(int? id)
        {
            ViewBag.AccessTypes = await _unitOfWork.AccessType.GetAllAsync();

            Subscription subscription = new Subscription();

            if (id == null || id == 0)
            {
                // Create mode: If id is not provided, we are in the "create" mode
                return PartialView("_UpsertPartial", subscription); // Return a partial view for the modal
            }
            else
            {
                // Edit mode: Fetch the existing subscription to edit
                subscription = await _unitOfWork.Subscription.GetFirstOrDefaultAsync(s => s.Id == id);
                if (subscription == null)
                {
                    return NotFound();
                }

                ViewBag.SelectedAccessTypes = subscription.SelectedAccessTypeIds;
                return PartialView("_UpsertPartial", subscription); // Return a partial view for the modal
            }
        }

        // POST: Subscription/Upsert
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
                    // Create new subscription
                    await _unitOfWork.Subscription.AddAsync(subscription);
                    TempData["success"] = "Subscription created successfully!";
                }
                else
                {
                    // Update existing subscription
                    _unitOfWork.Subscription.Update(subscription);
                    TempData["success"] = "Subscription updated successfully!";
                }

                // Save changes asynchronously
                await _unitOfWork.SaveAsync();

                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    // Return JSON response for AJAX requests
                    return Json(new { success = true });
                }

                // Redirect to the Index view after saving
                return RedirectToAction(nameof(Index));
            }

            // If validation fails, return the view with current subscription data to show validation errors
            ViewBag.AccessTypes = await _unitOfWork.AccessType.GetAllAsync();
            ViewBag.SelectedAccessTypes = subscription.SelectedAccessTypeIds;

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                // Return partial view with validation errors for AJAX requests
                return PartialView("_UpsertPartial", subscription);
            }

            return View(subscription);
        }

        // GET: Subscription/Delete
        public async Task<IActionResult> Delete(int id)
        {
            var subscription = await _unitOfWork.Subscription.GetFirstOrDefaultAsync(s => s.Id == id);

            if (subscription == null)
            {
                return NotFound();
            }

            return PartialView("_DeletePartial", subscription); // Return a partial view for the modal
        }

        // POST: Subscription/Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var subscription = await _unitOfWork.Subscription.GetFirstOrDefaultAsync(s => s.Id == id);

            if (subscription == null)
            {
                return NotFound();
            }

            // Delete the subscription from the database
            _unitOfWork.Subscription.Remove(subscription);
            await _unitOfWork.SaveAsync(); // Commit the deletion

            // Set TempData for success message
            TempData["success"] = "Subscription deleted successfully!";

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                // Return JSON response for AJAX requests
                return Json(new { success = true });
            }

            // Redirect back to the index page with the updated list
            return RedirectToAction(nameof(Index));
        }

        // GET: Subscription/Details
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
