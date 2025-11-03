using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace PinyaProject.Helpers;

public static class EnumUtility
{
    public static IEnumerable<T> GetValues<T>() {
        return Enum.GetValues(typeof(T)).Cast<T>();
    }
    

    public static string GetDisplayNameOrEnumName(Enum enumValue)
    {
        var attribute = GetAttribute<DisplayAttribute>(enumValue);
        return string.IsNullOrEmpty(attribute?.Name) ? enumValue.ToString() : attribute.Name;
    }
    
    
    private static T? GetAttribute<T>(this Enum enumValue) 
        where T : Attribute
    {
        return enumValue.GetType()
            .GetMember(enumValue.ToString())
            .First()
            .GetCustomAttribute<T>();
    }
}