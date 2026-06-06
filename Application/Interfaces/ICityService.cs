using Application.DTOs.CityDto;

namespace Application.Interfaces;

public interface ICityService
{
    Task<List<GetCityDto>> GetAllAsync();
    Task<GetCityDto?> GetByIdAsync(int id);
    Task<bool> CreateAsync(CreateCityDto dto);
    Task<bool> UpdateAsync(int id, UpdateCityDto dto);
    Task<bool> DeleteAsync(int id);
}