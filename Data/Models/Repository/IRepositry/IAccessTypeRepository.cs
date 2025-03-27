using GymManagement.Models.Repositry;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace GymManagement.Models.Repository.IRepositry
{
    public interface IAccessTypeRepository : IRepository<AccessType>
    {
        Task AddAsync(AccessType accessType);
        void Delete(AccessType accessType);
        Task<IEnumerable<AccessType>> GetAllAsync(string includeProperties = "");
        Task<AccessType> GetFirstOrDefaultAsync(Expression<Func<AccessType, bool>> predicate, string includeProperties = "");
        void Update(AccessType accessType);
        Task SaveAsync();

        // Method to get AccessTypes by a list of IDs
        Task<IEnumerable<AccessType>> GetAllByIdsAsync(List<int> selectedAccessTypeIds);
    }
}
