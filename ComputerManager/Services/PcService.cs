using ComputerManager.DTOs;
using ComputerManager.Models;
using ComputerManager.Repositories;

namespace ComputerManager.Services
{
    public class PcService
    {
        private readonly PcRepository _repository;

        public PcService(PcRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<PcGetAllDto>> GetAllAsync()
        {
            var pcs = await _repository.GetAllAsync();
            return pcs.Select(p => new PcGetAllDto
            {
                Id = p.Id,
                Name = p.Name,
                Weight = p.Weight,
                Warranty = p.Warranty,
                CreatedAt = p.CreatedAt,
                Stock = p.Stock
            });
        }

        public async Task<IEnumerable<PcComponentDto>?> GetComponentsByPcIdAsync(int id)
        {
            var pc = await _repository.GetByIdAsync(id);
            if (pc == null) return null;

            var components = await _repository.GetComponentsByPcIdAsync(id);
            return components.Select(c => new PcComponentDto
            {
                ComponentCode = c.ComponentCode,
                ComponentName = c.Component.Name,
                Description = c.Component.Description,
                Amount = c.Amount
            });
        }

        public async Task<PcGetAllDto> CreateAsync(PcCreateDto dto)
        {
            var pc = new PC
            {
                Name = dto.Name,
                Weight = dto.Weight,
                Warranty = dto.Warranty,
                CreatedAt = dto.CreatedAt,
                Stock = dto.Stock
            };

            var created = await _repository.CreateAsync(pc);
            return new PcGetAllDto
            {
                Id = created.Id,
                Name = created.Name,
                Weight = created.Weight,
                Warranty = created.Warranty,
                CreatedAt = created.CreatedAt,
                Stock = created.Stock
            };
        }

        public async Task<bool?> UpdateAsync(int id, PcUpdateDto dto)
        {
            var pc = await _repository.GetByIdAsync(id);
            if (pc == null) return null;

            pc.Name = dto.Name;
            pc.Weight = dto.Weight;
            pc.Warranty = dto.Warranty;
            pc.CreatedAt = dto.CreatedAt;
            pc.Stock = dto.Stock;

            return await _repository.UpdateAsync(pc);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }
    }
}
