using Application.DTOs;
using Application.DTOs.CarDTOS;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;
using Microsoft.Extensions.Logging;


namespace Application.Services;

public class CarService : ICarService
{
    private readonly ICarRepository _carRepository;
    private readonly ILogger<CarService> _logger;

    public CarService(ICarRepository carRepository,  ILogger<CarService> logger)
    {
        _carRepository = carRepository;
        _logger = logger;
    }
    
    public async Task<IEnumerable<CarDto>> GetAllAsync()
    {
        var cars = await _carRepository.GetAllAsync();
        return cars.Select(c => new CarDto
        {
            Id = c.Id,
            BrandName = c.Brand.Name,
            Model = c.Model,
            Year = c.Year,
            Price = c.Price,
            Mileage = c.Mileage,
            Color = c.Color,
            FuelType = c.FuelType,
            Transmission = c.Transmission,
            DealerName = c.Dealer.Name,
            IsAvailable = c.IsAvailable,
            Description = c.Description
        });
    }

    public async Task<CarDto> GetByIdAsync(int id)
    {
        _logger.LogInformation("Getting car with Id {id}", id);
        var car = await _carRepository.GetByIdAsync(id);
        if (car == null) return null;

        return new CarDto
        {
            Id = car.Id,
            BrandName = car.Brand?.Name,
            Model = car.Model,
            Year = car.Year,
            Price = car.Price,
            Mileage = car.Mileage,
            Color = car.Color,
            FuelType = car.FuelType,
            Transmission = car.Transmission,
            DealerName = car.Dealer?.Name,
            IsAvailable = car.IsAvailable,
            Description = car.Description
        };
    }

    public async Task CreateAsync(CreateCarDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Model))
            throw new ArgumentException("Model is required");

        var car = new Car
        {
            BrandId = dto.BrandId,
            Model = dto.Model,
            Year = dto.Year,
            Price = dto.Price,
            Mileage = dto.Mileage,
            Color = dto.Color,
            FuelType = dto.FuelType,
            Transmission = dto.Transmission,
            DealerId = dto.DealerId,
            IsAvailable = true,
            Description = dto.Description
        };

        await _carRepository.AddAsync(car);
    }

    public async Task UpdateAsync(int id, UpdateCarDto dto)
    {
        var car = await _carRepository.GetByIdAsync(id);
        if (car == null)
            throw new KeyNotFoundException($"Car with Id {id} not found");

        car.BrandId = dto.BrandId;
        car.Model = dto.Model;
        car.Year = dto.Year;
        car.Price = dto.Price;
        car.Mileage = dto.Mileage;
        car.Color = dto.Color;
        car.FuelType = dto.FuelType;
        car.Transmission = dto.Transmission;
        car.DealerId = dto.DealerId;
        car.IsAvailable = dto.IsAvailable;
        car.Description = dto.Description;

        await _carRepository.UpdateAsync(car);
    }

    public async Task DeleteAsync(int id)
    {
        var car = await _carRepository.GetByIdAsync(id);
        if (car == null)
            throw new KeyNotFoundException($"Car with Id {id} not found");

        await _carRepository.DeleteAsync(car);
    }
}