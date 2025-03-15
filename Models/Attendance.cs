// Models/Attendance.cs
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymManagement.Models
{
    public class Attendance
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Please select a member.")]
        [Display(Name = "Member")]
        public int MemberId { get; set; }

        [ForeignKey("MemberId")]
        public Member Member { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        [FutureDateValidation(ErrorMessage = "Attendance date cannot be in the future")]
        public DateTime AttendanceDate { get; set; } = DateTime.UtcNow;

        [StringLength(500)]
        public string? Notes { get; set; }

        public bool IsClassAttendance { get; set; } = false;

        [ClassAttendanceRequired]
        public int? GymClassId { get; set; }

        [ForeignKey("GymClassId")]
        public GymClass? GymClass { get; set; }
    }

    public class FutureDateValidationAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is DateTime date && date > DateTime.UtcNow)
            {
                return new ValidationResult(ErrorMessage);
            }
            return ValidationResult.Success;
        }
    }

    public class ClassAttendanceRequiredAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var attendance = (Attendance)validationContext.ObjectInstance;
            return attendance.IsClassAttendance && !attendance.GymClassId.HasValue
                ? new ValidationResult("Gym class is required for class attendance")
                : ValidationResult.Success;
        }
    }
}