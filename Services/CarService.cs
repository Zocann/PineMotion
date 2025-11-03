using PinyaProject.Data;
using PinyaProject.Helpers;
using PinyaProject.Models;
using PinyaProject.Models.Enums;
using PinyaProject.Models.Repositories.Interfaces;
using PinyaProject.Services.Interfaces;

namespace PinyaProject.Services;

public class CarService(ICarRepository repository) : ICarService
{
    public async Task<ServiceResult<Car>> GetByIdAsync(string id)
    {
        try
        {
            var car = await repository.GetByIdAsync(id);
            return car == null ? ServiceResultBuilder.BuildFailure<Car>(ServiceResultError.NotFound) 
                : ServiceResultBuilder.BuildSuccess(car);
        }
        catch (Exception e)
        {
            ExceptionService.LogException(e);
            return ServiceResultBuilder.BuildFailure<Car>(ServiceResultError.ServerError);
        }
    }

    public async Task<ServiceResult<IEnumerable<Car>>> GetAllAsync()
    {
        try
        {
            var cars = await repository.GetAllAsync();
            return ServiceResultBuilder.BuildSuccess(cars);
        }
        catch (Exception e)
        {
            ExceptionService.LogException(e);
            return ServiceResultBuilder.BuildFailure<IEnumerable<Car>>(ServiceResultError.ServerError);
        }
    }
    
    public async Task<ServiceResult<IEnumerable<Car>>> GetAllFilteredAsync(CarFilter filter)
    {
        try
        {
            var cars = (await repository.GetAllAsync()).ToList();
            var filteredCars = CarFilterService.Filter(cars, filter);
            return ServiceResultBuilder.BuildSuccess(filteredCars);
        }
        catch (Exception e)
        {
            ExceptionService.LogException(e);
            return ServiceResultBuilder.BuildFailure<IEnumerable<Car>>(ServiceResultError.ServerError);
        }
    }

    public async Task<ServiceResult<Car>> AddAsync(Car car)
    {
        try
        {
            var newCar = await repository.AddAsync(car);
            return newCar == null ? ServiceResultBuilder.BuildFailure<Car>(ServiceResultError.DuplicitId) 
                : ServiceResultBuilder.BuildSuccess(car);
        }
        catch (Exception e)
        {
            ExceptionService.LogException(e);
            return ServiceResultBuilder.BuildFailure<Car>(ServiceResultError.ServerError);
        }
    }

    public async Task<ServiceResult<Car>> UpdateAsync(Car car)
    {
        try
        {
            var oldCar = await repository.GetByIdAsync(car.Id);
            if (oldCar == null) return ServiceResultBuilder.BuildFailure<Car>(ServiceResultError.NotFound);
            
            await repository.UpdateAsync(car);
            return ServiceResultBuilder.BuildSuccess(car);
        }
        catch (Exception e)
        {
            ExceptionService.LogException(e);
            return ServiceResultBuilder.BuildFailure<Car>(ServiceResultError.ServerError);
        }
    }

    public async Task<ServiceResult<Car>> DeleteAsync(string id)
    {
        try
        {
            var oldCar = await repository.GetByIdAsync(id);
            if (oldCar == null) return ServiceResultBuilder.BuildFailure<Car>(ServiceResultError.NotFound);
            
            await repository.DeleteAsync(id);
            return ServiceResultBuilder.BuildSuccess<Car>();
        }
        catch (Exception e)
        {
            ExceptionService.LogException(e);
            return ServiceResultBuilder.BuildFailure<Car>(ServiceResultError.ServerError);
        }
    }

    public async Task<ServiceResult<bool>> IsValidSpz(string spz)
    {
        try
        {
            var cars = await repository.GetAllAsync();
            return ServiceResultBuilder.BuildSuccess(cars.All(c => c.Spz != spz));
        }
        catch (Exception e)
        {
            ExceptionService.LogException(e);
            return ServiceResultBuilder.BuildFailure<bool>(ServiceResultError.ServerError);
        }
    }
}