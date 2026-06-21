# Locatic

Locatic est une application web ASP.NET Core MVC pour gérer une petite agence de location de voitures. Elle permet de maintenir un catalogue de marques et modèles, un parc de voitures, des clients et des réservations persistées dans SQLite avec Entity Framework Core.

## Fonctionnalités

- Liste des marques et modèles, avec création d'une marque et d'un modèle rattaché à une marque.
- CRUD complet des voitures : liste, détail, ajout, modification et suppression.
- Création et liste des clients.
- Création et liste des réservations avec validation métier.
- Refus d'une réservation si la date de fin précède le début ou si la voiture est déjà réservée sur la période.
- Tableau de bord simple avec les compteurs principaux.

## Architecture

- `Locatic.Domain` : entités, relations et validations par DataAnnotations.
- `Locatic.Application` : contrats, services applicatifs et règles métier.
- `Locatic.Infrastructure` : DbContext EF Core, repository, migration SQLite et données de départ.
- `Locatic.Web` : contrôleurs MVC, ViewModels et vues Razor.

Les contrôleurs ne manipulent pas directement le `DbContext`. Ils orchestrent les services injectés par dépendance.

## Lancement

Prérequis : SDK .NET 8.

```bash
dotnet restore
dotnet run --project src/Locatic.Web
```

Au premier démarrage, l'application applique la migration EF Core et ajoute quelques données de démonstration. La base SQLite `locatic.db` est créée dans le dossier de lancement.

## Commandes utiles

Créer une nouvelle migration après modification du modèle :

```bash
dotnet ef migrations add NomMigration --project src/Locatic.Infrastructure --startup-project src/Locatic.Web
```

Mettre à jour la base manuellement :

```bash
dotnet ef database update --project src/Locatic.Infrastructure --startup-project src/Locatic.Web
```
