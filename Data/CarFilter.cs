using PinyaProject.Models.Enums;

namespace PinyaProject.Data;

public class CarFilter
{
    public int? YearOfManufacture { get; set; }
    public int? TachometerStatus { get; set; }
    public CarFuel? Fuel { get; set; }
    public CarBody? Body { get; set; }
    public CarCondition? Condition { get; set; }
}