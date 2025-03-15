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
        public async Task<IActionResult> Index()
        {
            var attendances = await _unitOfWork.Attendance.GetAllAsync(includeProperties: "Member,GymClass");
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
            // Clear model state for dropdown-bound properties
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



        // GET: Attendance/Delete/{id}
        public async Task<IActionResult> Delete(int id)
        {
            var attendance = await _unitOfWork.Attendance.GetFirstOrDefaultAsync(
                a => a.Id == id,
                includeProperties: "Member,GymClass"
            );

            if (attendance == null)
            {
                return NotFound();
            }

            return PartialView("_DeletePartial", attendance);
        }

        // POST: Attendance/Delete/{id}
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var attendance = await _unitOfWork.Attendance.GetFirstOrDefaultAsync(a => a.Id == id);

            if (attendance == null)
            {
                return Json(new { success = false, message = "Attendance record not found." });
            }

            try
            {
                _unitOfWork.Attendance.Remove(attendance);
                await _unitOfWork.SaveAsync();
                TempData["success"] = "Attendance deleted successfully!";
                return Json(new { success = true, redirectUrl = Url.Action(nameof(Index)) });
            }
            catch (Exception ex)
            {
                TempData["error"] = $"Error deleting attendance: {ex.Message}";
                return Json(new { success = false, message = ex.Message });
            }
        }
        #region Helpers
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
        #endregion
    }
}