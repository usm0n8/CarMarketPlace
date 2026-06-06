using Application.DTOs.BrandDtos;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IBrendRepository
{
    Task<IEnumerable<Brand>> GetAllAsync();
    Task<Brand?> GetByIdAsync(int id);
    Task AddAsync(Brand brand);
    Task UpdateAsync(Brand brand);
    Task DeleteAsync(Brand brand);
}