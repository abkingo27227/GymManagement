using GymManagement.Models;
using GymManagement.Models.DTOs;
using GymManagement.Models.Repository.IRepositry;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace GymManagement.Controllers
{
    [Authorize(Roles = "Admin,Manager")]
    public class ExpenseCategoriesController : Controller
    {
        private readonly IExpenseCategoryRepository _categoryRepository;
        private readonly IUnitOfWork _unitOfWork;

        public ExpenseCategoriesController(
            IExpenseCategoryRepository categoryRepository,
            IUnitOfWork unitOfWork)
        {
            _categoryRepository = categoryRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<IActionResult> Index()
        {
            var categories = await _categoryRepository.GetActiveCategoriesAsync();
            return View(categories);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ExpenseCategoryDTO categoryDTO)
        {
            if (ModelState.IsValid)
            {
                var category = new ExpenseCategory
                {
                    Name = categoryDTO.Name,
                    Description = categoryDTO.Description,
                    IsActive = categoryDTO.IsActive
                };

                _categoryRepository.Add(category);
                await _unitOfWork.SaveAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(categoryDTO);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var category = await _categoryRepository.GetByIdAsync(id.Value);
            if (category == null) return NotFound();

            var categoryDTO = new ExpenseCategoryDTO
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                IsActive = category.IsActive
            };

            return View(categoryDTO);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ExpenseCategoryDTO categoryDTO)
        {
            if (id != categoryDTO.Id) return NotFound();

            if (ModelState.IsValid)
            {
                var category = await _categoryRepository.GetByIdAsync(id);
                if (category == null) return NotFound();

                category.Name = categoryDTO.Name;
                category.Description = categoryDTO.Description;
                category.IsActive = categoryDTO.IsActive;

                _categoryRepository.Update(category);
                await _unitOfWork.SaveAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(categoryDTO);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var category = await _categoryRepository.GetByIdAsync(id.Value);
            if (category == null) return NotFound();

            return View(category);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category != null)
            {
                category.IsActive = false;
                _categoryRepository.Update(category);
                await _unitOfWork.SaveAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> CategoryExists(int id)
        {
            return await _categoryRepository.GetByIdAsync(id) != null;
        }
    }
}