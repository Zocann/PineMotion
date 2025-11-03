using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using PinyaProject.Models.Enums;

namespace PinyaProject.Models;

public class Car
{
    [HiddenInput]
    [Key]
    public required string Id { get; set; }
    public required string Spz { get; set; }
    public required string Brand { get; set; }
    public required string Model { get; set; }
    public required int Price { get; set; }
    public required string Manufacturer { get; set; }
    public required int YearOfManufacture { get; set; }
    public required int TachometerStatus { get; set; }
    public required CarFuel Fuel { get; set; }
    public required CarBody Body { get; set; }
    public required CarCondition Condition { get; set; }
    public DateTime DateOfStorage { get; set; }
    [MaxLength(200)]
    public string? Comment { get; set; }
}