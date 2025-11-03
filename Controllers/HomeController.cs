using Microsoft.AspNetCore.Mvc;
using PinyaProject.Models.Enums;

namespace PinyaProject.Controllers;

public class HomeController : Controller
{
    [HttpGet("")]
    public IActionResult Index()
    {
        return View();
    }
    
    [HttpGet("[action]")]
    public IActionResult Error(ServiceResultError error)
    {
        return View(error);
    }
}