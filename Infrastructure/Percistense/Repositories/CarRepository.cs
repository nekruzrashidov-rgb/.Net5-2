using Application.Interfaces.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Percistense.Repositories;

public class CarRepository(AppDbContext context) : ICarRepository
{
    public async Task<IQueryable<Car>> GetAllAsync()
    {
        return context.Cars.AsQueryable();
    }

    public async Task<Car?> GetByIdAsync(int id)
    {
        return await context.Cars.FindAsync(id);
    }

    public async Task AddAsync(Car car)
    {
        context.Cars.Add(car);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Car car)
    {
        context.Cars.Update(car);
        await context.SaveChangesAsync();
    }

    public Task DeleteAsync(Car car)
    {
        context.Cars.Remove(car);
        return context.SaveChangesAsync();
    }
    
    public async Task<Car?> GetByDealerIdAsync(int dealerId)
    {
        return await context.Cars
            .Include(x => x.Brand)
            .Include(x => x.Dealer)
            .Where(x => x.DealerId == dealerId)
            .FirstOrDefaultAsync(d => d.DealerId == dealerId);
    }

    public async Task<Car?> GetByBrandIdAsync(int brandId)
    {
        return await context.Cars
            .Include(c => c.Brand)
            .Include(c => c.Dealer)
            .FirstOrDefaultAsync(c => c.BrandId == brandId);
    }
}