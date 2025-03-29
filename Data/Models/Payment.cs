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
        public int DurationInMonths { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [Required]
        [StringLength(50)]
        public string PaymentMethod { get; set; }

        [NotMapped]
        public bool IsExpired => ExpiryDate < DateTime.UtcNow;

        [NotMapped]
        public bool IsActive => !IsExpired;

        [NotMapped]
        public bool IsUpcomingRenewal =>
            ExpiryDate >= DateTime.UtcNow &&
            ExpiryDate <= DateTime.UtcNow.AddDays(7);

        [StringLength(200)]
        public string? Notes { get; set; }

        public bool IsRenewal { get; set; } = false;
        public int? OriginalPaymentId { get; set; }

        [ForeignKey("OriginalPaymentId")]
        public Payment? OriginalPayment { get; set; }

        [NotMapped]
        public PaymentStatus Status => IsExpired ? PaymentStatus.Expired :
                                    IsUpcomingRenewal ? PaymentStatus.UpcomingRenewal :
                                    PaymentStatus.Active;

        public void CalculateExpiryDate()
        {
            ExpiryDate = PaymentDate.AddMonths(DurationInMonths);
        }

        public Payment CreateRenewal(decimal? customAmount = null)
        {
            return new Payment
            {
                MemberId = MemberId,
                SubscriptionId = SubscriptionId,
                PaymentDate = DateTime.UtcNow,
                DurationInMonths = DurationInMonths,
                Amount = customAmount ?? Amount,
                PaymentMethod = PaymentMethod,
                IsRenewal = true,
                OriginalPaymentId = Id,
                Notes = $"Renewal of payment #{Id}"
            };
        }
    }

    public enum PaymentStatus
    {
        Active,
        UpcomingRenewal,
        Expired
    }
}