using Application.DTOs.BrandDtos;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class BrandService : IBrandService
{
    private readonly IBrendRepository _brandRepository;  // ← IBrandRepository (не IBrendRepository)
    private readonly ILogger<BrandService> _logger;

    public BrandService(IBrendRepository brandRepository, ILogger<BrandService> logger)
    {
        _brandRepository = brandRepository;
        _logger = logger;
    }

    public async Task<IEnumerable<BrandDto>> GetAllAsync()
    {
        _logger.LogInformation("GetAllBrand");
        var brands = await _brandRepository.GetAllAsync();
        return brands.Select(b => new BrandDto
        {
            Id = b.Id,
            Name = b.Name,
            Country = b.Country,
            LogoUrl = b.LogoUrl,
            Description = b.Description,
        });
    }

    public async Task<BrandDto?> GetByIdAsync(int id)
    {
        _logger.LogInformation("Getting brand with id {Id}", id);
        var brand = await _brandRepository.GetByIdAsync(id);
        if (brand == null) return null;

        return new BrandDto
        {
            Id = brand.Id,
            Name = brand.Name,
            Country = brand.Country,
            LogoUrl = brand.LogoUrl,
            Description = brand.Description
        };
    }

    public async Task CreateAsync(CreateBrandDto dto)
    {
        _logger.LogInformation("Creating new brand: {Name}", dto.Name);
        
        var brand = new Brand
        {
            Name = dto.Name,
            Country = dto.Country,
            LogoUrl = dto.LogoUrl,
            Description = dto.Description
        };

        await _brandRepository.AddAsync(brand);
        _logger.LogInformation("Brand created successfully with Id {Id}", brand.Id);
    }

    public async Task UpdateAsync(int id, UpdateBrand dto)
    {
        _logger.LogInformation("Updating brand with Id {Id}", id);
        
        var brand = await _brandRepository.GetByIdAsync(id);
        if (brand == null)
        {
            _logger.LogWarning("Brand with Id {Id} not found", id);
            throw new KeyNotFoundException($"Brand with Id {id} not found");
        }

        brand.Name = dto.Name;
        brand.Country = dto.Country;
        brand.LogoUrl = dto.LogoUrl;
        brand.Description = dto.Description;

        await _brandRepository.UpdateAsync(brand);
        _logger.LogInformation("Brand with Id {Id} updated", id);
    }

    public async Task DeleteAsync(int id)
    {
        _logger.LogInformation("Deleting brand with Id {Id}", id);
        
        var brand = await _brandRepository.GetByIdAsync(id);
        if (brand == null)
        {
            _logger.LogWarning("Brand with Id {Id} not found", id);
            throw new KeyNotFoundException($"Brand with Id {id} not found");
        }

        await _brandRepository.DeleteAsync(brand);
        _logger.LogInformation("Brand with Id {Id} deleted", id);
    }
}