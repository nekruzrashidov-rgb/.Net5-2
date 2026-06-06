using Application.DTOs.DealerDto;
using Application.Interfaces.IDealerService;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class DealerService(IDealerRepository dealerRepository, ILogger<DealerService>  logger) : IDealerService
{
    public async Task<List<GetDealerDto>> GetAllAsync()
    {
        var dealer = await  dealerRepository.GetAllAsync();
        return await dealer.Select(d => new GetDealerDto()
        {
            Id = d.Id,
            Name = d.Name,
            Address = d.Address,
            Email =  d.Email,
            Phone = d.Phone,
            Rating =  d.Rating
        }).ToListAsync();
    }

    public async Task<GetDealerDto?> GetByIdAsync(int id)
    {
        var dealer = await dealerRepository.GetByIdAsync(id);

        if (dealer == null)
        {
            logger.LogError($"Dealer with id {id} not found");
            return null;
        }

        return new GetDealerDto()
        {
            Id = dealer.Id,
            Name = dealer.Name,
            Address = dealer.Address,
            Email = dealer.Email,
            Phone = dealer.Phone,
            Rating = dealer.Rating
        };
    }

    public async Task<bool> CreateAsync(CreateDealerDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            logger.LogError($"Dealer with name {dto.Name} not found");
            return false;
        }

        if (string.IsNullOrWhiteSpace(dto.Address))
        {
            logger.LogError($"Dealer address {dto.Address} not found");
            return false;
        }

        if (string.IsNullOrWhiteSpace(dto.Email))
        {
            logger.LogError($"Dealer email {dto.Email} not found");
            return false;
        }

        if (string.IsNullOrWhiteSpace(dto.Phone))
        {
            logger.LogError($"Dealer phone number {dto.Phone} not found");
            return false;
        }

        var dealer = new Dealer()
        {
            Name = dto.Name,
            Address = dto.Address,
            Email = dto.Email,
            Phone = dto.Phone,
            Rating = dto.Rating
        };
        
        await  dealerRepository.AddAsync(dealer);
        return true;
    }

    public async Task<bool> UpdateAsync(int id, UpdateDealerDto dto)
    {
        var existingDealer = await dealerRepository.GetByIdAsync(id);
        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            logger.LogError($"Dealer with name {dto.Name} not found");
            return false;
        }

        if (string.IsNullOrWhiteSpace(dto.Address))
        {
            logger.LogError($"Dealer address {dto.Address} not found");
            return false;
        }

        if (string.IsNullOrWhiteSpace(dto.Email))
        {
            logger.LogError($"Dealer email {dto.Email} not found");
            return false;
        }

        if (string.IsNullOrWhiteSpace(dto.Phone))
        {
            logger.LogError($"Dealer phone number {dto.Phone} not found");
            return false;
        }
        
        existingDealer!.Name = dto.Name;
        existingDealer.Address = dto.Address;
        existingDealer.Email = dto.Email;
        existingDealer.Phone = dto.Phone;
        existingDealer.Rating = dto.Rating;
        
        await dealerRepository.UpdateAsync(existingDealer);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existingDealer = await dealerRepository.GetByIdAsync(id);

        if (existingDealer == null)
        {
            logger.LogError("Dealer not found");
        }
        
        await dealerRepository.DeleteAsync(existingDealer!);
        return true;
    }
}