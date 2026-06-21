using Locatic.Application;
using Locatic.Domain;
using Locatic.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Locatic.Web.Controllers;

public sealed class CatalogueController(ICatalogueService catalogueService) : Controller
{
    public async Task<IActionResult> Index()
    {
        ViewBag.Modeles = await catalogueService.ListerModelesAsync();
        return View(await catalogueService.ListerMarquesAsync());
    }

    public IActionResult CreerMarque()
    {
        return View(new Marque());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreerMarque(Marque marque)
    {
        if (!ModelState.IsValid)
        {
            return View(marque);
        }

        var resultat = await catalogueService.AjouterMarqueAsync(marque);
        if (!resultat.Reussite)
        {
            ModelState.AddModelError(string.Empty, resultat.Message ?? "La marque n'a pas pu être créée.");
            return View(marque);
        }

        TempData["Message"] = "Marque ajoutée.";

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> CreerModele()
    {
        return View(await CreerModeleFormAsync(new Modele()));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreerModele(ModeleFormViewModel form)
    {
        if (!ModelState.IsValid)
        {
            form.Marques = await ChargerMarquesAsync(form.Modele.MarqueId);
            return View(form);
        }

        var resultat = await catalogueService.AjouterModeleAsync(form.Modele);
        if (!resultat.Reussite)
        {
            ModelState.AddModelError(string.Empty, resultat.Message ?? "Le modèle n'a pas pu être créé.");
            form.Marques = await ChargerMarquesAsync(form.Modele.MarqueId);
            return View(form);
        }

        TempData["Message"] = "Modèle ajouté.";

        return RedirectToAction(nameof(Index));
    }

    private async Task<ModeleFormViewModel> CreerModeleFormAsync(Modele modele)
    {
        return new ModeleFormViewModel
        {
            Modele = modele,
            Marques = await ChargerMarquesAsync(modele.MarqueId)
        };
    }

    private async Task<IEnumerable<SelectListItem>> ChargerMarquesAsync(int marqueSelectionneeId = 0)
    {
        var marques = await catalogueService.ListerMarquesAsync();
        return marques.Select(m => new SelectListItem(
            m.Nom,
            m.Id.ToString(),
            m.Id == marqueSelectionneeId));
    }
}
