using GymManagement.Models;
using GymManagement.Models.Repositry;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace GymManagement.Models.Repository.IRepositry
{
    public interface IPaymentRepository : IRepository<Payment>
    {
        Task AddAsync(Payment payment);
        Task<IEnumerable<Payment>> GetAllAsync(
            Expression<Func<Payment, bool>>? filter = null,
            Func<IQueryable<Payment>, IOrderedQueryable<Payment>>? orderBy = null,
            string includeProperties = "");

        Task<Payment> GetFirstOrDefaultAsync(
            Expression<Func<Payment, bool>> filter,
            string includeProperties = "");
        Task SaveAsync();
        void Update(Payment payment);

        // Methods for payment management
        Task<IEnumerable<Payment>> GetPaymentsByMemberAsync(int memberId);
        Task<IEnumerable<Payment>> GetExpiredPaymentsAsync();
        Task<Payment> GetLatestPaymentAsync(int memberId);

        // Reporting methods
        Task<decimal> GetTotalRevenueAsync(DateTime startDate, DateTime endDate);
        Task<Dictionary<string, decimal>> GetRevenueBySubscriptionTypeAsync(DateTime startDate, DateTime endDate);
        Task<Dictionary<string, decimal>> GetMonthlyRevenueTrendAsync(int months);
        Task<IEnumerable<Payment>> GetExpiringPaymentsAsync(DateTime startDate, DateTime endDate);
        Task<Dictionary<string, int>> GetPaymentMethodDistributionAsync(DateTime startDate, DateTime endDate);
        Task<int> GetRenewalCountAsync(DateTime startDate, DateTime endDate);
    }
}