using GymManagement.Data;
using GymManagement.Models;
using GymManagement.Models.Repository.IRepositry;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Controllers
{
    public class BookingController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public BookingController(IUnitOfWork unitOfWork, IWebHostEnvironment webHostEnvironment)
        {
            _unitOfWork = unitOfWork;
            _webHostEnvironment = webHostEnvironment;
        }

        // GET: Booking/Index
        public async Task<IActionResult> Index()
        {
            // Get all bookings with related Member and GymClass entities
            var bookings = await _unitOfWork.Booking.GetAllAsync("Member,GymClass");

            return View(bookings); // Pass bookings to the view
        }
        public async Task<IActionResult> Upsert(int? id)
        {
            // Initialize ViewBag.Members and ViewBag.GymClasses with empty lists if null
            var members = await _unitOfWork.Member.GetAllAsync() ?? new List<Member>();
            var gymClasses = await _unitOfWork.GymClass.GetAllAsync() ?? new List<GymClass>();

            ViewBag.Members = new SelectList(members, "Id", "FullName");
            ViewBag.GymClasses = new SelectList(gymClasses, "Id", "Name");

            if (id == null || id == 0)  // Create new booking
            {
                return View(new Booking());
            }

            // Edit existing booking
            var booking = await _unitOfWork.Booking.GetFirstOrDefaultAsync(b => b.Id == id);
            if (booking == null) return NotFound(); // If booking is not found

            return View(booking); // Pass the existing booking to the view
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upsert(Booking booking)
        {
            if (!ModelState.IsValid) // If model state is invalid
            {
                // Reinitialize ViewBag.Members and ViewBag.GymClasses
                var members = await _unitOfWork.Member.GetAllAsync() ?? new List<Member>();
                var gymClasses = await _unitOfWork.GymClass.GetAllAsync() ?? new List<GymClass>();

                ViewBag.Members = new SelectList(members, "Id", "FullName");
                ViewBag.GymClasses = new SelectList(gymClasses, "Id", "Name");
                return View(booking); // Return view with the model
            }

            if (booking.Id == 0)  // Create new booking
            {
                booking.BookingDate = DateTime.UtcNow; // Set the current UTC date as booking date
                await _unitOfWork.Booking.AddAsync(booking);
                TempData["success"] = "Booking created successfully!";
            }
            else  // Update existing booking
            {
                _unitOfWork.Booking.Update(booking);
                TempData["success"] = "Booking updated successfully!";
            }

            await _unitOfWork.SaveAsync(); // Save changes to the database
            return RedirectToAction(nameof(Index)); // Redirect to the booking list page
        }
        // POST: Booking/Cancel (Cancel a booking)
        [HttpPost]
        public async Task<IActionResult> CancelBooking(int id, string reason)
        {
            var booking = await _unitOfWork.Booking.GetFirstOrDefaultAsync(b => b.Id == id);
            if (booking == null) return NotFound(); // If booking not found

            booking.Cancel(reason); // Calls the Cancel method on the Booking model
            await _unitOfWork.SaveAsync(); // Save changes to the database
            TempData["success"] = "Booking canceled successfully!";
            return RedirectToAction(nameof(Index)); // Redirect to the booking list page
        }

        // POST: Booking/Confirm (Confirm a booking)
        [HttpPost]
        public async Task<IActionResult> ConfirmBooking(int id)
        {
            var booking = await _unitOfWork.Booking.GetFirstOrDefaultAsync(b => b.Id == id);
            if (booking == null) return NotFound(); // If booking not found

            booking.Confirm(); // Calls the Confirm method on the Booking model
            await _unitOfWork.SaveAsync(); // Save changes to the database
            TempData["success"] = "Booking confirmed successfully!";
            return RedirectToAction(nameof(Index)); // Redirect to the booking list page
        }
    }
}