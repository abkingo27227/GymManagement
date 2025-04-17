// Models/Expense.cs
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymManagement.Models
{
    public class Expense
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Expense Name")]
        public string Name { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
        public decimal Amount { get; set; }

        [Required]
        [Display(Name = "Date")]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; } = DateTime.Now;

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        [Display(Name = "Category")]
        [ForeignKey("ExpenseCategory")]
        public int ExpenseCategoryId { get; set; }

        // Navigation property
        public virtual ExpenseCategory? ExpenseCategory { get; set; }

        [StringLength(50)]
        [Display(Name = "Payment Method")]
        public string? PaymentMethod { get; set; }

        [Display(Name = "Recurring Expense")]
        public bool IsRecurring { get; set; } = false;

        [StringLength(100)]
        public string? Vendor { get; set; }

        // Action tracking properties
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? DeletedAt { get; set; }
        public string? DeletedBy { get; set; }
        public bool IsDeleted { get; set; } = false;

        // Action methods
        public void MarkAsCreated(string userId)
        {
            CreatedAt = DateTime.Now;
            CreatedBy = userId;
            IsDeleted = false;
        }

        public void MarkAsUpdated(string userId)
        {
            UpdatedAt = DateTime.Now;
            UpdatedBy = userId;
        }

        public void MarkAsDeleted(string userId)
        {
            DeletedAt = DateTime.Now;
            DeletedBy = userId;
            IsDeleted = true;
        }
    }
}