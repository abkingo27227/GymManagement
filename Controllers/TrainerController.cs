using Microsoft.AspNetCore.Mvc;
using GymManagement.Models;
using GymManagement.Models.Repository.IRepositry;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore; // Added for Include/ThenInclude

namespace GymManagement.Controllers
{
    public class TrainerController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public TrainerController(IUnitOfWork unitOfWork, IWebHostEnvironment webHostEnvironment)
        {
            _unitOfWork = unitOfWork;
            _webHostEnvironment = webHostEnvironment;
        }

        public IActionResult Dashboard() => View();

        public async Task<IActionResult> Index(string searchString)
        {
            var trainers = await _unitOfWork.Trainer.GetAllAsync();

            if (!string.IsNullOrEmpty(searchString))
            {
                trainers = trainers.Where(t =>
                    (t.FullName != null && t.FullName.Contains(searchString, StringComparison.OrdinalIgnoreCase)) ||
                    (t.Email != null && t.Email.Contains(searchString, StringComparison.OrdinalIgnoreCase)) ||
                    (t.PhoneNumber != null && t.PhoneNumber.Contains(searchString, StringComparison.OrdinalIgnoreCase)) ||
                    (t.Specialization != null && t.Specialization.Contains(searchString, StringComparison.OrdinalIgnoreCase)));
            }

            ViewData["CurrentFilter"] = searchString;
            return View(trainers.ToList());
        }

        public async Task<IActionResult> Upsert(int? id)
        {
            Trainer trainer = new Trainer();

            if (id == null || id == 0)
            {
                return PartialView("_Upsert", trainer);
            }
            else
            {
                trainer = await _unitOfWork.Trainer.GetFirstOrDefaultAsync(u => u.Id == id);
                if (trainer == null) return NotFound();
                return PartialView("_Upsert", trainer);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upsert(Trainer trainer, IFormFile? file)
        {
            if (ModelState.IsValid)
            {
                string wwwRootPath = _webHostEnvironment.WebRootPath;

                if (file != null)
                {
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                    string trainerPath = Path.Combine(wwwRootPath, "images", "Trainer");

                    if (!string.IsNullOrEmpty(trainer.ProfileImagePath))
                    {
                        var oldImagePath = Path.Combine(wwwRootPath, trainer.ProfileImagePath.TrimStart('\\'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            try
                            {
                                System.IO.File.Delete(oldImagePath);
                            }
                            catch (Exception ex)
                            {
                                TempData["error"] = $"Error deleting old image: {ex.Message}";
                            }
                        }
                    }

                    if (!Directory.Exists(trainerPath))
                    {
                        Directory.CreateDirectory(trainerPath);
                    }

                    try
                    {
                        using (var fileStream = new FileStream(Path.Combine(trainerPath, fileName), FileMode.Create))
                        {
                            await file.CopyToAsync(fileStream);
                        }
                        trainer.ProfileImagePath = $"images/Trainer/{fileName}";
                    }
                    catch (Exception ex)
                    {
                        TempData["error"] = $"Error uploading image: {ex.Message}";
                        return PartialView("_Upsert", trainer);
                    }
                }

                if (trainer.Id == 0)
                {
                    await _unitOfWork.Trainer.AddAsync(trainer);
                    TempData["success"] = "Trainer created successfully!";
                }
                else
                {
                    _unitOfWork.Trainer.Update(trainer);
                    TempData["success"] = "Trainer updated successfully!";
                }

                await _unitOfWork.SaveAsync();

                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return Json(new { success = true });
                }

                return RedirectToAction(nameof(Index));
            }

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_Upsert", trainer);
            }

            return View(trainer);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || id == 0) return NotFound();

            var trainer = await _unitOfWork.Trainer.GetFirstOrDefaultAsync(u => u.Id == id);
            if (trainer == null) return NotFound();

            return PartialView("_DeletePartial", trainer);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int? id)
        {
            var trainer = await _unitOfWork.Trainer.GetFirstOrDefaultAsync(u => u.Id == id);
            if (trainer == null) return NotFound();

            if (!string.IsNullOrEmpty(trainer.ProfileImagePath))
            {
                string wwwRootPath = _webHostEnvironment.WebRootPath;
                string fullPath = Path.Combine(wwwRootPath, trainer.ProfileImagePath.TrimStart('\\'));

                if (System.IO.File.Exists(fullPath))
                {
                    try
                    {
                        System.IO.File.Delete(fullPath);
                    }
                    catch (Exception ex)
                    {
                        TempData["error"] = $"Error deleting image: {ex.Message}";
                        return RedirectToAction(nameof(Index));
                    }
                }
            }

            _unitOfWork.Trainer.Remove(trainer);
            await _unitOfWork.SaveAsync();
            TempData["success"] = "Trainer deleted successfully!";

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new { success = true });
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> DetailsPartial(int? id)
        {
            if (id == null || id == 0) return NotFound();

            var trainer = await _unitOfWork.Trainer.GetFirstOrDefaultAsync(
                u => u.Id == id,
                includeProperties: "Members.Subscription"
            );

            if (trainer == null) return NotFound();

            return PartialView("_TrainerDetailsPartial", trainer);
        }
    }
}