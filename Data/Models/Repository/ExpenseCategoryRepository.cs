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

        public async Task<IEnumerable<ExpenseCategory>> GetAllAsync()
        {
            return await _db.ExpenseCategories.ToListAsync();
        }

        // Implement the required methods from the interface
        public async Task AddAsync(ExpenseCategory category)
        {
            await _db.ExpenseCategories.AddAsync(category);
            await _db.SaveChangesAsync();  // Save changes to the database
        }

        public new void Update(ExpenseCategory category)
        {
            _db.ExpenseCategories.Update(category);
        }

        public new ExpenseCategory Get(Expression<Func<ExpenseCategory, bool>> filter)
        {
            return _db.ExpenseCategories.FirstOrDefault(filter);
        }

        public new IEnumerable<ExpenseCategory> GetAll()
        {
            return _db.ExpenseCategories.ToList();
        }

        public new void Add(ExpenseCategory category)
        {
            _db.ExpenseCategories.Add(category);
        }
        public async Task<IEnumerable<ExpenseCategory>> GetAllActiveCategories()
        {
            return await _db.ExpenseCategories
                .Where(c => c.IsActive)
                .OrderBy(c => c.Name)
                .ToListAsync();
        }
    }
}
