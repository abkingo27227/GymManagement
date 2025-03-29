using GymManagement.Models;
using GymManagement.Models.Repositry;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GymManagement.Models.Repository.IRepositry
{
    public interface ISubscriptionRepository : IRepository<Subscription>
    {
        Task<IEnumerable<Subscription>> GetAllAsync(string includeProperties = "");
        Task<Subscription> GetAsync(int id); // Added this method
        Task<Subscription> GetFirstOrDefaultAsync(Func<Subscription, bool> predicate, string includeProperties = "");
        Task AddAsync(Subscription entity);
        void Update(Subscription entity);
        void Remove(Subscription entity);
    }
}