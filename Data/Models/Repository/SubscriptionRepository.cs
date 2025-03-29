using GymManagement.Data;
using GymManagement.Models;
using GymManagement.Models.Repository.IRepositry;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GymManagement.Models.Repository
{
    public class SubscriptionRepository : Repository<Subscription>, ISubscriptionRepository
    {
        private readonly ApplicationDbContext _db;

        public SubscriptionRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Subscription>> GetAllAsync(string includeProperties = "")
        {
            IQueryable<Subscription> query = _db.Subscriptions;
            if (!string.IsNullOrEmpty(includeProperties))
            {
                foreach (var includeProperty in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(includeProperty);
                }
            }
            return await query.ToListAsync();
        }

        // New method implementation
        public async Task<Subscription> GetAsync(int id)
        {
            return await _db.Subscriptions.FindAsync(id);
        }

        public async Task<Subscription> GetFirstOrDefaultAsync(Func<Subscription, bool> predicate, string includeProperties = "")
        {
            IQueryable<Subscription> query = _db.Subscriptions;
            if (!string.IsNullOrEmpty(includeProperties))
            {
                foreach (var includeProperty in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(includeProperty);
                }
            }
            return await Task.FromResult(query.FirstOrDefault(predicate));
        }

        public async Task<IEnumerable<Subscription>> GetAllAsync()
        {
            return await _db.Subscriptions.ToListAsync();
        }

        public async Task AddAsync(Subscription entity)
        {
            await _db.Subscriptions.AddAsync(entity);
        }

        public void Update(Subscription entity)
        {
            _db.Subscriptions.Update(entity);
        }

        public void Remove(Subscription entity)
        {
            _db.Subscriptions.Remove(entity);
        }
    }
}