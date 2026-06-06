using Application.Interfaces.Repositories;
using Domain.Entities;

namespace Infrastructure.Percistense.Repositories;

public class DealerRepository(AppDbContext context) : IDealerRepository
{
    public async Task<IQueryable<Dealer>> GetAllAsync()
    {
        return context.Dealers.AsQueryable();
    }

    public async Task<Dealer?> GetByIdAsync(int id)
    {
        return await context.Dealers.FindAsync(id);
    }

    public Task AddAsync(Dealer dealer)
    {
        context.Dealers.Add(dealer);
        return context.SaveChangesAsync();
    }

    public Task UpdateAsync(Dealer dealer)
    {
        context.Dealers.Update(dealer);
        return context.SaveChangesAsync();
    }

    public Task DeleteAsync(Dealer dealer)
    {
        context.Dealers.Remove(dealer);
        return context.SaveChangesAsync();
    }
}