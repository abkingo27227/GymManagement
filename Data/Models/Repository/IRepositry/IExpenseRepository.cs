using GymManagement.Models.Repositry;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace GymManagement.Models.Repository.IRepositry
{
    public interface IExpenseRepository : IRepository<Expense>
    {
        Task<IEnumerable<Expense>> GetExpensesByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<IEnumerable<Expense>> GetExpensesByCategoryAsync(int categoryId);
        Task<decimal> GetTotalExpensesByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task ApproveExpenseAsync(int expenseId, string approvedBy);
        Task<Expense> GetAsync(int id, string includeProperties);
        Task<IEnumerable<Expense>> GetAllAsync(
            string includeProperties = "",
            Expression<Func<Expense, bool>> filter = null);
        Task AddAsync(Expense expense);
        void Update(Expense expense);
        Task<Expense> GetAsync(int id);
    }
}