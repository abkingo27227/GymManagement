using Microsoft.AspNetCore.Mvc;
using GymManagement.Models;
using GymManagement.Models.Repository.IRepositry;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Linq.Expressions;

namespace GymManagement.Controllers
{
    public class AccessTypeController : Controller
    {
        private readonly IAccessTypeRepository _accessTypeRepository;

        public AccessTypeController(IAccessTypeRepository accessTypeRepository)
        {
            _accessTypeRepository = accessTypeRepository;
        }

        public async Task<IActionResult> Index(string searchString)
        {
            // Fetch all access types
            var accessTypes = await _accessTypeRepository.GetAllAsync();

            // Apply search filter if a search string is provided
            if (!string.IsNullOrEmpty(searchString))
            {
                accessTypes = accessTypes.Where(a =>
                    a.Name.Contains(searchString, StringComparison.OrdinalIgnoreCase) ||
                    a.Description.Contains(searchString, StringComparison.OrdinalIgnoreCase)
                );
            }

            // Pass the current search string to the view
            ViewData["CurrentFilter"] = searchString;

            return View(accessTypes);
        }

        // GET: AccessType/Upsert/5 (Edit)
        // GET: AccessType/Upsert (Create)
        public async Task<IActionResult> Upsert(int? id)
        {
            AccessType accessType = new AccessType();

            if (id.HasValue)
            {
                accessType = await _accessTypeRepository.GetFirstOrDefaultAsync(a => a.Id == id.Value);
                if (accessType == null)
                {
                    return NotFound();
                }
            }

            return PartialView("_UpsertPartial", accessType);
        }

        // POST: AccessType/Upsert
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upsert(AccessType accessType)
        {
            if (ModelState.IsValid)
            {
                if (accessType.Id == 0)
                {
                    await _accessTypeRepository.AddAsync(accessType);
                    TempData["success"] = "AccessType created successfully!";
                }
                else
                {
                    _accessTypeRepository.Update(accessType);
                    TempData["success"] = "AccessType updated successfully!";
                }

                await _accessTypeRepository.SaveAsync();

                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return Json(new { success = true });
                }

                return RedirectToAction(nameof(Index));
            }

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_UpsertPartial", accessType);
            }

            return View(accessType);
        }

        // GET: AccessType/Details/5
        public async Task<IActionResult> Details(int id)
        {
            AccessType accessType = await _accessTypeRepository.GetFirstOrDefaultAsync(a => a.Id == id);
            if (accessType == null)
            {
                return NotFound();
            }

            return PartialView("_DetailsPartial", accessType);
        }

        // GET: AccessType/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            AccessType accessType = await _accessTypeRepository.GetFirstOrDefaultAsync(a => a.Id == id);
            if (accessType == null)
            {
                return NotFound();
            }

            return PartialView("_DeletePartial", accessType);
        }

        // POST: AccessType/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            AccessType accessType = await _accessTypeRepository.GetFirstOrDefaultAsync(a => a.Id == id);
            if (accessType == null)
            {
                return NotFound();
            }

            _accessTypeRepository.Delete(accessType);
            await _accessTypeRepository.SaveAsync();

            TempData["success"] = "AccessType deleted successfully!";

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new { success = true });
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
