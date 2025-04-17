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

        public async Task AddAsync(Payment payment)
        {
            await _context.Payments.AddAsync(payment);
        }

        public async Task<IEnumerable<Payment>> GetAllAsync(
            Expression<Func<Payment, bool>>? filter = null,
            Func<IQueryable<Payment>, IOrderedQueryable<Payment>>? orderBy = null,
            string includeProperties = "")
        {
            IQueryable<Payment> query = _context.Payments;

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
                return await orderBy(query).ToListAsync();
            }

            return await query.ToListAsync();
        }

        public async Task<Payment> GetFirstOrDefaultAsync(
            Expression<Func<Payment, bool>> filter,
            string includeProperties = "")
        {
            IQueryable<Payment> query = _context.Payments;

            foreach (var includeProperty in includeProperties.Split(
                new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                query = query.Include(includeProperty);
            }

            return await query.FirstOrDefaultAsync(filter);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }

        public void Update(Payment payment)
        {
            _context.Payments.Update(payment);
        }

        // Methods for payment management
        public async Task<IEnumerable<Payment>> GetPaymentsByMemberAsync(int memberId)
        {
            return await _context.Payments
                .Where(p => p.MemberId == memberId)
                .Include(p => p.Subscription)
                .Include(p => p.Member)
                .OrderByDescending(p => p.PaymentDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Payment>> GetExpiredPaymentsAsync()
        {
            return await _context.Payments
                .Where(p => p.ExpiryDate < DateTime.UtcNow && p.Status != PaymentStatus.Refunded)
                .Include(p => p.Member)
                .Include(p => p.Subscription)
                .OrderBy(p => p.ExpiryDate)
                .ToListAsync();
        }

        public async Task<Payment> GetLatestPaymentAsync(int memberId)
        {
            return await _context.Payments
                .Where(p => p.MemberId == memberId)
                .Include(p => p.Subscription)
                .OrderByDescending(p => p.PaymentDate)
                .FirstOrDefaultAsync();
        }

        // Reporting methods implementation
        public async Task<decimal> GetTotalRevenueAsync(DateTime startDate, DateTime endDate)
        {
            return await _context.Payments
                .Where(p => p.PaymentDate >= startDate && p.PaymentDate <= endDate && p.Status == PaymentStatus.Paid)
                .SumAsync(p => p.Amount);
        }

        public async Task<Dictionary<string, decimal>> GetRevenueBySubscriptionTypeAsync(DateTime startDate, DateTime endDate)
        {
            return await _context.Payments
                .Where(p => p.PaymentDate >= startDate && p.PaymentDate <= endDate && p.Status == PaymentStatus.Paid)
                .Include(p => p.Subscription)
                .GroupBy(p => p.Subscription.PackageName)
                .Select(g => new { Type = g.Key, Total = g.Sum(p => p.Amount) })
                .ToDictionaryAsync(x => x.Type, x => x.Total);
        }

        public async Task<Dictionary<string, decimal>> GetMonthlyRevenueTrendAsync(int months)
        {
            var endDate = DateTime.UtcNow;
            var startDate = endDate.AddMonths(-months);

            return await _context.Payments
                .Where(p => p.PaymentDate >= startDate && p.PaymentDate <= endDate && p.Status == PaymentStatus.Paid)
                .GroupBy(p => new { p.PaymentDate.Year, p.PaymentDate.Month })
                .OrderBy(g => g.Key.Year)
                .ThenBy(g => g.Key.Month)
                .Select(g => new
                {
                    Period = $"{g.Key.Year}-{g.Key.Month:D2}",
                    Total = g.Sum(p => p.Amount)
                })
                .ToDictionaryAsync(x => x.Period, x => x.Total);
        }

        public async Task<IEnumerable<Payment>> GetExpiringPaymentsAsync(DateTime startDate, DateTime endDate)
        {
            return await _context.Payments
                .Where(p => p.ExpiryDate >= startDate && p.ExpiryDate <= endDate && p.Status == PaymentStatus.Paid)
                .Include(p => p.Member)
                .Include(p => p.Subscription)
                .OrderBy(p => p.ExpiryDate)
                .ToListAsync();
        }

        public async Task<Dictionary<string, int>> GetPaymentMethodDistributionAsync(DateTime startDate, DateTime endDate)
        {
            return await _context.Payments
                .Where(p => p.PaymentDate >= startDate && p.PaymentDate <= endDate && p.Status == PaymentStatus.Paid)
                .GroupBy(p => p.PaymentMethod)
                .Select(g => new { Method = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Method, x => x.Count);
        }

        public async Task<int> GetRenewalCountAsync(DateTime startDate, DateTime endDate)
        {
            return await _context.Payments
                .Where(p => p.PaymentDate >= startDate &&
                            p.PaymentDate <= endDate &&
                            p.IsRenewal &&
                            p.Status == PaymentStatus.Paid)
                .CountAsync();
        }
    }
}