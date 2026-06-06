using Application.DTOs.BrandDtos;
using Domain.Entities;

namespace Application.Interfaces.Services;

public interface IBrandService
{
    Task<IEnumerable<BrandDto>> GetAllAsync();
    Task<BrandDto> GetByIdAsync(int id);
    Task CreateAsync(CreateBrandDto dto);
    Task UpdateAsync(int id, UpdateBrand dto);
    Task DeleteAsync(int id);
}