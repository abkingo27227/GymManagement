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
    public class TrainerRepository : Repository<Trainer>, ITrainerRepository
    {
        private readonly ApplicationDbContext _db;

        public TrainerRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Trainer>> GetAllAsync(string includeProperties = "")
        {
            IQueryable<Trainer> query = _db.Trainers.AsNoTracking(); // Use AsNoTracking for read-only queries
            if (!string.IsNullOrEmpty(includeProperties))
            {
                foreach (var includeProperty in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(includeProperty);
                }
            }
            return await query.ToListAsync();
        }

        public async Task<Trainer> GetFirstOrDefaultAsync(Func<Trainer, bool> predicate, string includeProperties = "")
        {
            IQueryable<Trainer> query = _db.Trainers.AsNoTracking(); // Use AsNoTracking for read-only queries
            if (!string.IsNullOrEmpty(includeProperties))
            {
                foreach (var includeProperty in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(includeProperty);
                }
            }
            return await Task.FromResult(query.FirstOrDefault(predicate));
        }

        public async Task<IEnumerable<Trainer>> GetAllAsync()
        {
            return await _db.Trainers.AsNoTracking().ToListAsync(); // Use AsNoTracking for read-only queries
        }

        public async Task AddAsync(Trainer entity)
        {
            await _db.Trainers.AddAsync(entity);
        }

        public void Update(Trainer entity)
        {
            // Find the existing entity in the database
            var existingEntity = _db.Trainers.Local.FirstOrDefault(e => e.Id == entity.Id);
            if (existingEntity == null)
            {
                // If the entity is not being tracked, attach it
                _db.Trainers.Attach(entity);
                _db.Entry(entity).State = EntityState.Modified;
            }
            else
            {
                // If the entity is already being tracked, update its properties
                _db.Entry(existingEntity).CurrentValues.SetValues(entity);
            }
        }

        public void Remove(Trainer entity)
        {
            _db.Trainers.Remove(entity);
        }
    }
}