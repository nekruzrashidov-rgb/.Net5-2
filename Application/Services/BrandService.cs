using Application.DTOs.BrandDto;
using Application.Interfaces;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class BrandService(IBrandRepository brandRepository, ILogger<BrandService> logger) : IBrandService
{
    public async Task<List<GetBrandDto>> GetAllAsync()
    {
        var brands = await brandRepository.GetAllAsync();
        
        return await brands.Select(b => new GetBrandDto()
        {
            Id           =  b.Id,
            Name       =  b.Name,
            Country   =  b.Country,
            LogoUrl     =  b.LogoUrl,
            
        }).ToListAsync();
    }

    public async Task<GetBrandDto> GetByIdAsync(int id)
    {
        var brand = await brandRepository.GetByIdAsync(id);
        if (brand == null)
        {
            return null!;
        }

        return new GetBrandDto()
        {
            Id = brand.Id,
            Country = brand.Country,
            LogoUrl = brand.LogoUrl,
            Description = brand.Description,
            Name = brand.Name
        };
    }

    public async Task<bool> CreteAsync(CreateBrandDto dto)
    {
        if (string.IsNullOrEmpty(dto.Name))
        {
            logger.LogError("Name is required");
            return false;
        }

        if (string.IsNullOrEmpty(dto.LogoUrl))
        {
            logger.LogError("LogoUrl is required");
            return false;
        }
        if (string.IsNullOrEmpty(dto.Country))
        {
            logger.LogError("Country is required");
        }
        if (string.IsNullOrEmpty(dto.Description))
        {
            logger.LogError("Description is required");
        }

        var result = new Brand()
        {
            Country = dto.Country,
            LogoUrl = dto.LogoUrl,
            Description = dto.Description,
            Name = dto.Name
        };
        
        await brandRepository.CreateAsync(result);
        return true;
    }

    public async Task<bool> UpdateAsync(int id, UpdateBrandDto dto)
    {
        var existingBrand = await brandRepository.GetByIdAsync(id);
        if (existingBrand == null)
        {
            logger.LogError("Brand does not exist");
            return false;
        }
        
        if (string.IsNullOrEmpty(dto.Name))
        {
            logger.LogError("Name is required");
            return false;
        }

        if (string.IsNullOrEmpty(dto.LogoUrl))
        {
            logger.LogError("LogoUrl is required");
            return false;
        }
        if (string.IsNullOrEmpty(dto.Country))
        {
            logger.LogError("Country is required");
        }
        if (string.IsNullOrEmpty(dto.Description))
        {
            logger.LogError("Description is required");
        }
        existingBrand.Name = dto.Name;
        existingBrand.LogoUrl = dto.LogoUrl;
        existingBrand.Description = dto.Description;
        existingBrand.Country = dto.Country;
        await brandRepository.UpdateAsync(existingBrand);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existingBrand = await brandRepository.GetByIdAsync(id);
        if (existingBrand == null)
        {
            throw new KeyNotFoundException($"Brand with id {id} not found.");
        }
        await brandRepository.DeleteAsync(existingBrand);
        return true;
    }
}