using Locatic.Application;
using Locatic.Domain;
using Locatic.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Locatic.Web.Controllers;

public sealed class VoituresController(IVoitureService voitureService, ICatalogueService catalogueService) : Controller
{
    public async Task<IActionResult> Index()
    {
        return View(await voitureService.ListerAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var voiture = await voitureService.TrouverAsync(id);
        return voiture is null ? NotFound() : View(voiture);
    }

    public async Task<IActionResult> Creer()
    {
        return View(await ConstruireFormulaireAsync(new Voiture()));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Creer(VoitureFormViewModel form)
    {
        if (!ModelState.IsValid)
        {
            form.Modeles = await ChargerModelesAsync(form.Voiture.ModeleId);
            return View(form);
        }

        var resultat = await voitureService.CreerAsync(form.Voiture);
        if (!resultat.Reussite)
        {
            ModelState.AddModelError(string.Empty, resultat.Message ?? "La voiture n'a pas pu être créée.");
            form.Modeles = await ChargerModelesAsync(form.Voiture.ModeleId);
            return View(form);
        }

        TempData["Message"] = "Voiture ajoutée au parc.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Modifier(int id)
    {
        var voiture = await voitureService.TrouverAsync(id);
        return voiture is null ? NotFound() : View(await ConstruireFormulaireAsync(voiture));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Modifier(int id, VoitureFormViewModel form)
    {
        if (id != form.Voiture.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            form.Modeles = await ChargerModelesAsync(form.Voiture.ModeleId);
            return View(form);
        }

        var resultat = await voitureService.ModifierAsync(form.Voiture);
        if (!resultat.Reussite)
        {
            ModelState.AddModelError(string.Empty, resultat.Message ?? "La voiture n'a pas pu être modifiée.");
            form.Modeles = await ChargerModelesAsync(form.Voiture.ModeleId);
            return View(form);
        }

        TempData["Message"] = "Voiture mise à jour.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Supprimer(int id)
    {
        var voiture = await voitureService.TrouverAsync(id);
        return voiture is null ? NotFound() : View(voiture);
    }

    [HttpPost, ActionName("Supprimer")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmerSuppression(int id)
    {
        var resultat = await voitureService.SupprimerAsync(id);
        if (!resultat.Reussite)
        {
            TempData["Erreur"] = resultat.Message;
            return RedirectToAction(nameof(Details), new { id });
        }

        TempData["Message"] = "Voiture supprimée.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<VoitureFormViewModel> ConstruireFormulaireAsync(Voiture voiture)
    {
        return new VoitureFormViewModel
        {
            Voiture = voiture,
            Modeles = await ChargerModelesAsync(voiture.ModeleId)
        };
    }

    private async Task<IEnumerable<SelectListItem>> ChargerModelesAsync(int modeleSelectionneId = 0)
    {
        var modeles = await catalogueService.ListerModelesAsync();
        return modeles.Select(m => new SelectListItem(
            $"{m.Marque?.Nom} {m.Nom}",
            m.Id.ToString(),
            m.Id == modeleSelectionneId));
    }
}
