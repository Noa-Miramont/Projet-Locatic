using Locatic.Domain;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Locatic.Web.Models;

public sealed class VoitureFormViewModel
{
    public Voiture Voiture { get; set; } = new();

    [ValidateNever]
    public IEnumerable<SelectListItem> Modeles { get; set; } = [];
}

public sealed class ModeleFormViewModel
{
    public Modele Modele { get; set; } = new();

    [ValidateNever]
    public IEnumerable<SelectListItem> Marques { get; set; } = [];
}

public sealed class ReservationFormViewModel
{
    public Reservation Reservation { get; set; } = new();

    [ValidateNever]
    public IEnumerable<SelectListItem> Clients { get; set; } = [];

    [ValidateNever]
    public IEnumerable<SelectListItem> Voitures { get; set; } = [];
}
