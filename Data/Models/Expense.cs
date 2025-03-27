using System;

namespace GymManagement.Models
{
    public class Expense
    {
        public int Id { get; set; }
        public int ExpenseCategoryId { get; set; } // Foreign Key to ExpenseCategory
        public ExpenseCategory ExpenseCategory { get; set; } // Navigation property
        public string Description { get; set; }
        public decimal Amount { get; set; }
        public DateTime ExpenseDate { get; set; }
        public string PaymentMethod { get; set; }
        public string Notes { get; set; }
        public string ReceiptNumber { get; set; }
        public string? ReceiptImagePath { get; set; }

        public ExpenseStatus Status { get; set; } // Enum: Pending, Approved, Deleted
        public string EnteredBy { get; set; } // User who entered the expense
        public bool IsRecurring { get; set; } // Flag for recurring expenses
        public RecurrenceInterval? RecurrenceInterval { get; set; } // Recurrence frequency (if applicable)
        public int? RecurrenceFrequency { get; set; } // Frequency of recurrence (e.g., every 2 weeks)
        public DateTime? RecurrenceEndDate { get; set; } // End date for the recurrence pattern
        public DateTime? ApprovedDate { get; set; } // Date when the expense was approved
        public string ApprovedBy { get; set; } // User who approved the expense
        public DateTime DeletedDate { get; internal set; }
        public string? DeletedBy { get; internal set; }
    }

    public enum ExpenseStatus
    {
        Pending,  // Expense is still being reviewed or is awaiting approval
        Approved, // Expense has been approved for payment
        Deleted   // Expense has been marked as deleted (soft delete)
    }

    public enum RecurrenceInterval
    {
        Daily,    // Recurrence occurs every day
        Weekly,   // Recurrence occurs every week
        Monthly,  // Recurrence occurs every month
        Yearly    // Recurrence occurs every year
    }
}
