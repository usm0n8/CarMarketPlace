using Application.DTOs.CarDTOS;

namespace Application.Interfaces.Services;

public interface ICarService
{
    Task<IEnumerable<CarDto>> GetAllAsync();
    Task<CarDto> GetByIdAsync(int id);
    Task CreateAsync(CreateCarDto dto);
    Task UpdateAsync(int id, UpdateCarDto dto);
    Task DeleteAsync(int id);
}