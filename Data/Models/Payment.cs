using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymManagement.Models
{
    public class Payment
    {
        public int Id { get; set; }
        public int MemberId { get; set; }
        public Member Member { get; set; }
        public int SubscriptionId { get; set; }
        public Subscription Subscription { get; set; }
     
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public int DurationInMonths { get; set; }
        public DateTime ExpiryDate { get; set; }
        public string PaymentMethod { get; set; } // e.g., Cash, Credit Card, Online
        public bool IsRenewal { get; set; } = false;
        public int? OriginalPaymentId { get; set; } // Foreign key for original payment
        public Payment? OriginalPayment { get; set; } // Navigation property
        public PaymentStatus Status { get; set; } = PaymentStatus.Paid;
        public string Notes { get; set; }
        public DateTime? ProcessedDate { get; set; }
        [StringLength(100)]
        public string? ModifiedBy { get; set; } // Tracks who modified the payment

        [NotMapped]
        public bool IsActive => ExpiryDate > DateTime.UtcNow && Status == PaymentStatus.Paid;

        public void CalculateExpiryDate()
        {
            ExpiryDate = PaymentDate.AddMonths(DurationInMonths);
        }

        public void MarkAsPaid()
        {
            Status = PaymentStatus.Paid;
            ProcessedDate = DateTime.UtcNow;
        }
    }

    public enum PaymentStatus
    {
        Paid,
        Renewed,
        Failed,
        Overdue,
        Refunded
    }
}