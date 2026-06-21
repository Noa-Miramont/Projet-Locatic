using Locatic.Domain;
using Microsoft.EntityFrameworkCore;

namespace Locatic.Infrastructure;

public sealed class LocaticDbContext(DbContextOptions<LocaticDbContext> options) : DbContext(options)
{
    public DbSet<Marque> Marques => Set<Marque>();
    public DbSet<Modele> Modeles => Set<Modele>();
    public DbSet<Voiture> Voitures => Set<Voiture>();
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Reservation> Reservations => Set<Reservation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Marque>(entity =>
        {
            entity.Property(m => m.Nom).IsRequired().HasMaxLength(90);
            entity.Property(m => m.PaysOrigine).HasMaxLength(90);
            entity.HasIndex(m => m.Nom).IsUnique();
        });

        modelBuilder.Entity<Modele>(entity =>
        {
            entity.Property(m => m.Nom).IsRequired().HasMaxLength(90);
            entity.HasOne(m => m.Marque)
                .WithMany(m => m.Modeles)
                .HasForeignKey(m => m.MarqueId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(m => new { m.MarqueId, m.Nom }).IsUnique();
        });

        modelBuilder.Entity<Voiture>(entity =>
        {
            entity.Property(v => v.Immatriculation).IsRequired().HasMaxLength(12);
            entity.Property(v => v.TarifJournalier).HasColumnType("decimal(10,2)");
            entity.HasIndex(v => v.Immatriculation).IsUnique();
            entity.HasOne(v => v.Modele)
                .WithMany(m => m.Voitures)
                .HasForeignKey(v => v.ModeleId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Client>(entity =>
        {
            entity.Property(c => c.Prenom).IsRequired().HasMaxLength(80);
            entity.Property(c => c.Nom).IsRequired().HasMaxLength(80);
            entity.Property(c => c.Email).IsRequired().HasMaxLength(160);
            entity.Property(c => c.Telephone).HasMaxLength(25);
            entity.HasIndex(c => c.Email).IsUnique();
        });

        modelBuilder.Entity<Reservation>(entity =>
        {
            entity.HasOne(r => r.Client)
                .WithMany(c => c.Reservations)
                .HasForeignKey(r => r.ClientId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(r => r.Voiture)
                .WithMany(v => v.Reservations)
                .HasForeignKey(r => r.VoitureId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
