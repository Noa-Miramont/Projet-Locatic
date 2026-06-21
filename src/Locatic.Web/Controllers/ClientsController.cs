using Locatic.Application;
using Locatic.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Locatic.Web.Controllers;

public sealed class ClientsController(IClientService clientService) : Controller
{
    public async Task<IActionResult> Index()
    {
        return View(await clientService.ListerAsync());
    }

    public IActionResult Creer()
    {
        return View(new Client());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Creer(Client client)
    {
        if (!ModelState.IsValid)
        {
            return View(client);
        }

        var resultat = await clientService.CreerAsync(client);
        if (!resultat.Reussite)
        {
            ModelState.AddModelError(string.Empty, resultat.Message ?? "Le client n'a pas pu être créé.");
            return View(client);
        }

        TempData["Message"] = "Client ajouté.";
        return RedirectToAction(nameof(Index));
    }
}
