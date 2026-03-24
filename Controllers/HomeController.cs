using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using KCDemo.Models;

namespace KCDemo.Controllers;

public class HomeController : Controller
{
    private static readonly List<Game> Games = new()
    {
        new Game { Id = 1, Title = "Cyberpunk 2077", Genre = "RPG", Price = 59.99m },
        new Game { Id = 2, Title = "Elden Ring", Genre = "Action", Price = 49.99m },
        new Game { Id = 3, Title = "Hollow Knight", Genre = "Metroidvania", Price = 14.99m },
        new Game { Id = 4, Title = "Hades", Genre = "Roguelike", Price = 24.99m },
    };
    
    public IActionResult Index() => View(Games);
    
    [Authorize]
    public IActionResult Library() => View(Games.Take(2).ToList());
    
    [Authorize]
    public IActionResult Profile() => View();

    public IActionResult Logout() => SignOut("Cookies", "OpenIdConnect");
}