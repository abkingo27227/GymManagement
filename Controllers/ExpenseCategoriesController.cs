using Microsoft.AspNetCore.Mvc;
using GymManagement.Models;
using GymManagement.Models.DTOs;
using GymManagement.Models.Repository.IRepositry;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Controllers
{
    public class ExpenseCategoryController : Controller
    {
        private readonly IExpenseCategoryRepository _categoryRepo;
        private readonly IUnitOfWork _unitOfWork;

        public ExpenseCategoryController(
            IExpenseCategoryRepository categoryRepo,
            IUnitOfWork unitOfWork)
        {
            _categoryRepo = categoryRepo;
            _unitOfWork = unitOfWork;
        }

        // GET: ExpenseCategory/Index
        public async Task<IActionResult> Index(string searchString, bool? showInactive)
        {
            ViewData["CurrentFilter"] = searchString;
            ViewData["ShowInactive"] = showInactive ?? false;

            var categories = await _unitOfWork.ExpenseCategory.GetAllAsync();

            if (!string.IsNullOrEmpty(searchString))
            {
                categories = categories.Where(c =>
                    c.Name.Contains(searchString, StringComparison.OrdinalIgnoreCase) ||
                    (c.Description != null && c.Description.Contains(searchString, StringComparison.OrdinalIgnoreCase))
                );
            }

            if (!(showInactive ?? false))
            {
                categories = categories.Where(c => c.IsActive);
            }

            return View(categories);
        }

        // GET: ExpenseCategory/Upsert/5
        public async Task<IActionResult> Upsert(int? id)
        {
            ExpenseCategory category = new() { IsActive = true };

            if (id == null || id == 0)
            {
                // Create mode
                return PartialView("_Upsert", category);
            }
            else
            {
                // Edit mode
                category = await _categoryRepo.GetByIdAsync(id.Value);
                if (category == null)
                {
                    return NotFound();
                }
                return PartialView("_Upsert", category);
            }
        }

        // POST: ExpenseCategory/Upsert
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upsert(ExpenseCategory category)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (category.Id == 0)
                    {
                        // Create new category
                        await _categoryRepo.AddAsync(category);
                        TempData["success"] = "Category created successfully!";
                    }
                    else
                    {
                        // Update existing category
                        _categoryRepo.Update(category);
                        TempData["success"] = "Category updated successfully!";
                    }

                    await _unitOfWork.SaveAsync();

                    if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    {
                        return Json(new { success = true });
                    }

                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError("", "An error occurred while saving the category.");
                }
            }

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_Upsert", category);
            }

            return View(category);
        }

        // GET: ExpenseCategory/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _categoryRepo.GetByIdAsync(id);
            if (category == null)
            {
                return NotFound();
            }

            // Check if category has associated expenses
            var hasExpenses = await _unitOfWork.Expense.GetAllAsync(filter: e => e.ExpenseCategoryId == id);
            ViewBag.HasExpenses = hasExpenses.Any();

            return PartialView("_DeletePartial", category);
        }

        // POST: ExpenseCategory/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var category = await _categoryRepo.GetByIdAsync(id);
            if (category == null)
            {
                return NotFound();
            }

            // Soft delete by deactivating
            category.IsActive = false;
            _categoryRepo.Update(category);
            await _unitOfWork.SaveAsync();

            TempData["success"] = "Category deactivated successfully!";

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new { success = true });
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: ExpenseCategory/Reactivate/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reactivate(int id)
        {
            var category = await _categoryRepo.GetByIdAsync(id);
            if (category == null)
            {
                return NotFound();
            }

            category.IsActive = true;
            _categoryRepo.Update(category);
            await _unitOfWork.SaveAsync();

            TempData["success"] = "Category reactivated successfully!";

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new { success = true });
            }

            return RedirectToAction(nameof(Index));
        }
    }
}