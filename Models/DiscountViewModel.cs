using System.ComponentModel.DataAnnotations;

namespace GymManagement.Models
{
    public class DiscountViewModel
    {
        [Range(0, 100)]
        public decimal DiscountPercentage { get; set; }

        [Range(0, 10000)]
        public decimal DiscountAmount { get; set; }

        [StringLength(200)]
        public string DiscountReason { get; set; }

        [DataType(DataType.Date)]
        public DateTime? DiscountStartDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime? DiscountEndDate { get; set; }
    }
}
