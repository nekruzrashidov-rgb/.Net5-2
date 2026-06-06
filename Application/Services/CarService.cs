using Application.DTOs.CarDto;
using Application.Interfaces;
using Application.Interfaces.Repositories;
namespace Application.Services;
using Microsoft.EntityFrameworkCore;
using Domain.Entities;

public class CarService(ICarRepository carRepository) : ICarService
{
    public async Task<List<DTOs.CarDto.GetCarDto>> GetAllAsync()
    {
        var cars = await carRepository.GetAllAsync();

        return await cars.Select(c => new GetCarDto()
        {
            Id = c.Id,
            Color = c.Color,
            Description = c.Description,
            BrandId =  c.BrandId,
            DealerId = c.DealerId,
            ImageUrl = c.ImageUrl,
            FuelType = c.FuelType,
            Model = c.Model,
            IsAvailable = c.IsAvailable,
            Mileage = c.Mileage,
            Price = c.Price,
            Transmission = c.Transmission,
            Year = c.Year
        }).ToListAsync();
    }

    public async Task<Car> GetByIdAsync(int id)
    {
        try
        {
            var car = await carRepository.GetByIdAsync(id);

            return new Car()
            {
                Id = car.Id,
                Color = car.Color,
                FuelType = car.FuelType,
                BrandId =  car.BrandId,
                DealerId = car.DealerId,
                Model = car.Model,
                IsAvailable = car.IsAvailable,
                Mileage = car.Mileage,
                Price = car.Price,
                Transmission = car.Transmission,
                Year = car.Year
            };
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<List<GetCarDto>> GetByDealerIdAsync(int dealerId)
    {
        throw new NotImplementedException();
    }
    
    public Task<List<GetCarDto>> GetByBrandIdAsync(int brandId)
    {
        throw new NotImplementedException();
    }

    public async Task<bool> CreateAsync(CreateCarDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Color))
            throw new ArgumentNullException(nameof(dto.Color));

        if (string.IsNullOrWhiteSpace(dto.Description))
            throw new ArgumentNullException(nameof(dto.Description));

        if (string.IsNullOrWhiteSpace(dto.ImageUrl))
            throw new ArgumentNullException(nameof(dto.ImageUrl));

        if (string.IsNullOrWhiteSpace(dto.FuelType))
            throw new ArgumentNullException(nameof(dto.FuelType));

        if (string.IsNullOrWhiteSpace(dto.Model))
            throw new ArgumentNullException(nameof(dto.Model));

        if (string.IsNullOrWhiteSpace(dto.Transmission))
            throw new ArgumentNullException(nameof(dto.Transmission));

        if (dto.Year < 2010)
            throw new ArgumentOutOfRangeException(nameof(dto.Year));

        if (dto.Price < 0)
            throw new ArgumentOutOfRangeException(nameof(dto.Price));

        if (dto.Mileage < 0)
            throw new ArgumentOutOfRangeException(nameof(dto.Mileage));

        var car = new Car
        {
            Model = dto.Model,
            Color = dto.Color,
            Description = dto.Description,
            ImageUrl = dto.ImageUrl,
            FuelType = dto.FuelType,
            Transmission = dto.Transmission,
            Year = dto.Year,
            Price = dto.Price,
            Mileage = dto.Mileage,
            IsAvailable = dto.IsAvailable
        };

         await carRepository.AddAsync(car);
         return true;
    }

    public async Task<bool> UpdateAsync(int id, UpdateCarDto dto)
    {
        var existingCar = await carRepository.GetByIdAsync(id);
        if (existingCar == null)
        {
            throw new KeyNotFoundException($"Car with id {id} not found.");
        }
        existingCar.Color = dto.Color;
        existingCar.Description = dto.Description;
        existingCar.ImageUrl = dto.ImageUrl;
        existingCar.FuelType = dto.FuelType;
        existingCar.Model = dto.Model;
        existingCar.IsAvailable = dto.IsAvailable;
        existingCar.Mileage = dto.Mileage;
        existingCar.Price = dto.Price;
        existingCar.Transmission = dto.Transmission;
        existingCar.Year = dto.Year;
        existingCar.Price = dto.Price;
        existingCar.Mileage = dto.Mileage;
        existingCar.IsAvailable = dto.IsAvailable;
        
        await carRepository.UpdateAsync(existingCar);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existingCar = await carRepository.GetByIdAsync(id);

        if (existingCar == null)
        {
            throw new KeyNotFoundException($"Car with id {id} not found.");
        }
        
        await carRepository.DeleteAsync(existingCar);
        return true;
    }
}