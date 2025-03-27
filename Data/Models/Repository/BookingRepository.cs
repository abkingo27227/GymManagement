using GymManagement.Data;
using GymManagement.Models;
using GymManagement.Models.Repository.IRepositry;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GymManagement.Models.Repository
{
    public class BookingRepository : IBookingRepository
    {
        private readonly ApplicationDbContext _db;

        public BookingRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Booking>> GetAllAsync(string includeProperties = "")
        {
            IQueryable<Booking> query = _db.Bookings;
            if (!string.IsNullOrEmpty(includeProperties))
            {
                foreach (var includeProperty in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(includeProperty);
                }
            }
            return await query.ToListAsync();
        }

        public async Task<Booking> GetFirstOrDefaultAsync(Func<Booking, bool> predicate, string includes = "")
        {
            IQueryable<Booking> query = _db.Bookings;
            if (!string.IsNullOrEmpty(includes))
            {
                foreach (var includeProperty in includes.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(includeProperty);
                }
            }
            return await Task.FromResult(query.FirstOrDefault(predicate));
        }

        public async Task AddAsync(Booking entity)
        {
            await _db.Bookings.AddAsync(entity);
        }

        public void Update(Booking entity)
        {
            _db.Bookings.Update(entity);
        }

        public void Remove(Booking entity)
        {
            _db.Bookings.Remove(entity);
        }
    }
}