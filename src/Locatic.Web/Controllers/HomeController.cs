using System.Diagnostics;
using Locatic.Application;
using Locatic.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace Locatic.Web.Controllers;

public sealed class HomeController(ITableauDeBordService tableauDeBordService) : Controller
{
    public async Task<IActionResult> Index()
    {
        return View(await tableauDeBordService.CalculerAsync());
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
