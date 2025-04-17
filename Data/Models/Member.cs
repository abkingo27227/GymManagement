using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace GymManagement.Models
{
    public class Member
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; }

        [EnumDataType(typeof(Gender))]
        public Gender? Gender { get; set; }

        [Required]
        [Phone]
        public string PhoneNumber { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        public string? Address { get; set; }
        public string? EmergencyContactName { get; set; }

        [Phone]
        public string? EmergencyContactNumber { get; set; }

        public DateTime JoinDate { get; set; } = DateTime.UtcNow;
        public int? TrainerId { get; set; }
        public Trainer? Trainer { get; set; }
        public int? SubscriptionId { get; set; }
        public Subscription? Subscription { get; set; }
        public bool NoTrainer { get; set; } = false;
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
        public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
        public string? Description { get; set; }
        public string? FitnessGoals { get; set; }
        public string? MedicalHistory { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime? EndDate { get; set; }

        // Discount fields
        public bool HasDiscount { get; set; } = false;
        [Range(0, 100)] public decimal DiscountPercentage { get; set; } = 0;
        [Range(0, 10000)] public decimal DiscountAmount { get; set; } = 0;
        [StringLength(200)] public string? DiscountReason { get; set; }
        [DataType(DataType.Date)] public DateTime? DiscountStartDate { get; set; }
        [DataType(DataType.Date)] public DateTime? DiscountEndDate { get; set; }

        public bool IsEligibleForRenewal()
        {
            return SubscriptionId.HasValue && (CurrentPayment == null || !CurrentPayment.IsActive);
        }

        // Computed properties
        [NotMapped]
        public bool IsDiscountActive =>
            HasDiscount &&
            (!DiscountStartDate.HasValue || DiscountStartDate <= DateTime.Today) &&
            (!DiscountEndDate.HasValue || DiscountEndDate >= DateTime.Today);

        [NotMapped]
        public Payment? CurrentPayment =>
            Payments.OrderByDescending(p => p.ExpiryDate).FirstOrDefault();

        [NotMapped]
        public bool IsSubscriptionActive =>
            CurrentPayment != null && CurrentPayment.IsActive;

        [NotMapped]
        public PaymentStatus MembershipStatus =>
            CurrentPayment?.Status ?? PaymentStatus.Overdue;

        [NotMapped]
        public DateTime? SubscriptionExpiryDate =>
            CurrentPayment?.ExpiryDate;

        [NotMapped]
        public int DaysUntilExpiration =>
            CurrentPayment != null ? (CurrentPayment.ExpiryDate - DateTime.UtcNow).Days : 0;

        [NotMapped]
        public bool NeedsRenewal =>
            CurrentPayment == null || !CurrentPayment.IsActive;

        public void ApplyDiscount(decimal percentage, decimal amount, string reason,
            DateTime? startDate = null, DateTime? endDate = null)
        {
            HasDiscount = true;
            DiscountPercentage = percentage;
            DiscountAmount = amount;
            DiscountReason = reason;
            DiscountStartDate = startDate;
            DiscountEndDate = endDate;
        }

        public void RemoveDiscount()
        {
            HasDiscount = false;
            DiscountPercentage = 0;
            DiscountAmount = 0;
            DiscountReason = null;
            DiscountStartDate = null;
            DiscountEndDate = null;
        }

        public decimal ApplyDiscountToPrice(decimal originalPrice)
        {
            if (!IsDiscountActive) return originalPrice;

            if (DiscountAmount > 0)
                return Math.Max(0, originalPrice - DiscountAmount);

            if (DiscountPercentage > 0)
                return originalPrice * (1 - DiscountPercentage / 100);

            return originalPrice;
        }

        public Payment CreateInitialPayment()
        {
            if (Subscription == null)
                throw new InvalidOperationException("Subscription required for payment");

            var payment = new Payment
            {
                MemberId = Id,
                SubscriptionId = Subscription.Id,
                PaymentDate = DateTime.UtcNow,
                DurationInMonths = Subscription.DurationInMonths,
                Amount = ApplyDiscountToPrice(Subscription.CalculateFinalPrice()),
                PaymentMethod = "Cash",
                Notes = "Initial payment"
            };
            payment.CalculateExpiryDate();

            // Set member's end date and activate
            EndDate = payment.ExpiryDate;
            IsActive = true;

            return payment;
        }

        public Payment CreateRenewalPayment(string paymentMethod = "Cash", decimal? customAmount = null)
        {
            if (Subscription == null)
                throw new InvalidOperationException("Subscription required for renewal");

            var payment = new Payment
            {
                MemberId = Id,
                SubscriptionId = Subscription.Id,
                PaymentDate = DateTime.UtcNow,
                DurationInMonths = Subscription.DurationInMonths,
                Amount = customAmount ?? ApplyDiscountToPrice(Subscription.CalculateFinalPrice()),
                PaymentMethod = paymentMethod,
                IsRenewal = true,
                OriginalPaymentId = CurrentPayment?.Id,
                Notes = $"Renewal of #{CurrentPayment?.Id}"
            };
            payment.CalculateExpiryDate();

            // Update member's end date and reactivate if needed
            EndDate = payment.ExpiryDate;
            IsActive = true;

            return payment;
        }
    }

    public enum Gender { Male, Female }
}