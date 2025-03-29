using Microsoft.AspNetCore.Mvc;
using GymManagement.Models;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;
using GymManagement.Models.Repository.IRepositry;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using System;
using System.Linq;

namespace GymManagement.Controllers
{
    public class ExpenseController : Controller
    {
        private readonly IExpenseRepository _expenseRepository;
        private readonly IUnitOfWork _unitOfWork;

        public ExpenseController(IExpenseRepository expenseRepository, IUnitOfWork unitOfWork)
        {
            _expenseRepository = expenseRepository;
            _unitOfWork = unitOfWork;
        }

        // GET: Expense/Index
        public async Task<IActionResult> Index(
            string searchString,
            DateTime? startDate,
            DateTime? endDate,
            int? categoryId,
            ExpenseStatus? status)
        {
            // Default date range (current month)
            startDate ??= new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            endDate ??= startDate.Value.AddMonths(1).AddDays(-1);

            ViewBag.StartDate = startDate.Value.ToString("yyyy-MM-dd");
            ViewBag.EndDate = endDate.Value.ToString("yyyy-MM-dd");

            // Get all expense categories for filter dropdown
            ViewBag.Categories = new SelectList(
                await _unitOfWork.ExpenseCategory.GetAllAsync(),
                "Id",
                "Name",
                categoryId);

            ViewBag.Statuses = new SelectList(
                Enum.GetValues(typeof(ExpenseStatus))
                .Cast<ExpenseStatus>(),
                status);

            // Get filtered expenses
            var expenses = await _expenseRepository.GetAllAsync(
                includeProperties: "ExpenseCategory",
                filter: e =>
                    (string.IsNullOrEmpty(searchString) ||
                    e.Description.Contains(searchString) ||
                    e.Notes.Contains(searchString)) &&
                    (!categoryId.HasValue || e.ExpenseCategoryId == categoryId) &&
                    (!status.HasValue || e.Status == status) &&
                    e.ExpenseDate >= startDate &&
                    e.ExpenseDate <= endDate
            );

            ViewBag.TotalAmount = expenses
                .Where(e => e.Status == ExpenseStatus.Approved)
                .Sum(e => e.Amount);

            ViewBag.CurrentFilter = searchString;

            return View(expenses);
        }

        // GET: Expense/Upsert/5
        public async Task<IActionResult> Upsert(int? id)
        {
            var expense = new Expense
            {
                ExpenseDate = DateTime.Now,
                Status = ExpenseStatus.Pending
            };

            await PopulateDropdowns();

            if (id == null || id == 0)
            {
                return PartialView("_Upsert", expense);
            }

            expense = await _expenseRepository.GetAsync(id.Value, "ExpenseCategory");
            if (expense == null)
            {
                return NotFound();
            }

            return PartialView("_Upsert", expense);
        }

        // POST: Expense/Upsert
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upsert(Expense expense)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    expense.EnteredBy = User.Identity?.Name;

                    if (expense.Id == 0)
                    {
                        await _expenseRepository.AddAsync(expense);
                        TempData["success"] = "Expense created successfully!";
                    }
                    else
                    {
                        _expenseRepository.Update(expense);
                        TempData["success"] = "Expense updated successfully!";
                    }

                    if (IsAjaxRequest())
                    {
                        return Json(new { success = true });
                    }

                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError("", ex.InnerException?.Message ?? "An error occurred while saving.");
                }
            }

            await PopulateDropdowns(expense.ExpenseCategoryId, expense.PaymentMethod);

            return IsAjaxRequest()
                ? PartialView("_Upsert", expense)
                : View(expense);
        }

        // GET: Expense/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var expense = await _expenseRepository.GetAsync(id, "ExpenseCategory");
            return expense == null
                ? NotFound()
                : PartialView("_DeletePartial", expense);
        }

        // POST: Expense/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var expense = await _expenseRepository.GetAsync(id);
            if (expense == null)
            {
                return NotFound();
            }

            expense.Status = ExpenseStatus.Deleted;
            expense.DeletedDate = DateTime.Now;
            expense.DeletedBy = User.Identity?.Name;

            await _unitOfWork.SaveAsync();
            TempData["success"] = "Expense deleted successfully!";

            return IsAjaxRequest()
                ? Json(new { success = true })
                : RedirectToAction(nameof(Index));
        }

        // GET: Expense/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var expense = await _expenseRepository.GetAsync(id, "ExpenseCategory");
            return expense == null
                ? NotFound()
                : View(expense);
        }

        // POST: Expense/Approve/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            await _expenseRepository.ApproveExpenseAsync(id, User.Identity?.Name);
            TempData["success"] = "Expense approved successfully!";

            return IsAjaxRequest()
                ? Json(new { success = true })
                : RedirectToAction(nameof(Index));
        }

        private async Task PopulateDropdowns(int? categoryId = null, string paymentMethod = null)
        {
            ViewBag.Categories = new SelectList(
                await _unitOfWork.ExpenseCategory.GetAllAsync(),
                "Id",
                "Name",
                categoryId);

            ViewBag.PaymentMethods = new SelectList(
                new[] { "Cash", "Credit Card", "Debit Card", "Bank Transfer", "Check" },
                paymentMethod);
        }

        private bool IsAjaxRequest()
        {
            return Request.Headers["X-Requested-With"] == "XMLHttpRequest";
        }
    }
}