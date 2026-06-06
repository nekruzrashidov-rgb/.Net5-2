using Application.DTOs.BrandDto;
using Application.DTOs.CarDto;

namespace Application.Interfaces;

public interface IBrandService
{
    Task<List<GetBrandDto>> GetAllAsync();
    Task<GetBrandDto> GetByIdAsync(int id);
    Task<bool> CreteAsync(CreateBrandDto dto);
    Task<bool> UpdateAsync(int id, UpdateBrandDto dto);
    Task<bool> DeleteAsync(int id);
}