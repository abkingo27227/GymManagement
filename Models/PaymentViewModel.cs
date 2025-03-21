using System;
using System.ComponentModel.DataAnnotations;

namespace GymManagement.Models
{
    public class PaymentViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Member is required")]
        [Display(Name = "Member")]
        public string MemberName { get; set; }

        [Required(ErrorMessage = "Subscription is required")]
        [Display(Name = "Subscription")]
        public int SubscriptionId { get; set; }

        [Required(ErrorMessage = "Payment Method is required")]
        [Display(Name = "Payment Method")]
        public string PaymentMethod { get; set; }

        [Display(Name = "Subscription Price")]
        public decimal SubscriptionPrice { get; set; }
        // ✅ Add this property to fix the error
        public string SubscriptionName { get; set; }
        [Required(ErrorMessage = "Payment Date is required")]
        [Display(Name = "Payment Date")]
        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;

        [Display(Name = "Recurring Payment")]
        public bool IsRecurring { get; set; }

        [Display(Name = "Trial Payment")]
        public bool IsTrialPayment { get; set; }

        [Display(Name = "Notes")]
        [StringLength(200, ErrorMessage = "Notes cannot exceed 200 characters")]
        public string Description { get; set; }

        [Display(Name = "Next Payment Date")]
        public DateTime? NextPaymentDate { get; set; }

        [Display(Name = "End Date")]
        public DateTime? EndDate { get; set; }
        public decimal Price { get; set; }
    }
}