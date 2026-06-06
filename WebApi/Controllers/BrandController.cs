using Application.DTOs.BrandDtos;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/brands")]
public class BrandController : ControllerBase
{
    private readonly IBrandService _brandService;

    public BrandController(IBrandService brandService)
    {
        _brandService = brandService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var brands = await _brandService.GetAllAsync();
        return Ok(brands);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var brand = await _brandService.GetByIdAsync(id);
        if (brand == null) return NotFound();
        return Ok(brand);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateBrandDto dto)
    {
        await _brandService.CreateAsync(dto);
        return Ok(new { message = "Brand created successfully" });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateBrand dto)
    {
        await _brandService.UpdateAsync(id, dto);
        return Ok(new { message = "Brand updated successfully" });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _brandService.DeleteAsync(id);
        return Ok(new { message = "Brand deleted successfully" });
    }
}