using Application.DTOs.DealerDtos;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IDealerRepository
{
    Task<IEnumerable<Dealer>> GetAllAsync();
    Task<Dealer?> GetByIdAsync(int id);
    Task AddAsync(Dealer car);
    Task UpdateAsync(Dealer car);
    Task DeleteAsync(Dealer car);
}