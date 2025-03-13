using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymManagement.Models
{
    public class Payment
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int MemberId { get; set; } // Foreign key to Member

        [ForeignKey("MemberId")]
        public Member Member { get; set; } // Navigation property to Member

        public int? SubscriptionId { get; set; } // Foreign key to Subscription (nullable)

        [ForeignKey("SubscriptionId")]
        public Subscription Subscription { get; set; } // Navigation property to Subscription

        [Required]
        [DataType(DataType.Date)]
        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;

        [Required]
        [StringLength(50)]
        public string PaymentMethod { get; set; } // e.g., Credit Card, Cash, PayPal

        [StringLength(200)]
        public string? Description { get; set; } // Optional: Additional notes about the payment

        public bool IsRecurring { get; set; } = false; // True if this is a subscription payment

        [DataType(DataType.Date)]
        public DateTime? NextPaymentDate { get; set; } // Automatically calculated next payment date

        public bool IsTrialPayment { get; set; } = false; // If this is a trial payment

        [DataType(DataType.Date)]
        public DateTime? EndDate { get; set; } // End date of the subscription (nullable)

        // Calculate the next payment date based on subscription duration
        public void CalculateNextPaymentDate()
        {
            if (Subscription != null)
            {
                NextPaymentDate = PaymentDate.AddMonths(Subscription.DurationInMonths);
            }
        }

        // Check if access should be denied based on payment expiration
        public bool IsAccessExpired()
        {
            return NextPaymentDate.HasValue && NextPaymentDate.Value < DateTime.UtcNow;
        }
    }
}
