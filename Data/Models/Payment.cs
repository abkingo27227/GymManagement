//// Models/Payment.cs
//using System;
//using System.ComponentModel.DataAnnotations;
//using System.ComponentModel.DataAnnotations.Schema;

//namespace GymManagement.Models
//{
//    public class Payment
//    {
//        [Key]
//        public int Id { get; set; }

//        [Required]
//        public int MemberId { get; set; }

//        [ForeignKey("MemberId")]
//        public Member Member { get; set; }

//        [Required]
//        public int SubscriptionId { get; set; }

//        [ForeignKey("SubscriptionId")]
//        public Subscription Subscription { get; set; }

//        [Required]
//        [DataType(DataType.Date)]
//        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;

//        [Required]
//        [DataType(DataType.Date)]
//        public DateTime ExpiryDate { get; set; }

//        [Required]
//        [Column(TypeName = "decimal(18,2)")]
//        public decimal Amount { get; set; }

//        [Required]
//        [StringLength(50)]
//        public string PaymentMethod { get; set; }

//        public bool IsExpired => ExpiryDate < DateTime.UtcNow;

//        [StringLength(200)]
//        public string? Notes { get; set; }

//        public bool IsRenewal { get; set; } = false;
//        public int? OriginalPaymentId { get; set; }

//        [ForeignKey("OriginalPaymentId")]
//        public Payment? OriginalPayment { get; set; }

//        public void CalculateExpiryDate()
//        {
//            if (Subscription != null)
//            {
//                ExpiryDate = PaymentDate.AddMonths(Subscription.DurationInMonths);
//                Amount = Subscription.Price;
//            }
//        }
//    }
//}
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymManagement.Models
{
    public class Payment
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int MemberId { get; set; }

        [ForeignKey("MemberId")]
        public Member Member { get; set; }

        [Required]
        public int SubscriptionId { get; set; }

        [ForeignKey("SubscriptionId")]
        public Subscription Subscription { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;

        [Required]
        [DataType(DataType.Date)]
        public DateTime ExpiryDate { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [Required]
        [StringLength(50)]
        public string PaymentMethod { get; set; }

        public bool IsExpired => ExpiryDate < DateTime.UtcNow;

        [StringLength(200)]
        public string? Notes { get; set; }

        public bool IsRenewal { get; set; } = false;
        public int? OriginalPaymentId { get; set; }

        [ForeignKey("OriginalPaymentId")]
        public Payment? OriginalPayment { get; set; }

        public void CalculateExpiryDate()
        {
            if (Subscription != null)
            {
                ExpiryDate = PaymentDate.AddMonths(Subscription.DurationInMonths);
            }
        }

        public Payment CreateRenewal()
        {
            if (Subscription == null)
                throw new InvalidOperationException("Cannot renew payment without subscription");

            return new Payment
            {
                MemberId = MemberId,
                SubscriptionId = SubscriptionId,
                PaymentDate = DateTime.UtcNow,
                Amount = Amount,
                PaymentMethod = PaymentMethod,
                IsRenewal = true,
                OriginalPaymentId = Id,
                Notes = $"Renewal of payment #{Id}"
            };
        }
    }
}