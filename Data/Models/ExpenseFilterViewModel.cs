using GymManagement.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagement.Data.Models
{

    public class ExpenseFilterViewModel
    {
        public string SearchString { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int? CategoryId { get; set; }
      
        public SelectList Categories { get; set; }
        public SelectList Statuses { get; set; }
    }
}
