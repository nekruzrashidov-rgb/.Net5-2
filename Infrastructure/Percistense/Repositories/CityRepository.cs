using Application.Interfaces.Repositories;
using Domain.Entities;

namespace Infrastructure.Percistense.Repositories;

public class CityRepository(AppDbContext context) : ICityRepository
{
    public async Task<IQueryable<City>> GetAllAsync()
    {
        return context.Cities.AsQueryable();
    }

    public async Task<City?> GetByIdAsync(int id)
    {
        return await  context.Cities.FindAsync(id);
    }

    public async Task AddAsync(City city)
    {
        context.Cities.Add(city);
        await context.SaveChangesAsync();
    }

    public Task UpdateAsync(City city)
    {
        context.Cities.Update(city);
        return context.SaveChangesAsync();
    }

    public Task DeleteAsync(City city)
    {
        context.Cities.Remove(city);
        return context.SaveChangesAsync();
    }
}