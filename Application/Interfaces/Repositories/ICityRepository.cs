using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface ICityRepository
{
    Task<IQueryable<City>> GetAllAsync();
    Task<City?> GetByIdAsync(int id);
    Task AddAsync(City city);
    Task UpdateAsync(City city);
    Task DeleteAsync(City city);
    
}