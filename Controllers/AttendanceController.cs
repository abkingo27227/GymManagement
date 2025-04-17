// AttendanceController.cs
using Microsoft.AspNetCore.Mvc;
using GymManagement.Models;
using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;
using GymManagement.Models.Repository.IRepositry;

namespace GymManagement.Controllers
{
    public class AttendanceController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public AttendanceController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        }

        // GET: Attendance/Index
        public async Task<IActionResult> Index(string searchString)
        {
            // Fetch all attendances along with associated Member and GymClass details
            var attendances = await _unitOfWork.Attendance.GetAllAsync(includeProperties: "Member,GymClass");

            // Apply search filter if a search string is provided
            if (!string.IsNullOrEmpty(searchString))
            {
                attendances = attendances.Where(a =>
                    a.Member.FullName.Contains(searchString, StringComparison.OrdinalIgnoreCase) ||
                    a.Member.Email.Contains(searchString, StringComparison.OrdinalIgnoreCase) ||
                    a.Member.PhoneNumber.Contains(searchString, StringComparison.OrdinalIgnoreCase)
                );
            }

            // Pass the current search string to the view
            ViewData["CurrentFilter"] = searchString;

            return View(attendances);
        }


        // GET: Attendance/Upsert/{id?}
        public async Task<IActionResult> Upsert(int? id)
        {
            Attendance attendance = new() { AttendanceDate = DateTime.UtcNow };

            if (id.HasValue && id != 0)
            {
                attendance = await _unitOfWork.Attendance.GetFirstOrDefaultAsync(
                    a => a.Id == id,
                    includeProperties: "Member,GymClass");

                if (attendance == null) return NotFound();
            }

            await PopulateDropdowns(attendance.MemberId, attendance.GymClassId);
            return PartialView("_Upsert", attendance);
        }

        // POST: Attendance/Upsert
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upsert(Attendance attendance)
        {
            ModelState.Remove(nameof(Attendance.Member));
            ModelState.Remove(nameof(Attendance.GymClass));

            if (!ModelState.IsValid)
            {
                await PopulateDropdowns(attendance.MemberId, attendance.GymClassId);
                return PartialView("_Upsert", attendance);
            }

            try
            {
                if (attendance.Id == 0)
                {
                    await _unitOfWork.Attendance.AddAsync(attendance);
                    TempData["success"] = "Attendance marked successfully!";
                }
                else
                {
                    _unitOfWork.Attendance.Update(attendance);
                    TempData["success"] = "Attendance updated successfully!";
                }

                await _unitOfWork.SaveAsync();
                return Json(new { success = true, redirectUrl = Url.Action(nameof(Index)) });
            }
            catch (Exception ex)
            {
                TempData["error"] = $"Error: {ex.Message}";
                await PopulateDropdowns(attendance.MemberId, attendance.GymClassId);
                return PartialView("_Upsert", attendance);
            }
        }

        // GET: Member/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var attendance = await _unitOfWork.Attendance.GetFirstOrDefaultAsync(
                m => m.Id == id,
                includeProperties: "Member,GymClass"); // Include related entities

            if (attendance == null)
            {
                return NotFound();
            }

            return PartialView("_DeletePartial", attendance); // Return a partial view for the modal
        }

        // POST: Member/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            // Fetch the member by ID to ensure it exists before deletion
            var attendance = await _unitOfWork.Attendance.GetFirstOrDefaultAsync(a => a.Id == id, includeProperties: "Member,GymClass");

            if (attendance == null)
            {
                return NotFound();  // If member not found, return NotFound status
            }

            // Delete the member from the database
            _unitOfWork.Attendance.Remove(attendance);
            await _unitOfWork.SaveAsync();  // Commit the deletion

            // Set TempData for success message
            TempData["success"] = "attendance deleted successfully!";

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                // Return JSON response for AJAX requests
                return Json(new { success = true });
            }

            // Redirect back to the index page with the updated list
            return RedirectToAction(nameof(Index));
        }


        private async Task PopulateDropdowns(int selectedMemberId = 0, int? selectedGymClassId = null)
        {
            ViewBag.Members = new SelectList(
                await _unitOfWork.Member.GetAllAsync(),
                "Id",
                "FullName",
                selectedMemberId);

            ViewBag.GymClasses = new SelectList(
                await _unitOfWork.GymClass.GetAllAsync(),
                "Id",
                "ClassName",
                selectedGymClassId);
        }
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var attendance = await _unitOfWork.Attendance.GetFirstOrDefaultAsync(
                    a => a.Id == id,
                    includeProperties: "Member,GymClass");

                if (attendance == null)
                    return NotFound();

                return PartialView("_AttendanceDetailsPartial", attendance);
            }
            catch (Exception ex)
            {
                TempData["error"] = "Error loading attendance details.";
                return RedirectToAction("Index");
            }
        }
    }
}