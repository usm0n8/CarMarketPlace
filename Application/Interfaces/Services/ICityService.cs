using Application.DTOs.CityDtos;

namespace Application.Interfaces.Services;

public interface ICityService
{
    Task<IEnumerable<CityDto>> GetAllAsync();
    Task<CityDto> GetByIdAsync(int id);
    Task CreateAsync(CreateCityDto dto);
    Task UpdateAsync(int id, UpdateCityDto dto);
    Task DeleteAsync(int id);
}