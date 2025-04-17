using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GymManagement.Models;
using System.Linq;
using System.Threading.Tasks;
using GymManagement.Data;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagement.Controllers
{
    public class GymClassController : Controller
    {
        private readonly ApplicationDbContext _context;

        public GymClassController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: GymClass/Index
        public async Task<IActionResult> Index(string searchString)
        {
            var gymClassesQuery = _context.GymClasses.Include(g => g.Trainer).AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                // Convert search string to lowercase once
                var lowerSearchString = searchString.ToLower();

                gymClassesQuery = gymClassesQuery.Where(g =>
                    g.ClassName.ToLower().Contains(lowerSearchString) ||
                    g.Trainer.FullName.ToLower().Contains(lowerSearchString)
                );
            }

            var gymClasses = await gymClassesQuery.ToListAsync();
            ViewData["CurrentFilter"] = searchString;

            return View(gymClasses);
        }

        // GET: GymClass/Upsert/5
        public async Task<IActionResult> Upsert(int? id)
        {
            GymClass gymClass = new GymClass();
            var trainersList = await _context.Trainers.ToListAsync();
            ViewBag.Trainers = new SelectList(trainersList, "Id", "FullName");

            if (id == null || id == 0)
            {
                return PartialView("_Upsert", gymClass);
            }
            else
            {
                gymClass = await _context.GymClasses.FindAsync(id);
                if (gymClass == null)
                {
                    return NotFound();
                }

                return PartialView("_Upsert", gymClass);
            }
        }

        // POST: GymClass/Upsert
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upsert(GymClass gymClass)
        {
            if (ModelState.IsValid)
            {
                if (gymClass.Id == 0)
                {
                    _context.GymClasses.Add(gymClass);
                    TempData["success"] = "Gym class created successfully!";
                }
                else
                {
                    _context.GymClasses.Update(gymClass);
                    TempData["success"] = "Gym class updated successfully!";
                }

                await _context.SaveChangesAsync();

                // Check if the request is AJAX
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return Json(new { success = true, redirectUrl = Url.Action(nameof(Index)) });
                }

                return RedirectToAction(nameof(Index));
            }

            // If model state is invalid, reload the form with validation errors
            var trainersList = await _context.Trainers.ToListAsync();
            ViewBag.Trainers = new SelectList(trainersList, "Id", "FullName");

            // Return partial view for AJAX to update modal
            return PartialView("_Upsert", gymClass);
        }

        // GET: GymClass/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var gymClass = await _context.GymClasses
                .Include(g => g.Trainer)
                .FirstOrDefaultAsync(g => g.Id == id);

            if (gymClass == null)
            {
                return NotFound();
            }

            return PartialView("_DeletePartial", gymClass);
        }

        // POST: GymClass/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var gymClass = await _context.GymClasses.FindAsync(id);
            if (gymClass == null)
            {
                return NotFound();
            }

            _context.GymClasses.Remove(gymClass);
            await _context.SaveChangesAsync();

            TempData["success"] = "Gym class deleted successfully!";
            return RedirectToAction(nameof(Index));
        }

        // GET: GymClass/DetailsPartial/5
        public async Task<IActionResult> DetailsPartial(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }

            var gymClass = await _context.GymClasses
                .Include(g => g.Trainer)
                .FirstOrDefaultAsync(g => g.Id == id);

            if (gymClass == null)
            {
                return NotFound();
            }

            return PartialView("_GymClassDetailsPartial", gymClass);
        }
    }
}