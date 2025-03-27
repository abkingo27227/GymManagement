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
            Expression<Func<Expense, bool>> filter = null)
        {
            IQueryable<Expense> query = _db.Expenses;

            foreach (var includeProperty in includeProperties.Split(
                new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                query = query.Include(includeProperty);
            }

            if (filter != null)
            {
                query = query.Where(filter);
            }

            return await query.ToListAsync();
        }

        // Single ID lookup (Without Include)
        public async Task<Expense> GetAsync(int id)
        {
            return await _db.Expenses.FirstOrDefaultAsync(e => e.Id == id);
        }

        // Single ID lookup (With Include)
        public async Task<Expense> GetAsync(int id, string includeProperties)
        {
            IQueryable<Expense> query = _db.Expenses;

            if (!string.IsNullOrEmpty(includeProperties))
            {
                foreach (var includeProperty in includeProperties.Split(
                    new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(includeProperty);
                }
            }

            return await query.FirstOrDefaultAsync(e => e.Id == id);
        }

        // Add a new Expense
        public async Task AddAsync(Expense expense)
        {
            await _db.Expenses.AddAsync(expense);
            await _db.SaveChangesAsync();
        }

        // Retrieve expenses by date range
        public async Task<IEnumerable<Expense>> GetExpensesByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _db.Expenses
                .Include(e => e.ExpenseCategory)
                .Where(e => e.ExpenseDate >= startDate && e.ExpenseDate <= endDate)
                .OrderByDescending(e => e.ExpenseDate)
                .ToListAsync();
        }

        // Retrieve expenses by category
        public async Task<IEnumerable<Expense>> GetExpensesByCategoryAsync(int categoryId)
        {
            return await _db.Expenses
                .Include(e => e.ExpenseCategory)
                .Where(e => e.ExpenseCategoryId == categoryId)
                .OrderByDescending(e => e.ExpenseDate)
                .ToListAsync();
        }

        // Retrieve total expenses within a date range
        public async Task<decimal> GetTotalExpensesByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _db.Expenses
                .Where(e => e.ExpenseDate >= startDate && e.ExpenseDate <= endDate && e.Status == ExpenseStatus.Approved)
                .SumAsync(e => e.Amount);
        }

        // Approve an expense
        public async Task ApproveExpenseAsync(int expenseId, string approvedBy)
        {
            var expense = await _db.Expenses.FindAsync(expenseId);
            if (expense != null)
            {
                expense.Status = ExpenseStatus.Approved;
                expense.ApprovedDate = DateTime.UtcNow;
                expense.ApprovedBy = approvedBy;
                await _db.SaveChangesAsync();
            }
        }
    }
}
