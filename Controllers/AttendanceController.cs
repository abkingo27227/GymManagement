using Microsoft.AspNetCore.Mvc;
using GymManagement.Models;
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
            _unitOfWork = unitOfWork;
        }

        // GET: Attendance/Upsert/5
        public async Task<IActionResult> Upsert(int? id)
        {
            Attendance attendance = new Attendance();

            // Populate dropdowns
            var members = await _unitOfWork.Member.GetAllAsync();
            var gymClasses = await _unitOfWork.GymClass.GetAllAsync();

            ViewBag.Members = new SelectList(members, "Id", "FullName");
            ViewBag.GymClasses = new SelectList(gymClasses, "Id", "ClassName");

            if (id == null || id == 0)
            {
                // Create mode
                return View(attendance);
            }
            else
            {
                // Edit mode
                attendance = await _unitOfWork.Attendance.GetFirstOrDefaultAsync(a => a.Id == id);
                if (attendance == null)
                {
                    return NotFound();
                }
                return View(attendance);
            }
        }

        // POST: Attendance/Upsert
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upsert(Attendance attendance)
        {
            // Clear existing ModelState errors to avoid duplication
            ModelState.Clear();

            // Custom validation
            if (attendance.MemberId == 0)
            {
                ModelState.AddModelError("MemberId", "Please select a member.");
            }
            if (attendance.IsClassAttendance && attendance.GymClassId == null)
            {
                ModelState.AddModelError("GymClassId", "Gym class is required for class attendance.");
            }

            // Ensure the model is valid
            if (ModelState.IsValid)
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
                return RedirectToAction(nameof(Index)); // Redirect to Index
            }

            // Repopulate dropdowns on validation error
            ViewBag.Members = new SelectList(await _unitOfWork.Member.GetAllAsync(), "Id", "FullName");
            ViewBag.GymClasses = new SelectList(await _unitOfWork.GymClass.GetAllAsync(), "Id", "ClassName");
            return View(attendance);
        }

        // GET: Attendance/Index
        public async Task<IActionResult> Index()
        {
            var attendances = await _unitOfWork.Attendance.GetAllAsync(includeProperties: "Member,GymClass");
            return View(attendances);
        }

        // GET: Attendance/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var attendance = await _unitOfWork.Attendance.GetFirstOrDefaultAsync(
                a => a.Id == id,
                includeProperties: "Member,GymClass");

            if (attendance == null)
            {
                return NotFound();
            }

            return View(attendance);
        }

        // POST: Attendance/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var attendance = await _unitOfWork.Attendance.GetFirstOrDefaultAsync(a => a.Id == id);
            if (attendance == null)
            {
                return NotFound();
            }

            _unitOfWork.Attendance.Remove(attendance);
            await _unitOfWork.SaveAsync();

            TempData["success"] = "Attendance deleted successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}