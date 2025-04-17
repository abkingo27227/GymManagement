using Microsoft.AspNetCore.Mvc;
using GymManagement.Models;
using Microsoft.EntityFrameworkCore;
using GymManagement.Models.Repository.IRepositry;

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
                    (c.Description != null && c.Description.Contains(searchString, StringComparison.OrdinalIgnoreCase)));
            }

            if (!(showInactive ?? false))
            {
                categories = categories.Where(c => c.IsActive);
            }

            return View(categories.ToList());
        }

        // GET: ExpenseCategory/Upsert/5 or ExpenseCategory/Upsert
        [HttpGet]
        public async Task<IActionResult> Upsert(int? id)
        {
            ExpenseCategory category;

            if (id == null || id == 0)
            {
                category = new ExpenseCategory { IsActive = true };
            }
            else
            {
                category = await _categoryRepo.GetByIdAsync(id.Value);
                if (category == null)
                {
                    return NotFound();
                }
            }

            return PartialView("_UpsertModal", category);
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
                        await _categoryRepo.AddAsync(category);
                        TempData["success"] = "Category created successfully!";
                    }
                    else
                    {
                        _categoryRepo.Update(category);
                        TempData["success"] = "Category updated successfully!";
                    }

                    await _unitOfWork.SaveAsync();
                    return Json(new { success = true });
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError("", "An error occurred while saving the category.");
                }
            }

            return PartialView("_UpsertModal", category);
        }

        // GET: ExpenseCategory/Delete/5 (for modal)
        [HttpGet]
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

            return PartialView("_DeleteModal", category);
        }

        // POST: ExpenseCategory/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var category = await _categoryRepo.GetByIdAsync(id);
            if (category == null)
            {
                return NotFound();
            }

            // Soft delete by setting IsActive to false
            category.IsActive = false;
            _categoryRepo.Update(category);
            await _unitOfWork.SaveAsync();

            TempData["success"] = "Category deactivated successfully!";
            return Json(new { success = true });
        }

        // GET: ExpenseCategory/DetailsPartial/5
        [HttpGet]
        public async Task<IActionResult> DetailsPartial(int id)
        {
            var category = await _categoryRepo.GetByIdAsync(id);
            if (category == null)
            {
                return NotFound();
            }

            // Check if category has associated expenses
            var expenses = await _unitOfWork.Expense.GetAllAsync(filter: e => e.ExpenseCategoryId == id);
            ViewBag.ExpenseCount = expenses.Count();

            return PartialView("_DetailsPartial", category);
        }
    }
}