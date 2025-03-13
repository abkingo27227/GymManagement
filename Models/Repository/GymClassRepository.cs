using GymManagement.Data;
using GymManagement.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GymManagement.Models.Repository
{
    public class GymClassRepository : IGymClassRepository
    {
        private readonly ApplicationDbContext _db;

        public GymClassRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<GymClass>> GetAllAsync(string includeProperties = "")
        {
            IQueryable<GymClass> query = _db.GymClasses;

            if (!string.IsNullOrEmpty(includeProperties))
            {
                foreach (var includeProperty in includeProperties.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(includeProperty);
                }
            }

            return await query.ToListAsync();
        }

        public async Task<GymClass> GetAsync(int id, string includeProperties = "")
        {
            IQueryable<GymClass> query = _db.GymClasses;

            if (!string.IsNullOrEmpty(includeProperties))
            {
                foreach (var includeProperty in includeProperties.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(includeProperty);
                }
            }

            return await query.FirstOrDefaultAsync(g => g.Id == id);
        }

        public async Task AddAsync(GymClass entity)
        {
            await _db.GymClasses.AddAsync(entity);
            await _db.SaveChangesAsync();
        }

        public void Update(GymClass entity)
        {
            _db.GymClasses.Update(entity);
            _db.SaveChanges();
        }

        public void Remove(GymClass entity)
        {
            _db.GymClasses.Remove(entity);
            _db.SaveChanges();
        }
    }
}