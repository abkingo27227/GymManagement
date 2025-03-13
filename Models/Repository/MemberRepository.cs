// GymManagement/Models/Repositry/MemberRepository.cs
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
    public class MemberRepository : Repository<Member>, IMemberRepository
    {
        private readonly ApplicationDbContext _db;

        public MemberRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Member>> GetAllAsync(string includeProperties = "")
        {
            IQueryable<Member> query = _db.Members;
            foreach (var includeProperty in includeProperties.Split(
                new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                query = query.Include(includeProperty);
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

        public async Task<Member> GetAsync(int id)
        {
            return await _db.Members.FindAsync(id);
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
    }
}