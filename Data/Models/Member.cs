//using System;
//using System.Collections.Generic;
//using System.ComponentModel.DataAnnotations;

//namespace GymManagement.Models
//{
//    public class Member
//    {
//        public int Id { get; set; }

//        [Required]
//        [StringLength(100)]
//        public string FullName { get; set; }

//        [EnumDataType(typeof(Gender))]
//        public Gender? Gender { get; set; }

//        [Required]
//        [Phone]
//        public string PhoneNumber { get; set; }

//        [EmailAddress]
//        public string? Email { get; set; }

//        public string? Address { get; set; }
//        public string? EmergencyContactName { get; set; }
//        [Phone]
//        public string? EmergencyContactNumber { get; set; }

//        public DateTime JoinDate { get; set; } = DateTime.UtcNow;
//        public int? TrainerId { get; set; }
//        public Trainer? Trainer { get; set; }
//        public int? SubscriptionId { get; set; }
//        public Subscription? Subscription { get; set; }
//        public bool NoTrainer { get; set; } = false;
//        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
//        public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
//        public string? Description { get; set; }
//        public string? FitnessGoals { get; set; }
//        public string? MedicalHistory { get; set; }
//        public bool IsActive { get; set; } = true;
//        public DateTime? EndDate { get; set; }

//        // Discount fields
//        public bool HasDiscount { get; set; } = false;
//        [Range(0, 100)]
//        public decimal DiscountPercentage { get; set; } = 0;
//        [Range(0, 10000)]
//        public decimal DiscountAmount { get; set; } = 0;
//        [StringLength(200)]
//        public string? DiscountReason { get; set; }
//        [DataType(DataType.Date)]
//        public DateTime? DiscountStartDate { get; set; }
//        [DataType(DataType.Date)]
//        public DateTime? DiscountEndDate { get; set; }

//        // Calculated properties
//        public bool IsDiscountActive =>
//            HasDiscount &&
//            (!DiscountStartDate.HasValue || DiscountStartDate <= DateTime.Today) &&
//            (!DiscountEndDate.HasValue || DiscountEndDate >= DateTime.Today);

//        public Payment? CurrentPayment =>
//            Payments.OrderByDescending(p => p.ExpiryDate).FirstOrDefault();

//        public bool IsSubscriptionActive =>
//            CurrentPayment != null && !CurrentPayment.IsExpired;

//        public DateTime? SubscriptionExpiryDate =>
//            CurrentPayment?.ExpiryDate;

//        public int DaysUntilExpiration()
//        {
//            var latestPayment = Payments.OrderByDescending(p => p.ExpiryDate).FirstOrDefault();
//            if (latestPayment == null) return 0;
//            return (latestPayment.ExpiryDate - DateTime.UtcNow).Days;
//        }

//        public bool NeedsRenewal()
//        {
//            var latestPayment = Payments.OrderByDescending(p => p.ExpiryDate).FirstOrDefault();
//            return latestPayment == null || latestPayment.IsExpired;
//        }

//        public void ApplyDiscount(decimal percentage, decimal amount, string reason,
//            DateTime? startDate = null, DateTime? endDate = null)
//        {
//            HasDiscount = true;
//            DiscountPercentage = percentage;
//            DiscountAmount = amount;
//            DiscountReason = reason;
//            DiscountStartDate = startDate;
//            DiscountEndDate = endDate;
//        }

//        public void RemoveDiscount()
//        {
//            HasDiscount = false;
//            DiscountPercentage = 0;
//            DiscountAmount = 0;
//            DiscountReason = null;
//            DiscountStartDate = null;
//            DiscountEndDate = null;
//        }

//        public decimal ApplyDiscountToPrice(decimal originalPrice)
//        {
//            if (!IsDiscountActive) return originalPrice;

//            if (DiscountAmount > 0)
//            {
//                return originalPrice - DiscountAmount;
//            }
//            else if (DiscountPercentage > 0)
//            {
//                return originalPrice * (1 - DiscountPercentage / 100);
//            }

//            return originalPrice;
//        }

//        public Payment CreateInitialPayment()
//        {
//            if (Subscription == null)
//            {
//                throw new InvalidOperationException("Cannot create payment without subscription");
//            }

//            return new Payment
//            {
//                MemberId = Id,
//                SubscriptionId = Subscription.Id,
//                PaymentDate = DateTime.UtcNow,
//                Amount = ApplyDiscountToPrice(Subscription.Price),
//                PaymentMethod = "Cash",
//                IsRenewal = false,
//                Notes = "Initial payment for member registration",
//                ExpiryDate = DateTime.UtcNow.AddMonths(Subscription.DurationInMonths)
//            };
//        }

//        public Payment CreateRenewalPayment(string paymentMethod = "Cash", decimal? customAmount = null)
//        {
//            if (Subscription == null)
//            {
//                throw new InvalidOperationException("Cannot renew payment without subscription");
//            }

//            return new Payment
//            {
//                MemberId = Id,
//                SubscriptionId = Subscription.Id,
//                PaymentDate = DateTime.UtcNow,
//                Amount = customAmount ?? ApplyDiscountToPrice(Subscription.Price),
//                PaymentMethod = paymentMethod,
//                IsRenewal = true,
//                OriginalPaymentId = CurrentPayment?.Id,
//                Notes = $"Renewal of payment #{CurrentPayment?.Id}",
//                ExpiryDate = DateTime.UtcNow.AddMonths(Subscription.DurationInMonths)
//            };
//        }
//    }

//    public enum Gender
//    {
//        Male,
//        Female,

//    }
//}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GymManagement.Models
{
    public class Member
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; }

        [EnumDataType(typeof(Gender))]
        public Gender? Gender { get; set; }

        [Required]
        [Phone]
        public string PhoneNumber { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        public string? Address { get; set; }
        public string? EmergencyContactName { get; set; }
        [Phone]
        public string? EmergencyContactNumber { get; set; }

        public DateTime JoinDate { get; set; } = DateTime.UtcNow;
        public int? TrainerId { get; set; }
        public Trainer? Trainer { get; set; }
        public int? SubscriptionId { get; set; }
        public Subscription? Subscription { get; set; }
        public bool NoTrainer { get; set; } = false;
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
        public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
        public string? Description { get; set; }
        public string? FitnessGoals { get; set; }
        public string? MedicalHistory { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime? EndDate { get; set; }

        // Discount fields
        public bool HasDiscount { get; set; } = false;
        [Range(0, 100)]
        public decimal DiscountPercentage { get; set; } = 0;
        [Range(0, 10000)]
        public decimal DiscountAmount { get; set; } = 0;
        [StringLength(200)]
        public string? DiscountReason { get; set; }
        [DataType(DataType.Date)]
        public DateTime? DiscountStartDate { get; set; }
        [DataType(DataType.Date)]
        public DateTime? DiscountEndDate { get; set; }

        // Calculated properties
        public bool IsDiscountActive =>
            HasDiscount &&
            (!DiscountStartDate.HasValue || DiscountStartDate <= DateTime.Today) &&
            (!DiscountEndDate.HasValue || DiscountEndDate >= DateTime.Today);

        public Payment? CurrentPayment =>
            Payments.OrderByDescending(p => p.ExpiryDate).FirstOrDefault();

        public bool IsSubscriptionActive =>
            CurrentPayment != null && !CurrentPayment.IsExpired;

        public DateTime? SubscriptionExpiryDate =>
            CurrentPayment?.ExpiryDate;

        public int DaysUntilExpiration()
        {
            var latestPayment = Payments.OrderByDescending(p => p.ExpiryDate).FirstOrDefault();
            if (latestPayment == null) return 0;
            return (latestPayment.ExpiryDate - DateTime.UtcNow).Days;
        }

        public bool NeedsRenewal()
        {
            var latestPayment = Payments.OrderByDescending(p => p.ExpiryDate).FirstOrDefault();
            return latestPayment == null || latestPayment.IsExpired;
        }

        public void ApplyDiscount(decimal percentage, decimal amount, string reason,
            DateTime? startDate = null, DateTime? endDate = null)
        {
            HasDiscount = true;
            DiscountPercentage = percentage;
            DiscountAmount = amount;
            DiscountReason = reason;
            DiscountStartDate = startDate;
            DiscountEndDate = endDate;
        }

        public void RemoveDiscount()
        {
            HasDiscount = false;
            DiscountPercentage = 0;
            DiscountAmount = 0;
            DiscountReason = null;
            DiscountStartDate = null;
            DiscountEndDate = null;
        }

        public decimal ApplyDiscountToPrice(decimal originalPrice)
        {
            if (!IsDiscountActive) return originalPrice;

            if (DiscountAmount > 0)
            {
                return originalPrice - DiscountAmount;
            }
            else if (DiscountPercentage > 0)
            {
                return originalPrice * (1 - DiscountPercentage / 100);
            }

            return originalPrice;
        }

        public Payment CreateInitialPayment()
        {
            if (Subscription == null)
            {
                throw new InvalidOperationException("Cannot create payment without subscription");
            }

            return new Payment
            {
                MemberId = Id,
                SubscriptionId = Subscription.Id,
                PaymentDate = DateTime.UtcNow,
                Amount = ApplyDiscountToPrice(Subscription.Price),
                PaymentMethod = "Cash",
                IsRenewal = false,
                Notes = "Initial payment for member registration",
                ExpiryDate = DateTime.UtcNow.AddMonths(Subscription.DurationInMonths)
            };
        }

        public Payment CreateRenewalPayment(string paymentMethod = "Cash", decimal? customAmount = null)
        {
            if (Subscription == null)
            {
                throw new InvalidOperationException("Cannot renew payment without subscription");
            }

            return new Payment
            {
                MemberId = Id,
                SubscriptionId = Subscription.Id,
                PaymentDate = DateTime.UtcNow,
                Amount = customAmount ?? ApplyDiscountToPrice(Subscription.Price),
                PaymentMethod = paymentMethod,
                IsRenewal = true,
                OriginalPaymentId = CurrentPayment?.Id,
                Notes = $"Renewal of payment #{CurrentPayment?.Id}",
                ExpiryDate = DateTime.UtcNow.AddMonths(Subscription.DurationInMonths)
            };
        }
    }

    public enum Gender
    {
        Male,
        Female,

    }
}