using GymManagement.Data;
using GymManagement.Models;
using GymManagement.Models.Repository;
using GymManagement.Models.Repository.IRepositry;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace GymManagement.Models.Repositry
{
    public class PaymentRepository : Repository<Payment>, IPaymentRepository
    {
        private readonly ApplicationDbContext _context;

        public PaymentRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        // Get all payments with optional include properties (eager loading)
        public async Task<IEnumerable<Payment>> GetAllAsync(string includeProperties = "")
        {
            IQueryable<Payment> query = _context.Payments;

            if (!string.IsNullOrEmpty(includeProperties))
            {
                foreach (var includeProperty in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(includeProperty);
                }
            }
            return await query.ToListAsync();
        }

        // Get a payment by predicate with optional include properties
        public async Task<Payment> GetFirstOrDefaultAsync(Expression<Func<Payment, bool>> predicate, string includeProperties = "")
        {
            IQueryable<Payment> query = _context.Payments;

            if (!string.IsNullOrEmpty(includeProperties))
            {
                foreach (var includeProperty in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(includeProperty);
                }
            }

            return await query.FirstOrDefaultAsync(predicate);
        }

        public async Task AddAsync(Payment entity)
        {
            await _context.Payments.AddAsync(entity);
        }

        public void Update(Payment entity)
        {
            _context.Payments.Update(entity);
        }

        public void Remove(Payment entity)
        {
            _context.Payments.Remove(entity);
        }

        // Save changes to the database
        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
