using Locatic.Domain;

namespace Locatic.Application;

public sealed class CatalogueService(ILocaticRepository repository) : ICatalogueService
{
    public Task<IReadOnlyList<Marque>> ListerMarquesAsync() => repository.ListerMarquesAsync();

    public Task<IReadOnlyList<Modele>> ListerModelesAsync() => repository.ListerModelesAsync();

    public async Task<ResultatOperation> AjouterMarqueAsync(Marque marque)
    {
        marque.Nom = marque.Nom.Trim();
        marque.PaysOrigine = string.IsNullOrWhiteSpace(marque.PaysOrigine) ? null : marque.PaysOrigine.Trim();

        if (await repository.MarqueExisteAsync(marque.Nom))
        {
            return ResultatOperation.Echec("Cette marque existe déjà.");
        }

        await repository.AjouterAsync(marque);
        await repository.EnregistrerAsync();

        return ResultatOperation.Ok();
    }

    public async Task<ResultatOperation> AjouterModeleAsync(Modele modele)
    {
        modele.Nom = modele.Nom.Trim();

        if (await repository.ModeleExisteAsync(modele.MarqueId, modele.Nom))
        {
            return ResultatOperation.Echec("Cette marque possède déjà un modèle avec ce nom.");
        }

        await repository.AjouterAsync(modele);
        await repository.EnregistrerAsync();

        return ResultatOperation.Ok();
    }
}

public sealed class VoitureService(ILocaticRepository repository) : IVoitureService
{
    public Task<IReadOnlyList<Voiture>> ListerAsync() => repository.ListerVoituresAsync();

    public Task<Voiture?> TrouverAsync(int id) => repository.TrouverVoitureAsync(id);

    public async Task<ResultatOperation> CreerAsync(Voiture voiture)
    {
        NormaliserImmatriculation(voiture);

        if (await repository.ImmatriculationExisteAsync(voiture.Immatriculation))
        {
            return ResultatOperation.Echec("Cette immatriculation existe déjà dans le parc.");
        }

        await repository.AjouterAsync(voiture);
        await repository.EnregistrerAsync();

        return ResultatOperation.Ok();
    }

    public async Task<ResultatOperation> ModifierAsync(Voiture voiture)
    {
        NormaliserImmatriculation(voiture);

        if (await repository.ImmatriculationExisteAsync(voiture.Immatriculation, voiture.Id))
        {
            return ResultatOperation.Echec("Une autre voiture utilise déjà cette immatriculation.");
        }

        repository.Modifier(voiture);
        await repository.EnregistrerAsync();

        return ResultatOperation.Ok();
    }

    public async Task<ResultatOperation> SupprimerAsync(int id)
    {
        var voiture = await repository.TrouverVoitureAsync(id);
        if (voiture is null)
        {
            return ResultatOperation.Echec("La voiture demandée est introuvable.");
        }

        if (voiture.Reservations.Count > 0)
        {
            return ResultatOperation.Echec("Impossible de supprimer une voiture liée à des réservations.");
        }

        repository.Supprimer(voiture);
        await repository.EnregistrerAsync();

        return ResultatOperation.Ok();
    }

    private static void NormaliserImmatriculation(Voiture voiture)
    {
        voiture.Immatriculation = voiture.Immatriculation.Trim().ToUpperInvariant();
    }
}

public sealed class ClientService(ILocaticRepository repository) : IClientService
{
    public Task<IReadOnlyList<Client>> ListerAsync() => repository.ListerClientsAsync();

    public async Task<ResultatOperation> CreerAsync(Client client)
    {
        client.Prenom = client.Prenom.Trim();
        client.Nom = client.Nom.Trim();
        client.Email = client.Email.Trim().ToLowerInvariant();
        client.Telephone = string.IsNullOrWhiteSpace(client.Telephone) ? null : client.Telephone.Trim();

        if (await repository.EmailClientExisteAsync(client.Email))
        {
            return ResultatOperation.Echec("Un client existe déjà avec cette adresse email.");
        }

        await repository.AjouterAsync(client);
        await repository.EnregistrerAsync();

        return ResultatOperation.Ok();
    }
}

public sealed class ReservationService(ILocaticRepository repository) : IReservationService
{
    public Task<IReadOnlyList<Reservation>> ListerAsync() => repository.ListerReservationsAsync();

    public async Task<ResultatOperation> CreerAsync(Reservation reservation)
    {
        reservation.DateDebut = reservation.DateDebut.Date;
        reservation.DateFin = reservation.DateFin.Date;

        if (reservation.DateFin < reservation.DateDebut)
        {
            return ResultatOperation.Echec("La date de fin doit être postérieure ou égale à la date de début.");
        }

        if (await repository.VoitureIndisponibleAsync(reservation.VoitureId, reservation.DateDebut, reservation.DateFin))
        {
            return ResultatOperation.Echec("Cette voiture est déjà réservée sur cette période.");
        }

        await repository.AjouterAsync(reservation);
        await repository.EnregistrerAsync();

        return ResultatOperation.Ok();
    }
}

public sealed class TableauDeBordService(ILocaticRepository repository) : ITableauDeBordService
{
    public async Task<StatistiquesAccueil> CalculerAsync()
    {
        var aujourdHui = DateTime.Today;
        var marques = await repository.ListerMarquesAsync();
        var modeles = await repository.ListerModelesAsync();
        var voitures = await repository.ListerVoituresAsync();
        var clients = await repository.ListerClientsAsync();
        var reservations = await repository.ListerReservationsAsync();

        return new StatistiquesAccueil(
            marques.Count,
            modeles.Count,
            voitures.Count,
            clients.Count,
            reservations.Count(r => r.DateDebut.Date <= aujourdHui && r.DateFin.Date >= aujourdHui));
    }
}
