using System.ComponentModel.DataAnnotations;

namespace Locatic.Domain;

public sealed class Marque
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom de la marque est obligatoire.")]
    [StringLength(90, ErrorMessage = "Le nom ne peut pas dépasser 90 caractères.")]
    public string Nom { get; set; } = string.Empty;

    [Display(Name = "Pays d'origine")]
    [StringLength(90, ErrorMessage = "Le pays ne peut pas dépasser 90 caractères.")]
    public string? PaysOrigine { get; set; }

    public ICollection<Modele> Modeles { get; set; } = [];
}

public sealed class Modele
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom du modèle est obligatoire.")]
    [StringLength(90, ErrorMessage = "Le nom ne peut pas dépasser 90 caractères.")]
    public string Nom { get; set; } = string.Empty;

    [Display(Name = "Marque")]
    [Range(1, int.MaxValue, ErrorMessage = "Sélectionne une marque.")]
    public int MarqueId { get; set; }

    public Marque? Marque { get; set; }
    public ICollection<Voiture> Voitures { get; set; } = [];
}

public enum TypeCarburant
{
    Essence = 1,
    Diesel = 2,
    Hybride = 3,
    Electrique = 4
}

public sealed class Voiture
{
    public int Id { get; set; }

    [Required(ErrorMessage = "L'immatriculation est obligatoire.")]
    [StringLength(12, MinimumLength = 7, ErrorMessage = "L'immatriculation doit contenir entre 7 et 12 caractères.")]
    [Display(Name = "Immatriculation")]
    public string Immatriculation { get; set; } = string.Empty;

    [Display(Name = "Année")]
    [Range(1990, 2100, ErrorMessage = "L'année doit être comprise entre 1990 et 2100.")]
    public int Annee { get; set; } = DateTime.Today.Year;

    [Display(Name = "Tarif journalier")]
    [Range(typeof(decimal), "1", "2000", ErrorMessage = "Le tarif journalier doit être positif.")]
    public decimal TarifJournalier { get; set; }

    [Display(Name = "Nombre de places")]
    [Range(1, 9, ErrorMessage = "Une voiture doit proposer entre 1 et 9 places.")]
    public int NombrePlaces { get; set; } = 5;

    [Display(Name = "Carburant")]
    public TypeCarburant Carburant { get; set; } = TypeCarburant.Essence;

    [Display(Name = "Modèle")]
    [Range(1, int.MaxValue, ErrorMessage = "Sélectionne un modèle.")]
    public int ModeleId { get; set; }

    public Modele? Modele { get; set; }
    public ICollection<Reservation> Reservations { get; set; } = [];
}

public sealed class Client
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le prénom est obligatoire.")]
    [StringLength(80, ErrorMessage = "Le prénom ne peut pas dépasser 80 caractères.")]
    [Display(Name = "Prénom")]
    public string Prenom { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le nom est obligatoire.")]
    [StringLength(80, ErrorMessage = "Le nom ne peut pas dépasser 80 caractères.")]
    public string Nom { get; set; } = string.Empty;

    [Required(ErrorMessage = "L'adresse email est obligatoire.")]
    [EmailAddress(ErrorMessage = "L'adresse email n'est pas valide.")]
    [StringLength(160, ErrorMessage = "L'adresse email ne peut pas dépasser 160 caractères.")]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Téléphone")]
    [Phone(ErrorMessage = "Le numéro de téléphone n'est pas valide.")]
    [StringLength(25, ErrorMessage = "Le numéro ne peut pas dépasser 25 caractères.")]
    public string? Telephone { get; set; }

    public string NomComplet => $"{Prenom} {Nom}".Trim();
    public ICollection<Reservation> Reservations { get; set; } = [];
}

public sealed class Reservation
{
    public int Id { get; set; }

    [Display(Name = "Début")]
    [DataType(DataType.Date)]
    public DateTime DateDebut { get; set; } = DateTime.Today;

    [Display(Name = "Fin")]
    [DataType(DataType.Date)]
    public DateTime DateFin { get; set; } = DateTime.Today.AddDays(1);

    [Display(Name = "Client")]
    [Range(1, int.MaxValue, ErrorMessage = "Sélectionne un client.")]
    public int ClientId { get; set; }

    public Client? Client { get; set; }

    [Display(Name = "Voiture")]
    [Range(1, int.MaxValue, ErrorMessage = "Sélectionne une voiture.")]
    public int VoitureId { get; set; }

    public Voiture? Voiture { get; set; }

    public int NombreJours => Math.Max(1, (DateFin.Date - DateDebut.Date).Days + 1);
    public decimal MontantEstime => NombreJours * (Voiture?.TarifJournalier ?? 0);
}
