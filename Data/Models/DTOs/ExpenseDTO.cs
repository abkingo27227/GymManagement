using System;

namespace GymManagement.Models.DTOs
{
    public class ExpenseDTO
    {
        public int Id { get; set; }
        public int ExpenseCategoryId { get; set; }
        public string Description { get; set; }
        public decimal Amount { get; set; }
        public DateTime ExpenseDate { get; set; }
        public string PaymentMethod { get; set; }
        public string Notes { get; set; }
        public string ReceiptNumber { get; set; }
        public bool IsRecurring { get; set; }
        public string RecurrenceInterval { get; set; }
        public int? RecurrenceFrequency { get; set; }
        public DateTime? RecurrenceEndDate { get; set; }
        public ExpenseStatus Status { get; internal set; }
        public string? ReceiptImagePath { get; internal set; }

    }
}
