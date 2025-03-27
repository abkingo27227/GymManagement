using GymManagement.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GymManagement.Models.Repository.IRepositry
{
    public interface IBookingRepository
    {
        Task<IEnumerable<Booking>> GetAllAsync(string includeProperties = "");
        Task<Booking> GetFirstOrDefaultAsync(Func<Booking, bool> predicate, string includes = "");
        Task AddAsync(Booking entity);
        void Update(Booking entity);
        void Remove(Booking entity);
    }
}