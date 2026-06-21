using Locatic.Application;
using Locatic.Domain;
using Microsoft.EntityFrameworkCore;

namespace Locatic.Infrastructure;

public sealed class LocaticRepository(LocaticDbContext dbContext) : ILocaticRepository
{
    public async Task<IReadOnlyList<Marque>> ListerMarquesAsync()
    {
        return await dbContext.Marques
            .Include(m => m.Modeles)
            .OrderBy(m => m.Nom)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Modele>> ListerModelesAsync()
    {
        return await dbContext.Modeles
            .Include(m => m.Marque)
            .Include(m => m.Voitures)
            .OrderBy(m => m.Marque!.Nom)
            .ThenBy(m => m.Nom)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Voiture>> ListerVoituresAsync()
    {
        return await dbContext.Voitures
            .Include(v => v.Modele)
            .ThenInclude(m => m!.Marque)
            .Include(v => v.Reservations)
            .OrderBy(v => v.Modele!.Marque!.Nom)
            .ThenBy(v => v.Modele!.Nom)
            .ThenBy(v => v.Immatriculation)
            .ToListAsync();
    }

    public async Task<Voiture?> TrouverVoitureAsync(int id)
    {
        return await dbContext.Voitures
            .Include(v => v.Modele)
            .ThenInclude(m => m!.Marque)
            .Include(v => v.Reservations)
            .ThenInclude(r => r.Client)
            .FirstOrDefaultAsync(v => v.Id == id);
    }

    public async Task<IReadOnlyList<Client>> ListerClientsAsync()
    {
        return await dbContext.Clients
            .Include(c => c.Reservations)
            .OrderBy(c => c.Nom)
            .ThenBy(c => c.Prenom)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Reservation>> ListerReservationsAsync()
    {
        return await dbContext.Reservations
            .Include(r => r.Client)
            .Include(r => r.Voiture)
            .ThenInclude(v => v!.Modele)
            .ThenInclude(m => m!.Marque)
            .OrderByDescending(r => r.DateDebut)
            .ToListAsync();
    }

    public Task<bool> ImmatriculationExisteAsync(string immatriculation, int? voitureIgnoreeId = null)
    {
        return dbContext.Voitures.AnyAsync(v =>
            v.Immatriculation == immatriculation && (!voitureIgnoreeId.HasValue || v.Id != voitureIgnoreeId.Value));
    }

    public Task<bool> EmailClientExisteAsync(string email)
    {
        return dbContext.Clients.AnyAsync(c => c.Email == email);
    }

    public Task<bool> MarqueExisteAsync(string nom)
    {
        return dbContext.Marques.AnyAsync(m => m.Nom == nom);
    }

    public Task<bool> ModeleExisteAsync(int marqueId, string nom)
    {
        return dbContext.Modeles.AnyAsync(m => m.MarqueId == marqueId && m.Nom == nom);
    }

    public Task<bool> VoitureIndisponibleAsync(int voitureId, DateTime debut, DateTime fin)
    {
        return dbContext.Reservations.AnyAsync(r =>
            r.VoitureId == voitureId &&
            r.DateDebut <= fin &&
            r.DateFin >= debut);
    }

    public async Task AjouterAsync<T>(T entity) where T : class
    {
        await dbContext.Set<T>().AddAsync(entity);
    }

    public void Modifier<T>(T entity) where T : class
    {
        dbContext.Set<T>().Update(entity);
    }

    public void Supprimer<T>(T entity) where T : class
    {
        dbContext.Set<T>().Remove(entity);
    }

    public Task<int> EnregistrerAsync()
    {
        return dbContext.SaveChangesAsync();
    }
}
