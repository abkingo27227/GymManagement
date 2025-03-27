using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using GymManagement.Models.Enums;  // Include the namespace for Gender Enum

namespace GymManagement.Models
{
    public class Trainer
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; }

        [Required]
        public string Expertise { get; set; }

        public string? Bio { get; set; }

        public string? ProfileImagePath { get; set; }

        [EnumDataType(typeof(Gender))]
        public Gender? Gender { get; set; }

        [Phone]
        [UniquePhoneNumber] // Custom validation attribute
        public string? PhoneNumber { get; set; }

        [EmailAddress]
        [UniqueEmail] // Custom validation attribute
        public string? Email { get; set; }

        public ICollection<Member>? Members { get; set; }

        public ICollection<GymClass> GymClasses { get; set; } = new List<GymClass>();

        public int Age => CalculateAge(DateOfBirth);

        public DateTime StartDate { get; set; }

        public int ExperienceYears => CalculateExperienceYears(StartDate);

        [Range(0, double.MaxValue, ErrorMessage = "Salary must be a positive value.")]
        public decimal Salary { get; set; }

        [Required]
        public EmploymentMode EmploymentMode { get; set; }

        public DateTime DateOfBirth { get; set; }

        // New Specialization Property
        [StringLength(100)]
        public string Specialization { get; set; }  // Add Specialization here

        private int CalculateAge(DateTime birthDate)
        {
            var today = DateTime.Today;
            var age = today.Year - birthDate.Year;
            if (birthDate.Date > today.AddYears(-age)) age--;
            return age;
        }

        private int CalculateExperienceYears(DateTime startDate)
        {
            var today = DateTime.Today;
            int experience = today.Year - startDate.Year;
            if (today.Month < startDate.Month || (today.Month == startDate.Month && today.Day < startDate.Day)) experience--;
            return experience;
        }
    }

    // Enum for Employment Mode (Full-time, Part-time, Freelance)
    public enum EmploymentMode
    {
        FullTime,
        PartTime,
        Freelance
    }
}
