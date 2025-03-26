// Models/PaymentViewModel.cs
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GymManagement.Models
{
    public class PaymentViewModel
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Member")]
        public int MemberId { get; set; }
        public string MemberName { get; set; }

        [Required]
        [Display(Name = "Subscription")]
        public int SubscriptionId { get; set; }
        public string SubscriptionName { get; set; }
        public decimal SubscriptionPrice { get; set; }
        public int SubscriptionDuration { get; set; } // in months

        [DataType(DataType.Date)]
        [Display(Name = "Payment Date")]
        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;

        [DataType(DataType.Date)]
        [Display(Name = "Expiry Date")]
        public DateTime ExpiryDate { get; set; }

        [Display(Name = "Amount")]
        public decimal Amount { get; set; }

        [Required]
        [Display(Name = "Payment Method")]
        public string PaymentMethod { get; set; }

        public bool IsExpired { get; set; }
        public bool IsRenewal { get; set; }
        public int? OriginalPaymentId { get; set; }
        public string? Notes { get; set; }

        public List<Subscription> AvailableSubscriptions { get; set; } = new List<Subscription>();

        public string Status => IsExpired ? "Expired" : "Active";
    }
}