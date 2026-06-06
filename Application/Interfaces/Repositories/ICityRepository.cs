using Application.DTOs.CityDtos;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface ICityRepository
{
    Task<IEnumerable<City>> GetAllAsync();
    Task<City?> GetByIdAsync(int id);
    Task AddAsync(City car);
    Task UpdateAsync(City car);
    Task DeleteAsync(City car);
}