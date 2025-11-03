using PinyaProject.Data;
using PinyaProject.Models;

namespace PinyaProject.Services.Interfaces;

public interface ICarService
{
    public Task<ServiceResult<Car>> GetByIdAsync(string id);
    public Task<ServiceResult<IEnumerable<Car>>> GetAllAsync();
    public Task<ServiceResult<IEnumerable<Car>>> GetAllFilteredAsync(CarFilter filter);
    public Task<ServiceResult<Car>> AddAsync(Car car);
    public Task<ServiceResult<Car>> UpdateAsync(Car car);
    public Task<ServiceResult<Car>> DeleteAsync(string id);
    
    
    public Task<ServiceResult<bool>> IsValidSpz(string spz);
}