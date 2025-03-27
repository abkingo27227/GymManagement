using GymManagement.Data;
using GymManagement.Models;
using GymManagement.Models.Repository.IRepositry;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace GymManagement.Models.Repository
{
    public class ExpenseCategoryRepository : Repository<ExpenseCategory>, IExpenseCategoryRepository
    {
        private readonly ApplicationDbContext _db;

        public ExpenseCategoryRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public async Task<IEnumerable<ExpenseCategory>> GetActiveCategoriesAsync()
        {
            return await _db.ExpenseCategories
                .Where(c => c.IsActive)
                .ToListAsync();
        }

        public async Task<ExpenseCategory> GetByIdAsync(int id, params string[] includeProperties)
        {
            IQueryable<ExpenseCategory> query = _db.ExpenseCategories;

            foreach (var includeProperty in includeProperties)
            {
                query = query.Include(includeProperty);
            }

            return await query.FirstOrDefaultAsync(c => c.Id == id);
        }

        // Implement the required methods from the interface
        public new void Update(ExpenseCategory category)
        {
            base.Update(category);
        }

        public new ExpenseCategory Get(Expression<Func<ExpenseCategory, bool>> filter)
        {
            return base.Get(filter);
        }

        public new IEnumerable<ExpenseCategory> GetAll()
        {
            return base.GetAll();
        }

        public new void Add(ExpenseCategory category)
        {
            base.Add(category);
        }
    }
}