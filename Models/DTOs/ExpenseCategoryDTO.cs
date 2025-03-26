// Models/DTOs/ExpenseCategoryDTO.cs
using System.ComponentModel.DataAnnotations;

namespace GymManagement.Models.DTOs
{
    public class ExpenseCategoryDTO
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;
    }
}