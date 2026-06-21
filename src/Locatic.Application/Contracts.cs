using Locatic.Domain;

namespace Locatic.Application;

public interface ILocaticRepository
{
    Task<IReadOnlyList<Marque>> ListerMarquesAsync();
    Task<IReadOnlyList<Modele>> ListerModelesAsync();
    Task<IReadOnlyList<Voiture>> ListerVoituresAsync();
    Task<Voiture?> TrouverVoitureAsync(int id);
    Task<IReadOnlyList<Client>> ListerClientsAsync();
    Task<IReadOnlyList<Reservation>> ListerReservationsAsync();
    Task<bool> ImmatriculationExisteAsync(string immatriculation, int? voitureIgnoreeId = null);
    Task<bool> EmailClientExisteAsync(string email);
    Task<bool> MarqueExisteAsync(string nom);
    Task<bool> ModeleExisteAsync(int marqueId, string nom);
    Task<bool> VoitureIndisponibleAsync(int voitureId, DateTime debut, DateTime fin);
    Task AjouterAsync<T>(T entity) where T : class;
    void Modifier<T>(T entity) where T : class;
    void Supprimer<T>(T entity) where T : class;
    Task<int> EnregistrerAsync();
}

public interface ICatalogueService
{
    Task<IReadOnlyList<Marque>> ListerMarquesAsync();
    Task<IReadOnlyList<Modele>> ListerModelesAsync();
    Task<ResultatOperation> AjouterMarqueAsync(Marque marque);
    Task<ResultatOperation> AjouterModeleAsync(Modele modele);
}

public interface IVoitureService
{
    Task<IReadOnlyList<Voiture>> ListerAsync();
    Task<Voiture?> TrouverAsync(int id);
    Task<ResultatOperation> CreerAsync(Voiture voiture);
    Task<ResultatOperation> ModifierAsync(Voiture voiture);
    Task<ResultatOperation> SupprimerAsync(int id);
}

public interface IClientService
{
    Task<IReadOnlyList<Client>> ListerAsync();
    Task<ResultatOperation> CreerAsync(Client client);
}

public interface IReservationService
{
    Task<IReadOnlyList<Reservation>> ListerAsync();
    Task<ResultatOperation> CreerAsync(Reservation reservation);
}

public interface ITableauDeBordService
{
    Task<StatistiquesAccueil> CalculerAsync();
}

public sealed record ResultatOperation(bool Reussite, string? Message = null)
{
    public static ResultatOperation Ok() => new(true);
    public static ResultatOperation Echec(string message) => new(false, message);
}

public sealed record StatistiquesAccueil(
    int Marques,
    int Modeles,
    int Voitures,
    int Clients,
    int ReservationsActives);
