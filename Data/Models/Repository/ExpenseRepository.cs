using GymManagement.Data;
using GymManagement.Models.Repository.IRepositry;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace GymManagement.Models.Repository
{
    public class ExpenseRepository : Repository<Expense>, IExpenseRepository
    {
        private readonly ApplicationDbContext _db;

        public ExpenseRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Expense>> GetAllAsync(
            string includeProperties = "",
            Expression<Func<Expense, bool>> filter = null,
            Func<IQueryable<Expense>, IOrderedQueryable<Expense>> orderBy = null)
        {
            IQueryable<Expense> query = _db.Expenses;

            if (filter != null)
            {
                query = query.Where(filter);
            }

            foreach (var includeProperty in includeProperties.Split(
                new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                query = query.Include(includeProperty);
            }

            if (orderBy != null)
            {
                query = orderBy(query);
            }

            return await query.ToListAsync();
        }

        public async Task<Expense> GetFirstOrDefaultAsync(
            Expression<Func<Expense, bool>> filter = null,
            string includeProperties = "")
        {
            IQueryable<Expense> query = _db.Expenses;

            if (filter != null)
            {
                query = query.Where(filter);
            }

            foreach (var includeProperty in includeProperties.Split(
                new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                query = query.Include(includeProperty);
            }

            return await query.FirstOrDefaultAsync();
        }

        public async Task<Expense> GetAsync(int id)
        {
            return await _db.Expenses.FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<Expense> GetAsync(int id, string includeProperties)
        {
            IQueryable<Expense> query = _db.Expenses;

            foreach (var includeProperty in includeProperties.Split(
                new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                query = query.Include(includeProperty);
            }

            return await query.FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task AddAsync(Expense expense)
        {
            await _db.Expenses.AddAsync(expense);
        }

        public void Update(Expense expense)
        {
            _db.Expenses.Update(expense);
        }

        public void Remove(Expense expense)
        {
            _db.Expenses.Remove(expense);
        }

        public async Task SaveAsync()  // Implemented SaveAsync method
        {
            await _db.SaveChangesAsync();
        }
    }
}
