# Guinea Football Club API

Backend REST API pour le site officiel du **Guinea Football Club**, couvrant deux clubs basés à Conakry, Guinée :

- 🐆 **JAG** — Jaguar Académie Guinée (fondée en 2024)
- 🔴 **Atlético de Colèah** (fondé en 1998, vice-champion de Guinée 3×)

---

## Stack technique

| Composant | Détail |
|---|---|
| Runtime | .NET 9 / ASP.NET Core Web API |
| ORM | Entity Framework Core 9 |
| Base de données | SQLite (`guinea_football_club.db`) |
| Documentation | Swagger / OpenAPI (racine `/`) |
| CORS | Frontend Next.js (localhost:3000/3001 & Vercel) |

---

## Endpoints

### Clubs
| Méthode | Route | Description |
|---|---|---|
| `GET` | `/api/clubs` | Liste tous les clubs |
| `GET` | `/api/clubs/{clubId}` | Détail d'un club |
| `POST` | `/api/clubs` | Créer un club |
| `PUT` | `/api/clubs/{clubId}` | Modifier un club |
| `DELETE` | `/api/clubs/{clubId}` | Supprimer un club |

### Effectifs
| Méthode | Route | Description |
|---|---|---|
| `GET` | `/api/clubs/{clubId}/equipes/{categorie}` | Joueurs par catégorie (`Cadets`, `Juniors`, `Seniors`) |

### Matches
| Méthode | Route | Description |
|---|---|---|
| `GET` | `/api/clubs/{clubId}/calendrier` | Matchs à venir / en cours |
| `GET` | `/api/clubs/{clubId}/resultats` | Matchs terminés |
| `POST` | `/api/clubs/{clubId}/matches` | Créer un match |
| `PUT` | `/api/matches/{id}` | Modifier un match |
| `DELETE` | `/api/matches/{id}` | Supprimer un match |

### Classement
| Méthode | Route | Description |
|---|---|---|
| `GET` | `/api/clubs/{clubId}/classement` | Classement par compétition / catégorie |

### Palmarès
| Méthode | Route | Description |
|---|---|---|
| `GET` | `/api/clubs/{clubId}/palmares` | Historique des titres et trophées |

### Actualités
| Méthode | Route | Description |
|---|---|---|
| `GET` | `/api/clubs/{clubId}/actualites` | Articles (filtrables par catégorie et statut de publication) |
| `GET` | `/api/actualites/{id}` | Détail d'un article |
| `POST` | `/api/clubs/{clubId}/actualites` | Créer un article |
| `DELETE` | `/api/actualites/{id}` | Supprimer un article |

### Photos
| Méthode | Route | Description |
|---|---|---|
| `GET` | `/api/clubs/{clubId}/photos` | Galerie photo |

### Billets
| Méthode | Route | Description |
|---|---|---|
| `GET` | `/api/clubs/{clubId}/billets` | Billets disponibles (filtrables par match) |
| `GET` | `/api/billets/{id}` | Détail d'un billet |

### Boutique
| Méthode | Route | Description |
|---|---|---|
| `GET` | `/api/clubs/{clubId}/boutique/produits` | Produits (filtrables par catégorie, solde, nouveauté) |
| `GET` | `/api/boutique/produits/{id}` | Détail d'un produit |

---

## Démarrage rapide

### Prérequis

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)

### Lancer le projet

```bash
git clone https://github.com/<votre-pseudo>/guinea-football-club-api.git
cd guinea-football-club-api
dotnet run
```

L'API démarre sur `http://localhost:5112`.  
La documentation Swagger est accessible directement à la racine : `http://localhost:5112/`.

Les migrations EF Core et le seed de données (clubs, palmarès, produits, joueurs…) sont appliqués **automatiquement** au démarrage.

### Configuration

La chaîne de connexion se trouve dans `appsettings.json` :

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=guinea_football_club.db"
  }
}
```

---

## Structure du projet

```
Controllers/   — Endpoints REST (un fichier par ressource)
Models/        — Entités du domaine (Club, Joueur, Match, …)
DTOs/          — Objets de transfert de données
Data/
  AppDbContext.cs  — DbContext EF Core + seed initial
  JoueurSeed.cs    — Seed des joueurs
Migrations/    — Migrations EF Core
Properties/    — launchSettings.json
```

---

## Données seedées

Au premier démarrage, la base est automatiquement peuplée avec :

- **2 clubs** : JAG & Atlético de Colèah (avec stats, couleurs, logos)
- **Palmarès** de l'Atlético (Vice-champion Guinée 2010-2012, Coupe Rusal 2005, Trophées Areeba 2007)
- **Joueurs** de chaque équipe par catégorie (Cadets, Juniors, Seniors)
- **Produits boutique** (maillots, écharpes, accessoires)

---

## Frontend

Ce backend est consommé par le frontend **Next.js** déployé sur [Vercel](https://jag-acc.vercel.app).

---

## Licence

Projet privé — Guinea Football Club © 2025
# REST-API-BACKEND-GESTION-CLUB
