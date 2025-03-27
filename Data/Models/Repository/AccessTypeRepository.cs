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
    public class AccessTypeRepository : Repository<AccessType>, IAccessTypeRepository
    {
        private readonly ApplicationDbContext _db;

        public AccessTypeRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        // AddAsync - Adds a new access type record to the database
        public async Task AddAsync(AccessType accessType)
        {
            await _db.AccessTypes.AddAsync(accessType);
        }

        // Delete - Removes an access type record from the database
        public void Delete(AccessType accessType)
        {
            _db.AccessTypes.Remove(accessType);
        }

        // GetAllAsync - Retrieves all access type records
        public async Task<IEnumerable<AccessType>> GetAllAsync(string includeProperties = "")
        {
            IQueryable<AccessType> query = _db.AccessTypes;

            if (!string.IsNullOrEmpty(includeProperties))
            {
                foreach (var includeProperty in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(includeProperty);
                }
            }

            return await query.ToListAsync();
        }

        // GetFirstOrDefaultAsync - Retrieves a single access type record based on a predicate
        public async Task<AccessType> GetFirstOrDefaultAsync(Expression<Func<AccessType, bool>> predicate, string includeProperties = "")
        {
            IQueryable<AccessType> query = _db.AccessTypes;

            if (!string.IsNullOrEmpty(includeProperties))
            {
                foreach (var includeProperty in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(includeProperty);
                }
            }

            return await query.FirstOrDefaultAsync(predicate);
        }

        // GetAllByIdsAsync - Retrieves access type records based on a list of selected IDs
        public async Task<IEnumerable<AccessType>> GetAllByIdsAsync(List<int> selectedAccessTypeIds)
        {
            return await _db.AccessTypes
                             .Where(at => selectedAccessTypeIds.Contains(at.Id))  // Filter based on selected IDs
                             .ToListAsync();  // Retrieve matching records
        }

        // Update - Updates an existing access type record in the database
        public void Update(AccessType accessType)
        {
            _db.AccessTypes.Update(accessType);
        }

        // SaveAsync - Persists changes to the database
        public async Task SaveAsync()
        {
            await _db.SaveChangesAsync();
        }
    }
}