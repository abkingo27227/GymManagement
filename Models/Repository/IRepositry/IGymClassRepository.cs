using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GymManagement.Models.Repository
{
    public interface IGymClassRepository
    {
        Task<IEnumerable<GymClass>> GetAllAsync(string includeProperties = "");
        Task<GymClass> GetAsync(int id, string includeProperties = "");
        Task AddAsync(GymClass entity);
        void Update(GymClass entity);
        void Remove(GymClass entity);
      
    }
}