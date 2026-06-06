using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class DealerRepository : IDealerRepository
{
    private readonly AppDbContext _context;

    public DealerRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Dealer>> GetAllAsync()
        => await _context.Dealers
            .Include(d => d.City)
            .ToListAsync();

    public async Task<Dealer?> GetByIdAsync(int id)
        => await _context.Dealers
            .Include(d => d.City)
            .FirstOrDefaultAsync(d => d.Id == id);

    public async Task AddAsync(Dealer dealer)
    {
        await _context.Dealers.AddAsync(dealer);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Dealer dealer)
    {
        _context.Dealers.Update(dealer);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Dealer dealer)
    {
        _context.Dealers.Remove(dealer);
        await _context.SaveChangesAsync();
    }
}