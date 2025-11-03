using PinyaProject.Data;
using PinyaProject.Models;
using PinyaProject.Models.Enums;

namespace PinyaProject.Services;

public static class CarFilterService
{
    public static IEnumerable<Car> Filter(IEnumerable<Car> cars, CarFilter filter)
    {
        List<Car> result = [];
        
        var query = cars.AsQueryable()
            .FilterByYear(filter.YearOfManufacture)
            .FilterByTachometer(filter.TachometerStatus)
            .FilterByFuel(filter.Fuel)
            .FilterByBody(filter.Body)
            .FilterByCondition(filter.Condition);

        result.AddRange(query);
        
        return result;
    }

    private static IQueryable<Car> FilterByYear(this IQueryable<Car> query, int? year)
        => year == null ? query : query.Where(c => c.YearOfManufacture >= year);

    private static IQueryable<Car> FilterByTachometer(this IQueryable<Car> query, int? tachometer)
        => tachometer == null ? query : query.Where(c => c.TachometerStatus <= tachometer);

    private static IQueryable<Car> FilterByFuel(this IQueryable<Car> query, CarFuel? fuel)
        => fuel == null ? query : query.Where(c => c.Fuel == fuel);

    private static IQueryable<Car> FilterByBody(this IQueryable<Car> query, CarBody? body)
        => body == null ? query : query.Where(c => c.Body == body);

    private static IQueryable<Car> FilterByCondition(this IQueryable<Car> query, CarCondition? condition)
        => condition == null ? query : query.Where(c => c.Condition == condition);
}