using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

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
        [UniquePhoneNumber]
        public string PhoneNumber { get; set; }

        [EmailAddress]
        [UniqueEmail]
        public string? Email { get; set; }

        public string? Address { get; set; }

        public string? EmergencyContactName { get; set; }

        [Phone]
        public string? EmergencyContactNumber { get; set; }

        public DateTime JoinDate { get; set; } = DateTime.UtcNow;

        // Foreign key to Trainer (Optional)
        public int? TrainerId { get; set; }

        // Navigation property to Trainer (Optional)
        public Trainer? Trainer { get; set; }

        // Foreign key to Subscription
        public int? SubscriptionId { get; set; }

        // Navigation property to Subscription
        public Subscription? Subscription { get; set; }

        // "No Trainer" flag
        public bool NoTrainer { get; set; } = false;

        // Navigation property for Payments
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();

        // Navigation property for Attendances
        public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();

        // Additional notes
        public string? Description { get; set; }

        // Fitness goals
        public string? FitnessGoals { get; set; }

        // Medical history
        public string? MedicalHistory { get; set; }

        // Active status
        public bool IsActive { get; set; } = true;

        // Membership end date
        public DateTime? EndDate { get; set; }

        // Discount fields
        public bool HasDiscount { get; set; } = false;

        [Range(0, 100)]
        [Display(Name = "Discount Percentage")]
        public decimal DiscountPercentage { get; set; } = 0;

        [Display(Name = "Discount Amount")]
        [Range(0, 10000)]
        public decimal DiscountAmount { get; set; } = 0;

        [StringLength(200)]
        [Display(Name = "Discount Reason")]
        public string? DiscountReason { get; set; }

        [Display(Name = "Discount Start Date")]
        [DataType(DataType.Date)]
        public DateTime? DiscountStartDate { get; set; }

        [Display(Name = "Discount End Date")]
        [DataType(DataType.Date)]
        public DateTime? DiscountEndDate { get; set; }

        // Calculated property for current discount status
        [Display(Name = "Is Discount Active")]
        public bool IsDiscountActive =>
            HasDiscount &&
            (!DiscountStartDate.HasValue || DiscountStartDate <= DateTime.Today) &&
            (!DiscountEndDate.HasValue || DiscountEndDate >= DateTime.Today);

        // Method to apply discount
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

        // Method to remove discount
        public void RemoveDiscount()
        {
            HasDiscount = false;
            DiscountPercentage = 0;
            DiscountAmount = 0;
            DiscountReason = null;
            DiscountStartDate = null;
            DiscountEndDate = null;
        }

        // Method to calculate discounted price
        public decimal ApplyDiscountToPrice(decimal originalPrice)
        {
            if (!IsDiscountActive) return originalPrice;

            if (DiscountAmount > 0)
            {
                return originalPrice - DiscountAmount;
            }
            else if (DiscountPercentage > 0)
            {
                return originalPrice * (1 - DiscountPercentage / 100);
            }

            return originalPrice;
        }
    }

    public enum Gender
    {
        Male,
        Female,
      
    }
}