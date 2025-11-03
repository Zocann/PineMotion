using PinyaProject.Helpers;
using PinyaProject.Models.Enums;

namespace PinyaProject.Data;

public class ServiceResult<T>
{
    public T? Data { get; init; }
    public ServiceResultError Error { get; init; }
    
    public bool IsSuccess { get; init; }
}