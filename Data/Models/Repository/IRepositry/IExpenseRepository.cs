using GymManagement.Models;
using GymManagement.Models.Repositry;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace GymManagement.Models.Repository.IRepositry
{
    public interface IExpenseRepository : IRepository<Expense>
    {
        Task<IEnumerable<Expense>> GetAllAsync(
            string includeProperties = "",
            Expression<Func<Expense, bool>> filter = null,
            Func<IQueryable<Expense>, IOrderedQueryable<Expense>> orderBy = null);

        Task<Expense> GetFirstOrDefaultAsync(
            Expression<Func<Expense, bool>> filter = null,
            string includeProperties = "");

        Task<Expense> GetAsync(int id);
        Task<Expense> GetAsync(int id, string includeProperties);
        Task AddAsync(Expense entity);
        void Update(Expense entity);
        void Remove(Expense entity);
        Task SaveAsync();  // Added this method
    }
}
