using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PinyaProject.Data;
using PinyaProject.Models.Repositories.Interfaces;

namespace PinyaProject.Models.Repositories;

public class CarEfRepository(PrimaryDbContext context, IMapper mapper) : ICarRepository
{
    public async Task<IEnumerable<Car>> GetAllAsync()
    {
        return await context.Cars.ToListAsync();
    }
    
    public async Task<Car?> GetByIdAsync(string id)
    {
        var cars = await GetAllAsync();
        return cars.FirstOrDefault(c => c.Id == id);
    }

    public async Task<Car?> AddAsync(Car car)
    {
        var existingCar = await GetByIdAsync(car.Id);
        if (existingCar != null) return null;
        
        car.Id = Guid.NewGuid().ToString();
        car.Spz = car.Spz.ToUpper();
        
        await context.Cars.AddAsync(car);
        await context.SaveChangesAsync();

        return car;
    }

    public async Task<Car?> UpdateAsync(Car car)
    {
        var oldCar = await GetByIdAsync(car.Id);

        if (oldCar == null) return null;

        mapper.Map(car, oldCar);
        await context.SaveChangesAsync();
        return car;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var oldCar = await GetByIdAsync(id);
        if (oldCar == null) return false;
        
        context.Cars.Remove(oldCar);
        await context.SaveChangesAsync();
        return true;

    }
}