using Microsoft.AspNetCore.Mvc;
using GymManagement.Models;
using System.Linq;
using System.Threading.Tasks;
using GymManagement.Models.Repository.IRepositry;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagement.Controllers
{
    public class ExpenseController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<ExpenseController> _logger;

        public ExpenseController(IUnitOfWork unitOfWork, ILogger<ExpenseController> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<IActionResult> Index(string searchString)
        {
            try
            {
                var expenses = await _unitOfWork.Expense.GetAllAsync(includeProperties: "ExpenseCategory");

                if (!string.IsNullOrEmpty(searchString))
                {
                    expenses = expenses.Where(e =>
                        e.Name.Contains(searchString, StringComparison.OrdinalIgnoreCase) ||
                        (e.ExpenseCategory != null && e.ExpenseCategory.Name.Contains(searchString, StringComparison.OrdinalIgnoreCase)) ||
                        e.PaymentMethod.Contains(searchString, StringComparison.OrdinalIgnoreCase)
                    ).ToList();
                }

                ViewData["CurrentFilter"] = searchString;
                return View(expenses);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading expense index");
                TempData["error"] = "Error loading expenses";
                return RedirectToAction("Index", "Home");
            }
        }

        public async Task<IActionResult> Upsert(int? id)
        {
            try
            {
                await PopulateCategories();

                if (id == null || id == 0)
                {
                    // Create new
                    return PartialView("_Upsert", new Expense());
                }

                // Update existing
                var expense = await _unitOfWork.Expense.GetFirstOrDefaultAsync(e => e.Id == id);
                if (expense == null)
                {
                    return NotFound();
                }
                return PartialView("_Upsert", expense);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading expense upsert view");
                return Json(new { success = false, error = "Error loading form" });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upsert(Expense expense)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    if (expense.Id == 0)
                    {
                        await _unitOfWork.Expense.AddAsync(expense);
                        TempData["success"] = "Expense created successfully";
                    }
                    else
                    {
                        _unitOfWork.Expense.Update(expense);
                        TempData["success"] = "Expense updated successfully";
                    }

                    await _unitOfWork.SaveAsync();
                    return Json(new { success = true });
                }

                await PopulateCategories();
                return PartialView("_Upsert", expense);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving expense");
                TempData["error"] = "Error saving expense";
                await PopulateCategories();
                return PartialView("_Upsert", expense);
            }
        }

        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var expense = await _unitOfWork.Expense.GetFirstOrDefaultAsync(e => e.Id == id, includeProperties: "ExpenseCategory");
                if (expense == null)
                {
                    return NotFound();
                }
                return PartialView("_DeletePartial", expense);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading delete confirmation");
                return Json(new { success = false, error = "Error loading delete confirmation" });
            }
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var expense = await _unitOfWork.Expense.GetFirstOrDefaultAsync(e => e.Id == id);
                if (expense == null)
                {
                    return NotFound();
                }

                _unitOfWork.Expense.Remove(expense);
                await _unitOfWork.SaveAsync();
                TempData["success"] = "Expense deleted successfully";
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting expense");
                TempData["error"] = "Error deleting expense";
                return Json(new { success = false });
            }
        }

        public async Task<IActionResult> DetailsPartial(int? id)
        {
            try
            {
                if (id == null || id == 0)
                {
                    return NotFound();
                }

                var expense = await _unitOfWork.Expense.GetFirstOrDefaultAsync(
                    e => e.Id == id,
                    includeProperties: "ExpenseCategory"
                );

                if (expense == null)
                {
                    return NotFound();
                }

                return PartialView("_ExpenseDetailsPartial", expense);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading expense details");
                TempData["error"] = "Error loading expense details";
                return Json(new { success = false, error = "Error loading details" });
            }
        }

        private async Task PopulateCategories()
        {
            try
            {
                var categories = await _unitOfWork.ExpenseCategory.GetAllAsync();
                ViewBag.Categories = new SelectList(categories, "Id", "Name");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading categories");
                ViewBag.Categories = new SelectList(Enumerable.Empty<SelectListItem>());
            }
        }
    }
}