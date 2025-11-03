using System.ComponentModel.DataAnnotations;

namespace PinyaProject.Models.Enums;

public enum CarCondition
{
    [Display(Name = "Nové")]
    New,
    
    [Display(Name = "Zánovní")]
    WellPreserved,
    
    [Display(Name = "Ojeté")]
    Used,
    
    [Display(Name = "Poškozené")]
    Demaged,
    
    [Display(Name = "Havarované")]
    Crashed,
    
    [Display(Name = "Na náhradní díly")]
    SpareParts
}