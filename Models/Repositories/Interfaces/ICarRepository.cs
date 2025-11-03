namespace PinyaProject.Models.Repositories.Interfaces;

public interface ICarRepository
{
    public Task<Car?> GetByIdAsync(string id);
    public Task<IEnumerable<Car>> GetAllAsync();
    public Task<Car?> AddAsync(Car car);
    public Task<Car?> UpdateAsync(Car car);
    public Task<bool> DeleteAsync(string id);
}