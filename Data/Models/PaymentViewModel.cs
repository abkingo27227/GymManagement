using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GymManagement.Models
{
    public class PaymentViewModel
    {
        public int Id { get; set; }
        public int MemberId { get; set; }
        public string MemberName { get; set; }
        public int SubscriptionId { get; set; }
        public string SubscriptionName { get; set; }
        public decimal SubscriptionPrice { get; set; }
        public int SubscriptionDuration { get; set; }

        [DataType(DataType.Date)]
        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;

        [DataType(DataType.Date)]
        public DateTime ExpiryDate { get; set; }

        [Range(0.01, double.MaxValue)]
        public decimal Amount { get; set; }

        [Required]
        [StringLength(50)]
        public string PaymentMethod { get; set; }

        public bool IsExpired { get; set; }
        public bool IsRenewal { get; set; }
        public int? OriginalPaymentId { get; set; }
        public string Notes { get; set; }
        public List<Subscription> AvailableSubscriptions { get; set; } = new List<Subscription>();
        public List<Member> AvailableMembers { get; internal set; }
    }
}
