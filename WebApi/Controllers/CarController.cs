using Application.DTOs;
using Application.DTOs.CarDTOS;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/cars")]
public class CarController : ControllerBase
{
    private readonly ICarService _carService;

    public CarController(ICarService carService)
    {
        _carService = carService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var cars = await _carService.GetAllAsync();
        return Ok(cars);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var car = await _carService.GetByIdAsync(id);
        if (car == null) return NotFound();
        return Ok(car);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateCarDto dto)
    {
        await _carService.CreateAsync(dto);
        return Ok(new { message = "Car created successfully" });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateCarDto dto)
    {
        await _carService.UpdateAsync(id, dto);
        return Ok(new { message = "Car updated successfully" });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _carService.DeleteAsync(id);
        return Ok(new { message = "Car deleted successfully" });
    }
}