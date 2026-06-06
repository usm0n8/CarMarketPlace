using Application.DTOs.CityDtos;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/cities")]
public class CityController : ControllerBase
{
    private readonly ICityService _cityService;

    public CityController(ICityService cityService)
    {
        _cityService = cityService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var cities = await _cityService.GetAllAsync();
        return Ok(cities);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var city = await _cityService.GetByIdAsync(id);
        if (city == null) return NotFound();
        return Ok(city);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateCityDto dto)
    {
        await _cityService.CreateAsync(dto);
        return Ok(new { message = "City created successfully" });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateCityDto dto)
    {
        await _cityService.UpdateAsync(id, dto);
        return Ok(new { message = "City updated successfully" });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _cityService.DeleteAsync(id);
        return Ok(new { message = "City deleted successfully" });
    }
}