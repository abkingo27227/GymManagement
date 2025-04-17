// RenewalViewModel.cs
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GymManagement.Models
{
    public class RenewalViewModel
    {
        public int OriginalPaymentId { get; set; }
        public int MemberId { get; set; }
        public string MemberName { get; set; }

        [Required]
        [Display(Name = "Subscription")]
        public int SubscriptionId { get; set; }
        public string SubscriptionName { get; set; }

        [Display(Name = "Current Expiry Date")]
        public DateTime CurrentExpiry { get; set; }

        [Required]
        [Range(1, 24, ErrorMessage = "Duration must be between 1-24 months")]
        [Display(Name = "Duration (months)")]
        public int DurationInMonths { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be positive")]
        public decimal Amount { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Payment Method")]
        public string PaymentMethod { get; set; } = "Cash";

        [StringLength(200)]
        public string Notes { get; set; }

        public decimal DefaultAmount { get; set; }
        public int DefaultDuration { get; set; }
        public List<Subscription> AvailableSubscriptions { get; set; } = new List<Subscription>();
    }
}