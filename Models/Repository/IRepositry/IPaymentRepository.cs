// IPaymentRepository.cs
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
            Func<IQueryable<Payment>, IQueryable<Payment>>? include = null);

        Task<Payment> GetFirstOrDefaultAsync(
            Expression<Func<Payment, bool>> filter,
            Func<IQueryable<Payment>, IQueryable<Payment>>? include = null);
        Task SaveAsync();
        void Update(Payment payment);
    }
}