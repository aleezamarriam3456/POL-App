using POL_App.Data;
using POL_App.Models;
using Microsoft.EntityFrameworkCore;

namespace POL_App.Services
{
    public class Entitled_POL_PNO_Service
    {
        private readonly ApplicationDbContext _dbContext;

        public Entitled_POL_PNO_Service(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // Create
        public async Task<Entitled_POL_PNO> CreateAsync(Entitled_POL_PNO entity)
        {
            _dbContext.EntitledPOLPNOs.Add(entity);
            await _dbContext.SaveChangesAsync();
            return entity;
        }

        // Read all
        public async Task<List<Entitled_POL_PNO>> GetAllAsync()
        {
            return await _dbContext.EntitledPOLPNOs.ToListAsync();
        }

        // Read by Id
        public async Task<Entitled_POL_PNO?> GetByIdAsync(int id)
        {
            return await _dbContext.EntitledPOLPNOs.FindAsync(id);
        }

        // Update
        public async Task UpdateAsync(Entitled_POL_PNO entity)
        {
            _dbContext.EntitledPOLPNOs.Update(entity);
            await _dbContext.SaveChangesAsync();
        }

        // Delete
        public async Task DeleteAsync(int id)
        {
            var entity = await _dbContext.EntitledPOLPNOs.FindAsync(id);
            if (entity != null)
            {
                _dbContext.EntitledPOLPNOs.Remove(entity);
                await _dbContext.SaveChangesAsync();
            }
        }
    }
}
