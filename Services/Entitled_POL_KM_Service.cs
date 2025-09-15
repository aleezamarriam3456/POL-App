using POL_App.Data;
using POL_App.Models;
using Microsoft.EntityFrameworkCore;

namespace POL_App.Services
{
    public class Entitled_POL_KM_Service
    {
        private readonly ApplicationDbContext _dbContext;

        public Entitled_POL_KM_Service(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // Create a new record
        public async Task<Entitled_POL_KM> CreateAsync(Entitled_POL_KM entity)
        {
            _dbContext.POLKMRecords.Add(entity);
            await _dbContext.SaveChangesAsync();
            return entity;
        }

        // Read all records
        public async Task<List<Entitled_POL_KM>> GetAllAsync()
        {
            return await _dbContext.POLKMRecords
                                   .OrderBy(r => r.Date) // optional: order by date
                                   .ToListAsync();
        }

        // Read a single record by Id
        public async Task<Entitled_POL_KM?> GetByIdAsync(int id)
        {
            return await _dbContext.POLKMRecords.FindAsync(id);
        }

        // Update an existing record
        public async Task UpdateAsync(Entitled_POL_KM entity)
        {
            _dbContext.POLKMRecords.Update(entity);
            await _dbContext.SaveChangesAsync();
        }

        // Delete a record by Id
        public async Task DeleteAsync(int id)
        {
            var entity = await _dbContext.POLKMRecords.FindAsync(id);
            if (entity != null)
            {
                _dbContext.POLKMRecords.Remove(entity);
                await _dbContext.SaveChangesAsync();
            }
        }
    }
}
