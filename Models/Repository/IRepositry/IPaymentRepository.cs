using GymManagement.Models;
using GymManagement.Models.Repositry;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace GymManagement.Models.Repository.IRepositry
{
    public interface IPaymentRepository : IRepository<Payment>
    {
        Task<IEnumerable<Payment>> GetAllAsync(string includeProperties = "");
        Task<Payment> GetFirstOrDefaultAsync(Expression<Func<Payment, bool>> predicate, string includeProperties = "");
        Task AddAsync(Payment entity);
        void Update(Payment entity);
        void Remove(Payment entity);
        Task SaveAsync();
    }
}
