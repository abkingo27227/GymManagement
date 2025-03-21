using Microsoft.AspNetCore.Mvc;
using GymManagement.Models;
using GymManagement.Models.Repository.IRepositry;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient; // For SqlException
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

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

        public IActionResult Index(string searchString)
        {
            // Get all trainers from the database
            var trainers = _unitOfWork.Trainer.GetAll().AsQueryable();

            // Check if search string is not empty or null
            if (!string.IsNullOrEmpty(searchString))
            {
                trainers = trainers.Where(t =>
                    (t.FullName != null && t.FullName.Contains(searchString, StringComparison.OrdinalIgnoreCase)) ||  // Full Name search
                    (t.Email != null && t.Email.Contains(searchString, StringComparison.OrdinalIgnoreCase)) ||  // Email search
                    (t.PhoneNumber != null && t.PhoneNumber.Contains(searchString, StringComparison.OrdinalIgnoreCase)) ||  // Phone search
                    (t.Specialization != null && t.Specialization.Contains(searchString, StringComparison.OrdinalIgnoreCase))  // Specialization search
                );
            }

            // Store the current search string in the ViewData
            ViewData["CurrentFilter"] = searchString;

            // Return the filtered list of trainers to the view
            return View(trainers.ToList());
        }

        public IActionResult Upsert(int? id)
        {
            Trainer trainer = new Trainer();

            if (id == null || id == 0)
            {
                return PartialView("_Upsert", trainer); // Use _Upsert for both Create and Edit
            }
            else
            {
                trainer = _unitOfWork.Trainer.Get(u => u.Id == id);
                if (trainer == null) return NotFound();
                return PartialView("_Upsert", trainer); // Use _Upsert for both Create and Edit
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Upsert(Trainer trainer, IFormFile? file)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    string wwwRootPath = _webHostEnvironment.WebRootPath;

                    if (file != null)
                    {
                        string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                        string trainerPath = Path.Combine(wwwRootPath, @"images\Trainer");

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
                                file.CopyTo(fileStream);
                            }

                            trainer.ProfileImagePath = @"images\Trainer\" + fileName;
                        }
                        catch (Exception ex)
                        {
                            TempData["error"] = $"Error uploading image: {ex.Message}";
                            return PartialView("_Upsert", trainer);
                        }
                    }

                    if (trainer.Id == 0)
                    {
                        _unitOfWork.Trainer.Add(trainer);
                        TempData["success"] = "Trainer created successfully!";
                    }
                    else
                    {
                        _unitOfWork.Trainer.Update(trainer);
                        TempData["success"] = "Trainer updated successfully!";
                    }

                    _unitOfWork.Save();

                    if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    {
                        return Json(new { success = true });
                    }

                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    if (ex.InnerException is SqlException sqlEx && (sqlEx.Number == 2601 || sqlEx.Number == 2627))
                    {
                        // Handle unique constraint violation
                        ModelState.AddModelError("", "Email or phone number already exists.");
                    }
                    else
                    {
                        ModelState.AddModelError("", "An error occurred while saving the trainer.");
                    }
                }
            }

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_Upsert", trainer);
            }

            return View(trainer);
        }

        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0) return NotFound();

            var trainer = _unitOfWork.Trainer.Get(u => u.Id == id);
            if (trainer == null) return NotFound();

            return PartialView("_DeletePartial", trainer);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int? id)
        {
            var trainer = _unitOfWork.Trainer.Get(u => u.Id == id);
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
            _unitOfWork.Save();
            TempData["success"] = "Trainer deleted successfully!";

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new { success = true });
            }

            return RedirectToAction(nameof(Index));
        }
    }
}