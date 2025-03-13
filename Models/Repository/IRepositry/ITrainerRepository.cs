using GymManagement.Models;
using GymManagement.Models.Repositry;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GymManagement.Models.Repository.IRepositry
{
    public interface ITrainerRepository : IRepository<Trainer>
    {
        Task<IEnumerable<Trainer>> GetAllAsync(string includeProperties = "");
        Task<Trainer> GetFirstOrDefaultAsync(Func<Trainer, bool> predicate, string includeProperties = "");
        Task AddAsync(Trainer entity);
        void Update(Trainer entity);
        void Remove(Trainer entity);
    }
}