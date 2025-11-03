using System.ComponentModel.DataAnnotations;

namespace PinyaProject.Models.Enums;

public enum CarBody
{
    [Display(Name = "Kupé")]
    Coupe,
    
    [Display(Name = "Hatchback")]
    Hatchback,
    
    [Display(Name = "Sedan")]
    Sedan,
    
    [Display(Name = "SUV")]
    Suv
}