using Application.DTOs.CityDtos;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class CityService : ICityService
{
    private readonly ICityRepository _cityRepository;
    private readonly ILogger<CityService> _logger;

    public CityService(ICityRepository cityRepository, ILogger<CityService> logger)
    {
        _cityRepository = cityRepository;
        _logger = logger;
    }

    public async Task<IEnumerable<CityDto>> GetAllAsync()
    {
        _logger.LogInformation("Getting all cities");
        var cities = await _cityRepository.GetAllAsync();
        
        return cities.Select(c => new CityDto
        {
            Id = c.Id,
            Name = c.Name,
            Region = c.Region,
            Country = c.Country
        });
    }

    public async Task<CityDto?> GetByIdAsync(int id)
    {
        _logger.LogInformation("Getting city with Id {Id}", id);
        var city = await _cityRepository.GetByIdAsync(id);
        if (city == null) return null;

        return new CityDto
        {
            Id = city.Id,
            Name = city.Name,
            Region = city.Region,
            Country = city.Country
        };
    }

    public async Task CreateAsync(CreateCityDto dto)
    {
        _logger.LogInformation("Creating new city: {Name}", dto.Name);
        
        var city = new City
        {
            Name = dto.Name,
            Region = dto.Region,
            Country = dto.Country
        };

        await _cityRepository.AddAsync(city);
        _logger.LogInformation("City created with Id {Id}", city.Id);
    }

    public async Task UpdateAsync(int id, UpdateCityDto dto)
    {
        _logger.LogInformation("Updating city with Id {Id}", id);
        
        var city = await _cityRepository.GetByIdAsync(id);
        if (city == null)
        {
            _logger.LogWarning("City with Id {Id} not found", id);
            throw new KeyNotFoundException($"City with Id {id} not found");
        }

        city.Name = dto.Name;
        city.Region = dto.Region;
        city.Country = dto.Country;

        await _cityRepository.UpdateAsync(city);
        _logger.LogInformation("City with Id {Id} updated", id);
    }

    public async Task DeleteAsync(int id)
    {
        _logger.LogInformation("Deleting city with Id {Id}", id);
        
        var city = await _cityRepository.GetByIdAsync(id);
        if (city == null)
        {
            _logger.LogWarning("City with Id {Id} not found", id);
            throw new KeyNotFoundException($"City with Id {id} not found");
        }

        await _cityRepository.DeleteAsync(city);
        _logger.LogInformation("City with Id {Id} deleted", id);
    }
}