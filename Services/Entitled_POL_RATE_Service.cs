using POL_App.Data;
using POL_App.Models;
using Microsoft.EntityFrameworkCore;

namespace POL_App.Services
{
    public class Entitled_POL_RATE_Service
    {
        private readonly ApplicationDbContext _dbContext;

        public Entitled_POL_RATE_Service(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // Create
        public async Task<POL_FuelRate> CreateAsync(POL_FuelRate entity)
        {
            _dbContext.POL_FuelRates.Add(entity);
            await _dbContext.SaveChangesAsync();
            return entity;
        }

        // Read all
        public async Task<List<POL_FuelRate>> GetAllAsync()
        {
            return await _dbContext.POL_FuelRates.ToListAsync();
        }

        // Read by Id
        public async Task<POL_FuelRate?> GetByIdAsync(int id)
        {
            return await _dbContext.POL_FuelRates.FindAsync(id);
        }

        // Update
        public async Task UpdateAsync(POL_FuelRate entity)
        {
            _dbContext.POL_FuelRates.Update(entity);
            await _dbContext.SaveChangesAsync();
        }

        // Delete
        public async Task DeleteAsync(int id)
        {
            var entity = await _dbContext.POL_FuelRates.FindAsync(id);
            if (entity != null)
            {
                _dbContext.POL_FuelRates .Remove(entity);
                await _dbContext.SaveChangesAsync();
            }
        }
    }
}
