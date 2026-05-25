using ComputerManager.Data;
using ComputerManager.Models;
using Microsoft.EntityFrameworkCore;

namespace ComputerManager.Repositories
{
    public class PcRepository
    {
        private readonly AppDbContext _context;

        public PcRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PC>> GetAllAsync()
        {
            return await _context.PCs.ToListAsync();
        }

        public async Task<PC?> GetByIdAsync(int id)
        {
            return await _context.PCs.FindAsync(id);
        }

        public async Task<IEnumerable<PCComponent>> GetComponentsByPcIdAsync(int id)
        {
            return await _context.PCComponents
                .Include(pc => pc.Component)
                .Where(pc => pc.PCId == id)
                .ToListAsync();
        }

        public async Task<PC> CreateAsync(PC pc)
        {
            _context.PCs.Add(pc);
            await _context.SaveChangesAsync();
            return pc;
        }

        public async Task<bool> UpdateAsync(PC pc)
        {
            _context.PCs.Update(pc);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var pc = await _context.PCs.FindAsync(id);
            if (pc == null) return false;
            _context.PCs.Remove(pc);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
