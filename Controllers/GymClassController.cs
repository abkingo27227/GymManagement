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
            // Fetch all gym classes with associated Trainer details
            var gymClassesQuery = _context.GymClasses.Include(g => g.Trainer).AsQueryable();

            // Apply search filter if a search string is provided
            if (!string.IsNullOrEmpty(searchString))
            {
                gymClassesQuery = gymClassesQuery.Where(g =>
                    g.ClassName.Contains(searchString, StringComparison.OrdinalIgnoreCase) ||
                    g.Trainer.FullName.Contains(searchString, StringComparison.OrdinalIgnoreCase)
                );
            }

            // Execute the query asynchronously
            var gymClasses = await gymClassesQuery.ToListAsync();

            // Pass the current search string to the view
            ViewData["CurrentFilter"] = searchString;

            return View(gymClasses);
        }

        // GET: GymClass/Upsert/5
        public async Task<IActionResult> Upsert(int? id)
        {
            GymClass gymClass = new GymClass();

            // Fetch the list of trainers to populate the dropdown
            var trainersList = await _context.Trainers.ToListAsync();
            ViewBag.Trainers = new SelectList(trainersList, "Id", "FullName");

            if (id == null || id == 0)
            {
                // Create mode
                return PartialView("_Upsert", gymClass); // Ensure this matches the actual view name
            }
            else
            {
                // Edit mode
                gymClass = await _context.GymClasses.FindAsync(id);
                if (gymClass == null)
                {
                    return NotFound();
                }

                return PartialView("_Upsert", gymClass); // Ensure this matches the actual view name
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
                    // Create new gym class
                    _context.GymClasses.Add(gymClass);
                    TempData["success"] = "Gym class created successfully!";
                }
                else
                {
                    // Update existing gym class
                    _context.GymClasses.Update(gymClass);
                    TempData["success"] = "Gym class updated successfully!";
                }

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // If model state is invalid, return to the partial view with the current gym class
            ViewBag.Trainers = new SelectList(await _context.Trainers.ToListAsync(), "Id", "FullName");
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

            return PartialView("_DeletePartial", gymClass); // Ensure this matches the actual view name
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
    }
}