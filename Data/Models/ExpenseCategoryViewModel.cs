using GymManagement.Models;

namespace GymManagement.Data.Models
{

    public class ExpenseCategoryViewModel
    {
        public ExpenseCategory Category { get; set; }
        public decimal TotalExpenses { get; set; }
        public int ExpenseCount { get; set; }
    }
}
