// GymManagement/Models/Repository/IRepositry/IMemberRepository.cs
using GymManagement.Models;
using GymManagement.Models.Repositry;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace GymManagement.Models.Repository.IRepositry
{
    public interface IMemberRepository : IRepository<Member>
    {
        Task<IEnumerable<Member>> GetAllAsync(string includeProperties = "");
        Task<Member> GetFirstOrDefaultAsync(Expression<Func<Member, bool>> predicate, string includeProperties = "");
        Task<Member> GetAsync(int id);
        Task AddAsync(Member entity);
        void Update(Member entity);
        void Remove(Member entity);
        Task<IEnumerable<Member>> GetAllMembersAsync();
        Task SaveAsync();
    }
}