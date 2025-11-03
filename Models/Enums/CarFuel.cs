using System.ComponentModel.DataAnnotations;

namespace PinyaProject.Models.Enums;

public enum CarFuel
{
    [Display(Name = "Nafta")]
    Diesel,
    
    [Display(Name = "Benzín")]
    Gasoline,
    
    [Display(Name = "LPG")]
    Lpg,
    
    [Display(Name = "CNG")]
    Cng,
    
    [Display(Name = "Elektřina")]
    Electricity,
    
    [Display(Name = "Vodík")]
    Hydrogen
}