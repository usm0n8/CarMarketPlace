using Application.DTOs.DealerDtos;

namespace Application.Interfaces.Services;

public interface IDealerService
{
    Task<IEnumerable<DealerDto>> GetAllAsync();
    Task<DealerDto> GetByIdAsync(int id);
    Task CreateAsync(CreateDealerDto dto);
    Task UpdateAsync(int id, UpdateDalerDto dto);
    Task DeleteAsync(int id);
}