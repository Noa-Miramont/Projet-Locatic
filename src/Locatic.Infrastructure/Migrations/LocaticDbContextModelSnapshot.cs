using System;
using Locatic.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

#nullable disable

namespace Locatic.Infrastructure.Migrations;

[DbContext(typeof(LocaticDbContext))]
partial class LocaticDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "8.0.27");

        modelBuilder.Entity("Locatic.Domain.Client", entity =>
        {
            entity.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("INTEGER")
                .HasAnnotation("Sqlite:Autoincrement", true);

            entity.Property<string>("Email")
                .IsRequired()
                .HasMaxLength(160)
                .HasColumnType("TEXT");

            entity.Property<string>("Nom")
                .IsRequired()
                .HasMaxLength(80)
                .HasColumnType("TEXT");

            entity.Property<string>("Prenom")
                .IsRequired()
                .HasMaxLength(80)
                .HasColumnType("TEXT");

            entity.Property<string>("Telephone")
                .HasMaxLength(25)
                .HasColumnType("TEXT");

            entity.HasKey("Id");
            entity.HasIndex("Email").IsUnique();
            entity.ToTable("Clients");
        });

        modelBuilder.Entity("Locatic.Domain.Marque", entity =>
        {
            entity.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("INTEGER")
                .HasAnnotation("Sqlite:Autoincrement", true);

            entity.Property<string>("Nom")
                .IsRequired()
                .HasMaxLength(90)
                .HasColumnType("TEXT");

            entity.Property<string>("PaysOrigine")
                .HasMaxLength(90)
                .HasColumnType("TEXT");

            entity.HasKey("Id");
            entity.HasIndex("Nom").IsUnique();
            entity.ToTable("Marques");
        });

        modelBuilder.Entity("Locatic.Domain.Modele", entity =>
        {
            entity.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("INTEGER")
                .HasAnnotation("Sqlite:Autoincrement", true);

            entity.Property<int>("MarqueId").HasColumnType("INTEGER");

            entity.Property<string>("Nom")
                .IsRequired()
                .HasMaxLength(90)
                .HasColumnType("TEXT");

            entity.HasKey("Id");
            entity.HasIndex("MarqueId", "Nom").IsUnique();
            entity.ToTable("Modeles");
        });

        modelBuilder.Entity("Locatic.Domain.Reservation", entity =>
        {
            entity.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("INTEGER")
                .HasAnnotation("Sqlite:Autoincrement", true);

            entity.Property<int>("ClientId").HasColumnType("INTEGER");
            entity.Property<DateTime>("DateDebut").HasColumnType("TEXT");
            entity.Property<DateTime>("DateFin").HasColumnType("TEXT");
            entity.Property<int>("VoitureId").HasColumnType("INTEGER");

            entity.HasKey("Id");
            entity.HasIndex("ClientId");
            entity.HasIndex("VoitureId");
            entity.ToTable("Reservations");
        });

        modelBuilder.Entity("Locatic.Domain.Voiture", entity =>
        {
            entity.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("INTEGER")
                .HasAnnotation("Sqlite:Autoincrement", true);

            entity.Property<int>("Annee").HasColumnType("INTEGER");
            entity.Property<int>("Carburant").HasColumnType("INTEGER");

            entity.Property<string>("Immatriculation")
                .IsRequired()
                .HasMaxLength(12)
                .HasColumnType("TEXT");

            entity.Property<int>("ModeleId").HasColumnType("INTEGER");
            entity.Property<int>("NombrePlaces").HasColumnType("INTEGER");
            entity.Property<decimal>("TarifJournalier").HasColumnType("decimal(10,2)");

            entity.HasKey("Id");
            entity.HasIndex("Immatriculation").IsUnique();
            entity.HasIndex("ModeleId");
            entity.ToTable("Voitures");
        });

        modelBuilder.Entity("Locatic.Domain.Modele", entity =>
        {
            entity.HasOne("Locatic.Domain.Marque", "Marque")
                .WithMany("Modeles")
                .HasForeignKey("MarqueId")
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            entity.Navigation("Marque");
        });

        modelBuilder.Entity("Locatic.Domain.Reservation", entity =>
        {
            entity.HasOne("Locatic.Domain.Client", "Client")
                .WithMany("Reservations")
                .HasForeignKey("ClientId")
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            entity.HasOne("Locatic.Domain.Voiture", "Voiture")
                .WithMany("Reservations")
                .HasForeignKey("VoitureId")
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            entity.Navigation("Client");
            entity.Navigation("Voiture");
        });

        modelBuilder.Entity("Locatic.Domain.Voiture", entity =>
        {
            entity.HasOne("Locatic.Domain.Modele", "Modele")
                .WithMany("Voitures")
                .HasForeignKey("ModeleId")
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            entity.Navigation("Modele");
        });

        modelBuilder.Entity("Locatic.Domain.Client", entity => entity.Navigation("Reservations"));
        modelBuilder.Entity("Locatic.Domain.Marque", entity => entity.Navigation("Modeles"));
        modelBuilder.Entity("Locatic.Domain.Modele", entity => entity.Navigation("Voitures"));
        modelBuilder.Entity("Locatic.Domain.Voiture", entity => entity.Navigation("Reservations"));
    }
}
