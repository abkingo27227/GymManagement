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

        // Reporting methods
        Task<int> GetActiveMemberCountAsync();
        Task<int> GetNewMemberCountAsync(DateTime startDate, DateTime endDate);
        Task<Dictionary<string, int>> GetMembersBySubscriptionTypeAsync();
        Task<Dictionary<string, int>> GetGenderDistributionAsync();
        Task<Dictionary<string, int>> GetNewMembersByMonthAsync(DateTime startDate, DateTime endDate);
        Task<int> GetMembersWithTrainerCountAsync();
    }
}