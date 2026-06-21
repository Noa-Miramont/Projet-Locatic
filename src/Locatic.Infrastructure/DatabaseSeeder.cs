using Locatic.Domain;
using Microsoft.EntityFrameworkCore;

namespace Locatic.Infrastructure;

public static class DatabaseSeeder
{
    public static async Task InitialiserAsync(LocaticDbContext dbContext)
    {
        await dbContext.Database.MigrateAsync();

        if (await dbContext.Marques.AnyAsync())
        {
            return;
        }

        var renault = new Marque { Nom = "Renault", PaysOrigine = "France" };
        var peugeot = new Marque { Nom = "Peugeot", PaysOrigine = "France" };
        var toyota = new Marque { Nom = "Toyota", PaysOrigine = "Japon" };

        var clio = new Modele { Nom = "Clio", Marque = renault };
        var megane = new Modele { Nom = "Mégane", Marque = renault };
        var deuxCentHuit = new Modele { Nom = "208", Marque = peugeot };
        var corolla = new Modele { Nom = "Corolla", Marque = toyota };

        var voitures = new[]
        {
            new Voiture { Immatriculation = "AA-123-AA", Annee = 2021, TarifJournalier = 39, NombrePlaces = 5, Carburant = TypeCarburant.Essence, Modele = clio },
            new Voiture { Immatriculation = "BB-456-BB", Annee = 2023, TarifJournalier = 52, NombrePlaces = 5, Carburant = TypeCarburant.Hybride, Modele = megane },
            new Voiture { Immatriculation = "CC-789-CC", Annee = 2022, TarifJournalier = 45, NombrePlaces = 5, Carburant = TypeCarburant.Diesel, Modele = deuxCentHuit },
            new Voiture { Immatriculation = "DD-321-DD", Annee = 2024, TarifJournalier = 61, NombrePlaces = 5, Carburant = TypeCarburant.Hybride, Modele = corolla }
        };

        var clients = new[]
        {
            new Client { Prenom = "Inès", Nom = "Bernard", Email = "ines.bernard@example.com", Telephone = "0601020304" },
            new Client { Prenom = "Lucas", Nom = "Martin", Email = "lucas.martin@example.com", Telephone = "0605060708" }
        };

        var reservations = new[]
        {
            new Reservation { Client = clients[0], Voiture = voitures[0], DateDebut = DateTime.Today.AddDays(2), DateFin = DateTime.Today.AddDays(5) },
            new Reservation { Client = clients[1], Voiture = voitures[2], DateDebut = DateTime.Today.AddDays(-1), DateFin = DateTime.Today.AddDays(1) }
        };

        await dbContext.AddRangeAsync(renault, peugeot, toyota);
        await dbContext.AddRangeAsync(clio, megane, deuxCentHuit, corolla);
        await dbContext.AddRangeAsync(voitures);
        await dbContext.AddRangeAsync(clients);
        await dbContext.AddRangeAsync(reservations);
        await dbContext.SaveChangesAsync();
    }
}
