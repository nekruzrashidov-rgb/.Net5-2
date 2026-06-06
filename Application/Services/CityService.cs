using Application.DTOs.CityDto;
using Application.Interfaces;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class CityService(ICityRepository cityRepository, ILogger<CityService> logger) : ICityService
{
    public async Task<List<GetCityDto>> GetAllAsync()
    {
        var cities = await cityRepository.GetAllAsync();
        return await cities.Select(c => new GetCityDto()
        {
            Id = c.Id,
            Name = c.Name,
            Country = c.Country,
            Region = c.Region
        }).ToListAsync();
    }

    public async Task<GetCityDto?> GetByIdAsync(int id)
    {
        var city = await cityRepository.GetByIdAsync(id);
        if (city == null)
        {
            return null;
        }

        return new GetCityDto()
        {
            Id = city.Id,
            Name = city.Name,
            Country = city.Country,
            Region = city.Region
        };
    }

    public async Task<bool> CreateAsync(CreateCityDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            logger.LogError("City name is required");
            return false;
        }

        if (string.IsNullOrWhiteSpace(dto.Region))
        {
            logger.LogError("City region is required");
            return false;
        }

        if (string.IsNullOrWhiteSpace(dto.Country))
        {
            logger.LogError("City country is required");
            return false;
        }

        var city = new City()
        {
            Name = dto.Name,
            Country = dto.Country,
            Region = dto.Region
        };
        
        await cityRepository.AddAsync(city);
        return true;
    }

    public async Task<bool> UpdateAsync(int id, UpdateCityDto dto)
    {
        var cities = await cityRepository.GetByIdAsync(id);
        if (cities == null)
        {
            logger.LogError("City id is required");
            return false;
        }
        cities.Name = dto.Name;
        cities.Region = dto.Region;
        cities.Country = dto.Country;
        
        await cityRepository.UpdateAsync(cities);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existingCity = await cityRepository.GetByIdAsync(id);

        if (existingCity == null)
        {
            logger.LogError("City id is required");
            return false;
        }
        await cityRepository.DeleteAsync(existingCity);
        return true;
    }
}