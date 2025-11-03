using Microsoft.AspNetCore.Mvc;
using PinyaProject.Data;
using PinyaProject.Models;
using PinyaProject.Services;
using PinyaProject.Services.Interfaces;

namespace PinyaProject.Controllers;

[Route("[controller]/[action]")]
public class CarController(ICarService carService) : Controller
{
    //View actions
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var result = await carService.GetAllAsync();
        return result.IsSuccess ? View(result.Data) : View("Error", result.Error);
    }
    
    [HttpGet]
    public async Task<IActionResult> DetailsAsync(string id)
    {
        var result = await carService.GetByIdAsync(id);
        return result.IsSuccess ? View(result.Data) : View("Error", result.Error);
    }
    
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }
    
    [HttpGet]
    public async Task<IActionResult> UpdateAsync(Car car)
    {
        HandleModelState();
        
        var result = await carService.GetByIdAsync(car.Id);
        return result.IsSuccess ? View(result.Data) : View("Error", result.Error);
    }

    [HttpPost]
    public async Task<IActionResult> FilterIndexAsync(CarFilter filter)
    {
        var result = await carService.GetAllFilteredAsync(filter);
        return result.IsSuccess ? View("Index", result.Data) : View("Error", result.Error);
    }
    
    
    //API actions
    [HttpPost]
    public async Task<IActionResult> PostAsync(Car car)
    {
        HandleModelState();
        var result = await carService.AddAsync(car);
        if (!result.IsSuccess) return View("Error", result.Error);
        
        Response.StatusCode = 201;
        return RedirectToAction("Details", new { id = car.Id });
    }

    [HttpPost]
    public async Task<IActionResult> PutAsync(Car car)
    {
        HandleModelState();
        var result = await carService.UpdateAsync(car);
        if (!result.IsSuccess) return View("Error", result.Error);
        
        Response.StatusCode = 204;
        return RedirectToAction("Details", new { id = car.Id });
    }
    
    [HttpGet]
    public async Task<IActionResult> DeleteAsync(string id)
    {
        var result = await carService.DeleteAsync(id);
        if (!result.IsSuccess) return View("Error", result.Error);
        
        Response.StatusCode = 204;
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<bool> ValidateSpzAsync(string spz)
    {
        var result = await carService.IsValidSpz(spz);
        return result.IsSuccess && result.Data;
    }

    private void HandleModelState()
    {
        if (!ModelState.IsValid)
        {
            View("Error");
        }
    }
}