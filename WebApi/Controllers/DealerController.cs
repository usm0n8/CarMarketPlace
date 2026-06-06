using Application.DTOs.DealerDtos;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/dealers")]
public class DealerController : ControllerBase
{
    private readonly IDealerService _dealerService;

    public DealerController(IDealerService dealerService)
    {
        _dealerService = dealerService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var dealers = await _dealerService.GetAllAsync();
        return Ok(dealers);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var dealer = await _dealerService.GetByIdAsync(id);
        if (dealer == null) return NotFound();
        return Ok(dealer);
    }
    

    [HttpPost]
    public async Task<IActionResult> Create(CreateDealerDto dto)
    {
        await _dealerService.CreateAsync(dto);
        return Ok(new { message = "Dealer created successfully" });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateDalerDto dto)
    {
        await _dealerService.UpdateAsync(id, dto);
        return Ok(new { message = "Dealer updated successfully" });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _dealerService.DeleteAsync(id);
        return Ok(new { message = "Dealer deleted successfully" });
    }
}