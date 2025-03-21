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

        [Phone]
        [UniquePhoneNumber] // Custom validation attribute
        public string? PhoneNumber { get; set; }

        [EmailAddress]
        [UniqueEmail] // Custom validation attribute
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

        // "No Trainer" flag - default to false
        public bool NoTrainer { get; set; } = false;

        // Navigation property for Payments
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();

        // Navigation property for Attendances
        public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();

        // Optional: Additional notes about the member
        public string? Description { get; set; }

        // Optional: Member's fitness goals
        public string? FitnessGoals { get; set; }

        // Optional: Member's medical history
        public string? MedicalHistory { get; set; }

        // Optional: Is the member active?
        public bool IsActive { get; set; } = true;

        // Optional: Membership end date
        public DateTime? EndDate { get; set; }
    }

    public enum Gender
    {
        Male,
        Female,
      
    }
}