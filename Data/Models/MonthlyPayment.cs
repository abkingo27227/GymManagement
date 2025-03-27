namespace GymManagement.Models
{
    public class MonthlyPayment
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public decimal TotalAmount { get; set; }
    }
}