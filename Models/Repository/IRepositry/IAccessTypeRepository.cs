using GymManagement.Models;
using GymManagement.Models.Repositry;
using System;
using System.Collections.Generic;
using System.Linq;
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
        Task SaveAsync();  // Add this method definition

        Task<IEnumerable<AccessType>> GetAllByIdsAsync(List<int> selectedAccessTypeIds); // Add this method
    }
}