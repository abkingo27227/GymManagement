using GymManagement.Data;
using GymManagement.Models;
using GymManagement.Models.Repository.IRepositry;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace GymManagement.Models.Repository
{
    public class AttendanceRepository : Repository<Attendance>, IAttendanceRepository
    {
        private readonly ApplicationDbContext _db;

        public AttendanceRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public async Task AddAsync(Attendance attendance)
        {
            await _db.Attendances.AddAsync(attendance);
        }

        public void Delete(Attendance attendance)
        {
            _db.Attendances.Remove(attendance);
        }

        public async Task<IEnumerable<Attendance>> GetAllAsync(string includeProperties = "")
        {
            IQueryable<Attendance> query = _db.Attendances;

            if (!string.IsNullOrEmpty(includeProperties))
            {
                foreach (var includeProperty in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(includeProperty);
                }
            }

            return await query.ToListAsync();
        }

        public async Task<Attendance> GetFirstOrDefaultAsync(Expression<Func<Attendance, bool>> filter, string includeProperties = "")
        {
            IQueryable<Attendance> query = _db.Attendances;

            if (!string.IsNullOrEmpty(includeProperties))
            {
                foreach (var includeProperty in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(includeProperty);
                }
            }

            return await query.FirstOrDefaultAsync(filter);
        }

        public void Update(Attendance attendance)
        {
            _db.Attendances.Update(attendance);
        }
    }
}