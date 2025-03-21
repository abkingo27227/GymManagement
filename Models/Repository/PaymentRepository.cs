using GymManagement.Data;
using GymManagement.Models;
using GymManagement.Models.Repository.IRepositry;
using GymManagement.Models.Repository;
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

        // Implementing GetAllAsync
        public async Task<IEnumerable<Payment>> GetAllAsync(
            Expression<Func<Payment, bool>>? filter = null,
            Func<IQueryable<Payment>, IQueryable<Payment>>? include = null)
        {
            IQueryable<Payment> query = _context.Payments;

            if (include != null)
            {
                query = include(query);
            }

            if (filter != null)
            {
                query = query.Where(filter);
            }

            return await query.ToListAsync();
        }

        // Implementing GetFirstOrDefaultAsync
        public async Task<Payment> GetFirstOrDefaultAsync(
            Expression<Func<Payment, bool>> filter,
            Func<IQueryable<Payment>, IQueryable<Payment>>? include = null)
        {
            IQueryable<Payment> query = _context.Payments;

            if (include != null)
            {
                query = include(query);
            }

            return await query.FirstOrDefaultAsync(filter);
        }

        // Implementing AddAsync
        public async Task AddAsync(Payment payment)
        {
            await _context.Payments.AddAsync(payment);
        }

        // Implementing SaveAsync
        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }

        // Implementing Update
        public void Update(Payment payment)
        {
            _context.Payments.Update(payment);
        }
    }
}
