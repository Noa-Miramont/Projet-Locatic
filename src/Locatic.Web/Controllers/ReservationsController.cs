using Locatic.Application;
using Locatic.Domain;
using Locatic.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Locatic.Web.Controllers;

public sealed class ReservationsController(
    IReservationService reservationService,
    IClientService clientService,
    IVoitureService voitureService) : Controller
{
    public async Task<IActionResult> Index()
    {
        return View(await reservationService.ListerAsync());
    }

    public async Task<IActionResult> Creer()
    {
        return View(await ConstruireFormulaireAsync(new Reservation()));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Creer(ReservationFormViewModel form)
    {
        if (!ModelState.IsValid)
        {
            await CompleterListesAsync(form);
            return View(form);
        }

        var resultat = await reservationService.CreerAsync(form.Reservation);
        if (!resultat.Reussite)
        {
            ModelState.AddModelError(string.Empty, resultat.Message ?? "La réservation n'a pas pu être créée.");
            await CompleterListesAsync(form);
            return View(form);
        }

        TempData["Message"] = "Réservation enregistrée.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<ReservationFormViewModel> ConstruireFormulaireAsync(Reservation reservation)
    {
        var form = new ReservationFormViewModel { Reservation = reservation };
        await CompleterListesAsync(form);

        return form;
    }

    private async Task CompleterListesAsync(ReservationFormViewModel form)
    {
        var clients = await clientService.ListerAsync();
        var voitures = await voitureService.ListerAsync();

        form.Clients = clients.Select(c => new SelectListItem(
            $"{c.Prenom} {c.Nom} - {c.Email}",
            c.Id.ToString(),
            c.Id == form.Reservation.ClientId));

        form.Voitures = voitures.Select(v => new SelectListItem(
            $"{v.Immatriculation} - {v.Modele?.Marque?.Nom} {v.Modele?.Nom} ({v.TarifJournalier:C0}/jour)",
            v.Id.ToString(),
            v.Id == form.Reservation.VoitureId));
    }
}
