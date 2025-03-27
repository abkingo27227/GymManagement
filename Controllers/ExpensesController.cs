using GymManagement.Models;
using GymManagement.Models.DTOs;
using GymManagement.Models.Repository.IRepositry;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Security.Claims;
using System.Threading.Tasks;

namespace GymManagement.Controllers
{
   
    public class ExpensesController : Controller
    {
        private readonly IExpenseRepository _expenseRepository;
        private readonly IExpenseCategoryRepository _categoryRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<ExpensesController> _logger;
        private readonly IWebHostEnvironment _env;

        public ExpensesController(
            IExpenseRepository expenseRepository,
            IExpenseCategoryRepository categoryRepository,
            IUnitOfWork unitOfWork,
            ILogger<ExpensesController> logger,
            IWebHostEnvironment env)
        {
            _expenseRepository = expenseRepository;
            _categoryRepository = categoryRepository;
            _unitOfWork = unitOfWork;
            _logger = logger;
            _env = env;
        }

        public async Task<IActionResult> Index(DateTime? startDate, DateTime? endDate, int? categoryId, ExpenseStatus? status)
        {
            try
            {
                // Set default date range (last 30 days)
                var defaultStartDate = DateTime.Today.AddMonths(-1);
                var defaultEndDate = DateTime.Today;

                // Validate date range
                if (startDate.HasValue && endDate.HasValue && endDate < startDate)
                {
                    ModelState.AddModelError("", "End date cannot be before start date");
                    endDate = startDate.Value.AddDays(1);
                }

                ViewData["StartDate"] = startDate ?? defaultStartDate;
                ViewData["EndDate"] = endDate ?? defaultEndDate;
                ViewData["CategoryId"] = categoryId;
                ViewData["Status"] = status;

                // Build the filter expression
                Expression<Func<Expense, bool>> filter = e =>
                    (!startDate.HasValue || e.ExpenseDate.Date >= startDate.Value.Date) &&
                    (!endDate.HasValue || e.ExpenseDate.Date <= endDate.Value.Date) &&
                    (!categoryId.HasValue || e.ExpenseCategoryId == categoryId.Value) &&
                    (!status.HasValue || e.Status == status.Value) &&
                    e.Status != ExpenseStatus.Deleted; // Exclude deleted expenses

                var expenses = await _expenseRepository.GetAllAsync(
                    includeProperties: "ExpenseCategory",
                    filter: filter
                );

                // Calculate totals for display
                ViewData["TotalAmount"] = expenses.Sum(e => e.Amount);
                ViewData["ApprovedAmount"] = expenses
                    .Where(e => e.Status == ExpenseStatus.Approved)
                    .Sum(e => e.Amount);
                ViewData["PendingAmount"] = expenses
                    .Where(e => e.Status == ExpenseStatus.Pending)
                    .Sum(e => e.Amount);

                await PopulateViewData(categoryId, status);

                return View(expenses.OrderByDescending(e => e.ExpenseDate).ToList());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading expenses index");
                TempData["ErrorMessage"] = "An error occurred while loading expenses. Please try again.";
                return RedirectToAction("Index", "Home");
            }
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            try
            {
                await PopulateViewData();
                // Set default values
                var model = new ExpenseDTO
                {
                    ExpenseDate = DateTime.Today,
                    PaymentMethod = "Cash",  // Default payment method
                    Status = ExpenseStatus.Pending
                };
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading create expense form");
                TempData["ErrorMessage"] = "An error occurred while loading the form. Please try again.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ExpenseDTO expenseDTO, IFormFile receiptImage)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    // Validate receipt image if provided
                    if (receiptImage != null && !ValidateReceiptImage(receiptImage, out string errorMessage))
                    {
                        ModelState.AddModelError("receiptImage", errorMessage);
                        await PopulateViewData();
                        return View(expenseDTO);
                    }

                    var expense = MapExpenseDtoToEntity(expenseDTO);

                    // Handle receipt image upload
                    if (receiptImage != null && receiptImage.Length > 0)
                    {
                        expense.ReceiptImagePath = await UploadReceiptImage(receiptImage);
                    }

                    await _expenseRepository.AddAsync(expense);
                    await _unitOfWork.SaveAsync();

                    TempData["SuccessMessage"] = "Expense created successfully!";
                    return RedirectToAction(nameof(Index));
                }

                await PopulateViewData();
                return View(expenseDTO);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating expense");
                TempData["ErrorMessage"] = "An error occurred while creating the expense. Please try again.";
                await PopulateViewData();
                return View(expenseDTO);
            }
        }

        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var expense = await _expenseRepository.GetAsync(id);
                if (expense == null)
                {
                    TempData["ErrorMessage"] = "Expense not found.";
                    return RedirectToAction(nameof(Index));
                }

                var expenseDTO = MapExpenseEntityToDto(expense);
                await PopulateViewData();

                return View(expenseDTO);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error loading edit form for expense ID {id}");
                TempData["ErrorMessage"] = "An error occurred while loading the expense. Please try again.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ExpenseDTO expenseDTO, IFormFile receiptImage)
        {
            try
            {
                if (id != expenseDTO.Id)
                {
                    TempData["ErrorMessage"] = "Expense ID mismatch.";
                    return RedirectToAction(nameof(Index));
                }

                if (ModelState.IsValid)
                {
                    var expense = await _expenseRepository.GetAsync(id);
                    if (expense == null)
                    {
                        TempData["ErrorMessage"] = "Expense not found.";
                        return RedirectToAction(nameof(Index));
                    }

                    // Validate receipt image if provided
                    if (receiptImage != null && !ValidateReceiptImage(receiptImage, out string errorMessage))
                    {
                        ModelState.AddModelError("receiptImage", errorMessage);
                        await PopulateViewData();
                        return View(expenseDTO);
                    }

                    UpdateExpenseFromDto(expense, expenseDTO);

                    // Handle receipt image upload if new image provided
                    if (receiptImage != null && receiptImage.Length > 0)
                    {
                        // Delete old image if exists
                        if (!string.IsNullOrEmpty(expense.ReceiptImagePath))
                        {
                            DeleteReceiptImage(expense.ReceiptImagePath);
                        }

                        expense.ReceiptImagePath = await UploadReceiptImage(receiptImage);
                    }

                    _expenseRepository.Update(expense);
                    await _unitOfWork.SaveAsync();

                    TempData["SuccessMessage"] = "Expense updated successfully!";
                    return RedirectToAction(nameof(Index));
                }

                await PopulateViewData();
                return View(expenseDTO);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating expense ID {id}");
                TempData["ErrorMessage"] = "An error occurred while updating the expense. Please try again.";
                await PopulateViewData();
                return View(expenseDTO);
            }
        }

        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var expense = await _expenseRepository.GetAsync(id, includeProperties: "ExpenseCategory");
                if (expense == null)
                {
                    TempData["ErrorMessage"] = "Expense not found.";
                    return RedirectToAction(nameof(Index));
                }

                return View(expense);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error loading delete confirmation for expense ID {id}");
                TempData["ErrorMessage"] = "An error occurred while loading the expense. Please try again.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var expense = await _expenseRepository.GetAsync(id);
                if (expense == null)
                {
                    TempData["ErrorMessage"] = "Expense not found.";
                    return RedirectToAction(nameof(Index));
                }

                expense.Status = ExpenseStatus.Deleted;
                expense.DeletedDate = DateTime.UtcNow;
                expense.DeletedBy = User.FindFirstValue(ClaimTypes.NameIdentifier);

                _expenseRepository.Update(expense);
                await _unitOfWork.SaveAsync();

                TempData["SuccessMessage"] = "Expense deleted successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting expense ID {id}");
                TempData["ErrorMessage"] = "An error occurred while deleting the expense. Please try again.";
                return RedirectToAction(nameof(Index));
            }
        }

        public async Task<IActionResult> Approve(int id)
        {
            try
            {
                var expense = await _expenseRepository.GetAsync(id);
                if (expense == null)
                {
                    TempData["ErrorMessage"] = "Expense not found.";
                    return RedirectToAction(nameof(Index));
                }

                expense.Status = ExpenseStatus.Approved;
                expense.ApprovedDate = DateTime.UtcNow;
                expense.ApprovedBy = User.FindFirstValue(ClaimTypes.NameIdentifier);

                _expenseRepository.Update(expense);
                await _unitOfWork.SaveAsync();

                TempData["SuccessMessage"] = "Expense approved successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error approving expense ID {id}");
                TempData["ErrorMessage"] = "An error occurred while approving the expense. Please try again.";
                return RedirectToAction(nameof(Index));
            }
        }

        #region Private Helper Methods

        private async Task PopulateViewData(int? categoryId = null, ExpenseStatus? status = null)
        {
            try
            {
                var categories = await _categoryRepository.GetActiveCategoriesAsync();
                if (categories == null || !categories.Any())
                {
                    _logger.LogWarning("No active expense categories found");
                    categories = new List<ExpenseCategory>(); // Return empty list instead of null
                }

                ViewData["Categories"] = new SelectList(categories, "Id", "Name", categoryId);

                ViewData["StatusList"] = new SelectList(
                    Enum.GetValues(typeof(ExpenseStatus))
                        .Cast<ExpenseStatus>()
                        .Where(s => s != ExpenseStatus.Deleted),
                    status);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error populating view data");
                ViewData["Categories"] = new SelectList(new List<ExpenseCategory>(), "Id", "Name");
                ViewData["StatusList"] = new SelectList(Enum.GetValues(typeof(ExpenseStatus))
                    .Cast<ExpenseStatus>()
                    .Where(s => s != ExpenseStatus.Deleted));
            }
        }

        private bool ValidateReceiptImage(IFormFile file, out string errorMessage)
        {
            errorMessage = null;

            if (file.Length > 5 * 1024 * 1024) // 5MB limit
            {
                errorMessage = "File size exceeds 5MB limit";
                return false;
            }

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".pdf" };
            var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(fileExtension))
            {
                errorMessage = "Only JPG, PNG, or PDF files are allowed";
                return false;
            }

            return true;
        }

        private async Task<string> UploadReceiptImage(IFormFile file)
        {
            var uploadsFolder = Path.Combine(_env.WebRootPath, "receipts");
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            var uniqueFileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return $"/receipts/{uniqueFileName}";
        }

        private void DeleteReceiptImage(string imagePath)
        {
            if (!string.IsNullOrEmpty(imagePath))
            {
                var filePath = Path.Combine(_env.WebRootPath, imagePath.TrimStart('/'));
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
            }
        }

        private Expense MapExpenseDtoToEntity(ExpenseDTO dto)
        {
            return new Expense
            {
                ExpenseCategoryId = dto.ExpenseCategoryId,
                Description = dto.Description,
                Amount = dto.Amount,
                ExpenseDate = dto.ExpenseDate,
                PaymentMethod = dto.PaymentMethod,
                Notes = dto.Notes,
                ReceiptNumber = dto.ReceiptNumber,
                Status = dto.Status,
                EnteredBy = User.FindFirstValue(ClaimTypes.NameIdentifier),
                IsRecurring = dto.IsRecurring,
                RecurrenceInterval = dto.IsRecurring && !string.IsNullOrEmpty(dto.RecurrenceInterval)
                    ? Enum.Parse<RecurrenceInterval>(dto.RecurrenceInterval)
                    : null,
                RecurrenceFrequency = dto.IsRecurring ? dto.RecurrenceFrequency : null,
                RecurrenceEndDate = dto.IsRecurring ? dto.RecurrenceEndDate : null
            };
        }

        private ExpenseDTO MapExpenseEntityToDto(Expense entity)
        {
            return new ExpenseDTO
            {
                Id = entity.Id,
                ExpenseCategoryId = entity.ExpenseCategoryId,
                Description = entity.Description,
                Amount = entity.Amount,
                ExpenseDate = entity.ExpenseDate,
                PaymentMethod = entity.PaymentMethod,
                Notes = entity.Notes,
                ReceiptNumber = entity.ReceiptNumber,
                ReceiptImagePath = entity.ReceiptImagePath,
                Status = entity.Status,
                IsRecurring = entity.IsRecurring,
                RecurrenceInterval = entity.RecurrenceInterval?.ToString(),
                RecurrenceFrequency = entity.RecurrenceFrequency,
                RecurrenceEndDate = entity.RecurrenceEndDate
            };
        }

        private void UpdateExpenseFromDto(Expense expense, ExpenseDTO dto)
        {
            expense.ExpenseCategoryId = dto.ExpenseCategoryId;
            expense.Description = dto.Description;
            expense.Amount = dto.Amount;
            expense.ExpenseDate = dto.ExpenseDate;
            expense.PaymentMethod = dto.PaymentMethod;
            expense.Notes = dto.Notes;
            expense.ReceiptNumber = dto.ReceiptNumber;
            expense.IsRecurring = dto.IsRecurring;
            expense.RecurrenceInterval = dto.IsRecurring && !string.IsNullOrEmpty(dto.RecurrenceInterval)
                ? Enum.Parse<RecurrenceInterval>(dto.RecurrenceInterval)
                : null;
            expense.RecurrenceFrequency = dto.IsRecurring ? dto.RecurrenceFrequency : null;
            expense.RecurrenceEndDate = dto.IsRecurring ? dto.RecurrenceEndDate : null;
        }

        #endregion
    }
}