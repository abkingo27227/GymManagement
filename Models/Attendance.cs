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
        public int MemberId { get; set; } // Foreign key to Member

        [ForeignKey("MemberId")]
        public Member Member { get; set; } // Navigation property to Member

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime AttendanceDate { get; set; } = DateTime.UtcNow; // Default to current time

        [StringLength(500)]
        public string? Notes { get; set; } // Optional notes about the attendance

        // Optional: Add a flag to indicate if the attendance was for a specific class or session
        public bool IsClassAttendance { get; set; } = false;

        // Optional: Reference to a specific gym class (if applicable)
        public int? GymClassId { get; set; }

        [ForeignKey("GymClassId")]
        public GymClass? GymClass { get; set; } // Navigation property to GymClass
    }
}