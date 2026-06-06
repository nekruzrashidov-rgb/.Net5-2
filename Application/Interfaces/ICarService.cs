using Application.DTOs.CarDto;
using Domain.Entities;

namespace Application.Interfaces;

public interface ICarService
{
    Task<List<DTOs.CarDto.GetCarDto>> GetAllAsync();
    Task<Car> GetByIdAsync(int id);
    Task<List<GetCarDto>> GetByDealerIdAsync(int dealerId);
    Task<List<GetCarDto>> GetByBrandIdAsync(int brandId);
    Task<bool> CreateAsync(CreateCarDto dto);
    Task<bool> UpdateAsync(int id, UpdateCarDto dto);
    Task<bool> DeleteAsync(int id);
}