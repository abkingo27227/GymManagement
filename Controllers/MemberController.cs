using Microsoft.AspNetCore.Mvc;
using GymManagement.Models;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;
using GymManagement.Models.Repository.IRepositry;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient; // Updated namespace

namespace GymManagement.Controllers
{
    public class MemberController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public MemberController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Dashboard()
        {
            return View(); // Create a Dashboard.cshtml view in Views/Member
        }

        // GET: Member/Index
        public async Task<IActionResult> Index(string searchString)
        {
            // Fetch all members along with their associated Trainer and Subscription details
            var members = await _unitOfWork.Member.GetAllAsync(includeProperties: "Trainer,Subscription");

            // Apply search filter if a search string is provided
            if (!string.IsNullOrEmpty(searchString))
            {
                members = members.Where(m =>
                    m.FullName.Contains(searchString, StringComparison.OrdinalIgnoreCase) ||
                    m.Email.Contains(searchString, StringComparison.OrdinalIgnoreCase) ||
                    m.PhoneNumber.Contains(searchString, StringComparison.OrdinalIgnoreCase)
                );
            }

            // Pass the current search string to the view
            ViewData["CurrentFilter"] = searchString;

            return View(members);
        }

        // GET: Member/Upsert/5
        // GET: Member/Upsert
        public async Task<IActionResult> Upsert(int? id)
        {
            Member member = new Member();

            // Get the list of trainers and subscriptions to populate the dropdowns
            ViewBag.Trainers = new SelectList(await _unitOfWork.Trainer.GetAllAsync(), "Id", "FullName");
            ViewBag.Subscriptions = new SelectList(await _unitOfWork.Subscription.GetAllAsync(), "Id", "PackageName");

            if (id == null || id == 0)
            {
                // Create mode: If id is not provided, we are in the "create" mode
                return PartialView("_Upsert", member); // Return the _Upsert view (modal) for creation
            }
            else
            {
                // Edit mode: Fetch the existing member to edit
                member = await _unitOfWork.Member.GetAsync(id.Value);
                if (member == null)
                {
                    return NotFound();
                }

                return PartialView("_Upsert", member); // Return the _Upsert view (modal) for editing
            }
        }

        // POST: Member/Upsert
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upsert(Member member, bool noTrainer)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // If "No Trainer" checkbox is checked, set TrainerId to null
                    if (noTrainer)
                    {
                        member.TrainerId = null;
                    }

                    // Check if it's a new member or an existing one
                    if (member.Id == 0)
                    {
                        // Create new member
                        await _unitOfWork.Member.AddAsync(member);
                        TempData["success"] = "Member created successfully!";
                    }
                    else
                    {
                        // Update existing member
                        _unitOfWork.Member.Update(member);
                        TempData["success"] = "Member updated successfully!";
                    }

                    // Save changes asynchronously
                    await _unitOfWork.SaveAsync();

                    if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    {
                        // Return JSON response for AJAX requests
                        return Json(new { success = true });
                    }

                    // Redirect to the Index view after saving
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
                        ModelState.AddModelError("", "An error occurred while saving the member.");
                    }
                }
            }

            // If validation fails, return the view with current member data to show validation errors
            ViewBag.Trainers = new SelectList(await _unitOfWork.Trainer.GetAllAsync(), "Id", "FullName");
            ViewBag.Subscriptions = new SelectList(await _unitOfWork.Subscription.GetAllAsync(), "Id", "PackageName");

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                // Return partial view with validation errors for AJAX requests
                return PartialView("_Upsert", member);
            }

            return View(member);
        }

        // GET: Member/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var member = await _unitOfWork.Member.GetFirstOrDefaultAsync(
                m => m.Id == id,
                includeProperties: "Trainer,Subscription"); // Include related entities

            if (member == null)
            {
                return NotFound();
            }

            return PartialView("_DeletePartial", member); // Return a partial view for the modal
        }

        // POST: Member/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            // Fetch the member by ID to ensure it exists before deletion
            var member = await _unitOfWork.Member.GetAsync(id);
            if (member == null)
            {
                return NotFound();  // If member not found, return NotFound status
            }

            // Delete the member from the database
            _unitOfWork.Member.Remove(member);
            await _unitOfWork.SaveAsync();  // Commit the deletion

            // Set TempData for success message
            TempData["success"] = "Member deleted successfully!";

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                // Return JSON response for AJAX requests
                return Json(new { success = true });
            }

            // Redirect back to the index page with the updated list
            return RedirectToAction(nameof(Index));
        }

        // GET: Member/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var member = await _unitOfWork.Member.GetFirstOrDefaultAsync(
                m => m.Id == id,
                includeProperties: "Trainer,Subscription");

            if (member == null)
            {
                return NotFound();
            }

            return View(member);
        }
    }
}