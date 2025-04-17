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
    public class MemberRepository : Repository<Member>, IMemberRepository
    {
        private readonly ApplicationDbContext _db;

        public MemberRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Member>> GetAllAsync(
            Expression<Func<Member, bool>>? filter = null,
            Func<IQueryable<Member>, IOrderedQueryable<Member>>? orderBy = null,
            string includeProperties = "")
        {
            IQueryable<Member> query = _db.Members;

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

        public async Task<Member> GetFirstOrDefaultAsync(
            Expression<Func<Member, bool>> predicate,
            string includeProperties = "")
        {
            IQueryable<Member> query = _db.Members;

            foreach (var includeProperty in includeProperties.Split(
                new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                query = query.Include(includeProperty);
            }

            return await query.FirstOrDefaultAsync(predicate);
        }

        public async Task<Member> GetAsync(int id, string includeProperties = "")
        {
            IQueryable<Member> query = _db.Members;

            foreach (var includeProperty in includeProperties.Split(
                new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                query = query.Include(includeProperty);
            }

            return await query.FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task AddAsync(Member entity)
        {
            await _db.Members.AddAsync(entity);
        }

        public void Update(Member entity)
        {
            _db.Members.Update(entity);
        }

        public void Remove(Member entity)
        {
            _db.Members.Remove(entity);
        }

        public async Task<IEnumerable<Member>> GetAllMembersAsync()
        {
            return await _db.Members.ToListAsync();
        }

        public async Task SaveAsync()
        {
            await _db.SaveChangesAsync();
        }

        // Reporting methods implementation
        public async Task<int> GetActiveMemberCountAsync()
        {
            return await _db.Members
                .Where(m => m.IsActive)
                .CountAsync();
        }

        public async Task<int> GetNewMemberCountAsync(DateTime startDate, DateTime endDate)
        {
            return await _db.Members
                .Where(m => m.JoinDate >= startDate && m.JoinDate <= endDate)
                .CountAsync();
        }

        public async Task<Dictionary<string, int>> GetMembersBySubscriptionTypeAsync()
        {
            return await _db.Members
                .Where(m => m.IsActive && m.Subscription != null)
                .Include(m => m.Subscription)
                .GroupBy(m => m.Subscription.PackageName)
                .Select(g => new { Type = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Type, x => x.Count);
        }

        public async Task<Dictionary<string, int>> GetGenderDistributionAsync()
        {
            return await _db.Members
                .Where(m => m.IsActive && m.Gender != null)
                .GroupBy(m => m.Gender.ToString())
                .Select(g => new { Gender = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Gender, x => x.Count);
        }

        public async Task<Dictionary<string, int>> GetNewMembersByMonthAsync(DateTime startDate, DateTime endDate)
        {
            return await _db.Members
                .Where(m => m.JoinDate >= startDate && m.JoinDate <= endDate)
                .GroupBy(m => new { m.JoinDate.Year, m.JoinDate.Month })
                .OrderBy(g => g.Key.Year)
                .ThenBy(g => g.Key.Month)
                .Select(g => new
                {
                    Period = $"{g.Key.Year}-{g.Key.Month:D2}",
                    Count = g.Count()
                })
                .ToDictionaryAsync(x => x.Period, x => x.Count);
        }

        public async Task<int> GetMembersWithTrainerCountAsync()
        {
            return await _db.Members
                .Where(m => m.IsActive && m.TrainerId != null && !m.NoTrainer)
                .CountAsync();
        }
    }
}