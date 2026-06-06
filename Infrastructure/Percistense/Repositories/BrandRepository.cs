using Application.Interfaces.Repositories;
using Domain.Entities;

namespace Infrastructure.Percistense.Repositories;

public class BrandRepository(AppDbContext context) : IBrandRepository
{
    public async Task<IQueryable<Brand>> GetAllAsync()
    {
        return context.Brands.AsQueryable();
    }

    public async Task<Brand?> GetByIdAsync(int id)
    {
        return await context.Brands.FindAsync(id);
    }

    public async Task CreateAsync(Brand brand)
    {
        context.Brands.Add(brand);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Brand brand)
    {
        context.Brands.Update(brand);
        await context.SaveChangesAsync();
    }

    public Task DeleteAsync(Brand brand)
    {
        context.Brands.Remove(brand);
        return context.SaveChangesAsync();
    }
}