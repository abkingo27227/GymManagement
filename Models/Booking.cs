using System;

namespace GymManagement.Models
{
    public class Booking
    {
        public int Id { get; set; }

        // Foreign key to Member and related Member object
        public int MemberId { get; set; }
        public Member Member { get; set; } // Navigation property to Member

        // Foreign key to GymClass and related GymClass object
        public int GymClassId { get; set; }
        public GymClass GymClass { get; set; } // Navigation property to GymClass

        // The date and time the booking was made
        public DateTime BookingDate { get; set; } = DateTime.UtcNow;

        // Status of the booking (Confirmed, Cancelled, Pending, etc.)
        public string Status { get; set; } = "Pending"; // Default status is Pending

        // Optional: A reason for cancellation if the booking is cancelled
        public string? CancellationReason { get; set; }

        // Optional: Date of cancellation (if applicable)
        public DateTime? CancellationDate { get; set; }

        // Method to cancel a booking
        public void Cancel(string reason)
        {
            Status = "Cancelled";
            CancellationReason = reason;
            CancellationDate = DateTime.UtcNow;
        }

        // Method to confirm a booking
        public void Confirm()
        {
            Status = "Confirmed";
        }
    }
}
