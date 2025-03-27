using GymManagement.Models;
using GymManagement.Models.Repositry;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace GymManagement.Models.Repository.IRepositry
{
    public interface IAttendanceRepository : IRepository<Attendance>
    {
        Task AddAsync(Attendance attendance);
        void Delete(Attendance attendance);
        Task<IEnumerable<Attendance>> GetAllAsync(string includeProperties = "");
        Task<Attendance> GetFirstOrDefaultAsync(Expression<Func<Attendance, bool>> filter, string includeProperties = "");
        void Update(Attendance attendance);
        Task SaveAsync(); // Add this method
    }
}