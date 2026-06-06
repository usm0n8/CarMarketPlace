using Application.DTOs.DealerDtos;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class DealerService : IDealerService
{
    private readonly IDealerRepository _dealerRepository;
    private readonly ILogger<DealerService> _logger;

    public DealerService(IDealerRepository dealerRepository, ILogger<DealerService> logger)
    {
        _dealerRepository = dealerRepository;
        _logger = logger;
    }

    public async Task<IEnumerable<DealerDto>> GetAllAsync()
    {
        _logger.LogInformation("Getting all dealers");
        var dealers = await _dealerRepository.GetAllAsync();

        return dealers.Select(d => new DealerDto
        {
            Id = d.Id,
            Name = d.Name,
            Address = d.Address,
            Phone = d.Phone,
            Email = d.Email,
            Rating = d.Rating,
            CityId = d.CityId,
        });
    }

    public async Task<DealerDto?> GetByIdAsync(int id)
    {
        _logger.LogInformation("Getting dealer with Id {Id}", id);
        var dealer = await _dealerRepository.GetByIdAsync(id);
        if (dealer == null) return null;

        return new DealerDto
        {
            Id = dealer.Id,
            Name = dealer.Name,
            Address = dealer.Address,
            Phone = dealer.Phone,
            Email = dealer.Email,
            Rating = dealer.Rating,
            CityId = dealer.CityId,
        };
    }

    public async Task CreateAsync(CreateDealerDto dto)
    {
        _logger.LogInformation("Creating new dealer: {Name}", dto.Name);

        var dealer = new Dealer
        {
            Name = dto.Name,
            Address = dto.Address,
            Phone = dto.Phone,
            Email = dto.Email,
            Rating = dto.Rating,
            CityId = dto.CityId
        };

        await _dealerRepository.AddAsync(dealer);
        _logger.LogInformation("Dealer created with Id {Id}", dealer.Id);
    }

    public async Task UpdateAsync(int id, UpdateDalerDto dto)
    {
        _logger.LogInformation("Updating dealer with Id {Id}", id);

        var dealer = await _dealerRepository.GetByIdAsync(id);
        if (dealer == null)
        {
            _logger.LogWarning("Dealer with Id {Id} not found", id);
            throw new KeyNotFoundException($"Dealer with Id {id} not found");
        }

        dealer.Name = dto.Name;
        dealer.Address = dto.Address;
        dealer.Phone = dto.Phone;
        dealer.Email = dto.Email;
        dealer.Rating = dto.Rating;
        dealer.CityId = dto.CityId;

        await _dealerRepository.UpdateAsync(dealer);
        _logger.LogInformation("Dealer with Id {Id} updated", id);
    }


    public async Task DeleteAsync(int id)
    {
        _logger.LogInformation("Deleting dealer with Id {Id}", id);

        var dealer = await _dealerRepository.GetByIdAsync(id);
        if (dealer == null)
        {
            _logger.LogWarning("Dealer with Id {Id} not found", id);
            throw new KeyNotFoundException($"Dealer with Id {id} not found");
        }

        await _dealerRepository.DeleteAsync(dealer);
        _logger.LogInformation("Dealer with Id {Id} deleted", id);
    }

    public Task<IEnumerable<DealerDto>> GetByCityIdAsync(int cityId)
    {
        throw new NotImplementedException();
    }
}