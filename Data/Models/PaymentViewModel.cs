//using System.ComponentModel.DataAnnotations;

//namespace GymManagement.Controllers
//{
//    public class PaymentViewModel
//    {
//        public int MemberId { get; set; }

//        [Required(ErrorMessage = "Member name is required")]
//        public string MemberName { get; set; }

//        [Required(ErrorMessage = "Subscription is required")]
//        [Display(Name = "Subscription Plan")]
//        public int SubscriptionId { get; set; }

//        [Required(ErrorMessage = "Amount is required")]
//        [Range(1, 10000, ErrorMessage = "Amount must be between $1 and $10,000")]
//        [DataType(DataType.Currency)]
//        public decimal Amount { get; set; }

//        [Required(ErrorMessage = "Duration is required")]
//        [Range(1, 24, ErrorMessage = "Duration must be between 1 and 24 months")]
//        [Display(Name = "Duration (months)")]
//        public int DurationInMonths { get; set; }

//        [Required(ErrorMessage = "Payment method is required")]
//        [Display(Name = "Payment Method")]
//        public string PaymentMethod { get; set; }

//        [StringLength(200, ErrorMessage = "Notes cannot exceed 200 characters")]
//        [DataType(DataType.MultilineText)]
//        public string Notes { get; set; }
//    }
//}