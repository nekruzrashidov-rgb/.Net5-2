using Application.DTOs.BrandDto;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IBrandRepository
{
    Task<IQueryable<Brand>> GetAllAsync();
    Task<Brand?> GetByIdAsync(int id);
    Task CreateAsync(Brand brand);
    Task UpdateAsync(Brand brand);
    Task DeleteAsync(Brand brand);
}