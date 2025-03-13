using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GymManagement.Models
{
    public class GymClass
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string ClassName { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        public DateTime StartTime { get; set; }

        [Required]
        public DateTime EndTime { get; set; }

        [Required]
        public int TrainerId { get; set; }

        // Navigation property to Trainer
        public Trainer? Trainer { get; set; }

        // Navigation property for Attendances
        public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();

        // Optional: Maximum number of participants allowed in the class
        public int? MaxParticipants { get; set; }

        // Optional: Room or location where the class is held
        [StringLength(100)]
        public string? Location { get; set; }

        // Optional: Recurrence pattern (e.g., daily, weekly)
        public RecurrencePattern? Recurrence { get; set; }

        // Optional: Status of the class (e.g., Active, Cancelled)
        public ClassStatus Status { get; set; } = ClassStatus.Active;

        // Optional: Additional notes about the class
        [StringLength(500)]
        public string? Notes { get; set; }
    }

    public enum RecurrencePattern
    {
        None,
        Daily,
        Weekly,
        BiWeekly,
        Monthly
    }

    public enum ClassStatus
    {
        Active,
        Cancelled,
        Completed
    }
}