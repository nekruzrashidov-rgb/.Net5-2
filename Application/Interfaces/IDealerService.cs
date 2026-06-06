using Application.DTOs.DealerDto;

namespace Application.Interfaces.IDealerService;

public interface IDealerService
{
    Task<List<GetDealerDto>> GetAllAsync();
    Task<GetDealerDto?> GetByIdAsync(int id);
    Task<bool> CreateAsync(CreateDealerDto dto);
    Task<bool> UpdateAsync(int id, UpdateDealerDto dto);
    Task<bool> DeleteAsync(int id);
}