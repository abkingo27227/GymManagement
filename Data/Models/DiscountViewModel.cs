using System;
using System.ComponentModel.DataAnnotations;

namespace GymManagement.Models
{
    public class DiscountViewModel
    {
        public int MemberId { get; set; }

        [Display(Name = "Discount Percentage")]
        [Range(0, 100)]
        public decimal DiscountPercentage { get; set; }

        [Display(Name = "Discount Amount")]
        [Range(0, 10000)]
        public decimal DiscountAmount { get; set; }

        [Display(Name = "Discount Reason")]
        [StringLength(200)]
        public string DiscountReason { get; set; }

        [Display(Name = "Start Date")]
        [DataType(DataType.Date)]
        public DateTime? DiscountStartDate { get; set; }

        [Display(Name = "End Date")]
        [DataType(DataType.Date)]
        public DateTime? DiscountEndDate { get; set; }
    }
}