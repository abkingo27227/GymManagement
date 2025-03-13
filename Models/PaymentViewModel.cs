namespace GymManagement.Models
{
    public class PaymentViewModel
    {
        public int Id { get; set; }
        public string MemberName { get; set; }
        public string SubscriptionName { get; set; }
        public decimal SubscriptionPrice { get; set; }
        public DateTime PaymentDate { get; set; }
        public string PaymentMethod { get; set; }
        public bool IsRecurring { get; set; }
        public DateTime? NextPaymentDate { get; set; } // Changed from string to DateTime?
        public DateTime? EndDate { get; set; }
        public string Description { get; set; }
        public bool IsTrialPayment { get; set; }
        public decimal Price { get; set; } // Added to handle the price
    }
}
