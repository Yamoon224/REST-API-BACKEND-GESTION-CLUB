using Microsoft.EntityFrameworkCore;
using GuineaFootballClub.Api.Models;

namespace GuineaFootballClub.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Club> Clubs => Set<Club>();
    public DbSet<ClubStat> ClubStats => Set<ClubStat>();
    public DbSet<Joueur> Joueurs => Set<Joueur>();
    public DbSet<Match> Matches => Set<Match>();
    public DbSet<Actualite> Actualites => Set<Actualite>();
    public DbSet<Palmares> Palmares => Set<Palmares>();
    public DbSet<Photo> Photos => Set<Photo>();
    public DbSet<Produit> Produits => Set<Produit>();
    public DbSet<Billet> Billets => Set<Billet>();
    public DbSet<ClassementEntree> Classements => Set<ClassementEntree>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ── Seed Clubs ──────────────────────────────────────────────────────────
        modelBuilder.Entity<Club>().HasData(
            new Club
            {
                Id = "jag",
                Nom = "Jaguar Académie Guinée",
                Acronyme = "JAG",
                Fondation = "28 août 2024",
                Ville = "Conakry, Guinée",
                Description = "Fondée le 28 août 2024 à Conakry par Moussa Touré, la Jaguar Académie est une école de sport dédiée à la jeunesse guinéenne. Elle allie excellence académique et performance sportive, formant des joueurs talentueux et des citoyens responsables. En 2025, elle participe pour la première fois à la Ligue Guinéenne des Académies (3ᵉ édition).",
                Logo = "/images/jag-logo.jpg",
                Hero = "/images/jag-hero.jpg",
                CouleurPrimaire = "#D4A017",
                CouleurSecondaire = "#111111"
            },
            new Club
            {
                Id = "atletico",
                Nom = "Club Atlético de Colèah",
                Acronyme = "Atlético",
                Fondation = "2 octobre 1998",
                Ville = "Colèah, Conakry",
                Description = "Fondé le 2 octobre 1998 à Colèah, l'Atlético de Colèah est l'un des clubs les plus anciens et titrés de Conakry. Vice-champion de Guinée trois fois (2010-2012), vainqueur de la Coupe Rusal 2005, de la 1ʳᵉ édition des Trophées Areeba 2007. Depuis 2025, refondé par le président Touré Moussa, il dispose d'une structure complète hommes et femmes.",
                Logo = "/images/atletico-logo.jpg",
                Hero = "/images/atletico-hero.jpg",
                CouleurPrimaire = "#CC0000",
                CouleurSecondaire = "#FFFFFF"
            }
        );

        // ── Seed ClubStats ──────────────────────────────────────────────────────
        modelBuilder.Entity<ClubStat>().HasData(
            new ClubStat { Id = 1, ClubId = "jag", Label = "Cadets",         Value = "37" },
            new ClubStat { Id = 2, ClubId = "jag", Label = "Juniors",        Value = "44" },
            new ClubStat { Id = 3, ClubId = "jag", Label = "Seniors",        Value = "18" },
            new ClubStat { Id = 4, ClubId = "jag", Label = "Staff technique", Value = "22" },
            new ClubStat { Id = 5, ClubId = "atletico", Label = "Cadets",    Value = "44" },
            new ClubStat { Id = 6, ClubId = "atletico", Label = "Juniors",   Value = "35" },
            new ClubStat { Id = 7, ClubId = "atletico", Label = "Seniors",   Value = "24" },
            new ClubStat { Id = 8, ClubId = "atletico", Label = "Fondé en",  Value = "1998" }
        );

        // ── Seed Palmares ────────────────────────────────────────────────────────
        modelBuilder.Entity<Palmares>().HasData(
            new Palmares { Id = 1, ClubId = "atletico", Competition = "Vice-championnat de Guinée",  Annee = 2010, Rang = "2ème", Description = "3 fois vice-champion (2010-2012)" },
            new Palmares { Id = 2, ClubId = "atletico", Competition = "Vice-championnat de Guinée",  Annee = 2011, Rang = "2ème" },
            new Palmares { Id = 3, ClubId = "atletico", Competition = "Vice-championnat de Guinée",  Annee = 2012, Rang = "2ème" },
            new Palmares { Id = 4, ClubId = "atletico", Competition = "Coupe Rusal",                 Annee = 2005, Rang = "1er", Description = "Vainqueur de la Coupe Rusal 2005" },
            new Palmares { Id = 5, ClubId = "atletico", Competition = "Trophées Areeba (1ère éd.)",  Annee = 2007, Rang = "1er", Description = "Vainqueur de la 1ère édition des Trophées Areeba" },
            new Palmares { Id = 6, ClubId = "jag",      Competition = "Ligue Guinéenne des Académies (3ème éd.)", Annee = 2025, Rang = "Participant", Description = "Première participation de la JAG" }
        );

        // ── Seed Produits ────────────────────────────────────────────────────────
        modelBuilder.Entity<Produit>().HasData(
            // JAG
            new Produit { Id = 1,  ClubId = "jag",      NomFr = "Maillot domicile 25/26",    NomEn = "Home jersey 25/26",       Categorie = CategorieProduit.Jerseys,     Prix = "150 000 GNF", Image = "/images/shop/jag-jersey.jpg",      EstNouveau = true,  EstEnSolde = false, Note = 5.0, NombreAvis = 12 },
            new Produit { Id = 2,  ClubId = "jag",      NomFr = "Maillot extérieur 25/26",   NomEn = "Away jersey 25/26",       Categorie = CategorieProduit.Jerseys,     Prix = "150 000 GNF", Image = "/images/shop/jag-jersey-away.jpg", EstNouveau = false, EstEnSolde = false, Note = 4.0, NombreAvis = 7  },
            new Produit { Id = 3,  ClubId = "jag",      NomFr = "Écharpe officielle JAG",    NomEn = "Official JAG scarf",      Categorie = CategorieProduit.Accessories, Prix = "45 000 GNF",  Image = "/images/shop/jag-scarf.jpg",       EstNouveau = false, EstEnSolde = true,  AncienPrix = "60 000 GNF", Note = 5.0, NombreAvis = 23 },
            new Produit { Id = 4,  ClubId = "jag",      NomFr = "Casquette JAG",             NomEn = "JAG cap",                 Categorie = CategorieProduit.Accessories, Prix = "35 000 GNF",  Image = "/images/shop/jag-cap.jpg",         EstNouveau = false, EstEnSolde = false, Note = 4.0, NombreAvis = 9  },
            new Produit { Id = 5,  ClubId = "jag",      NomFr = "Sac de sport JAG",          NomEn = "JAG sports bag",          Categorie = CategorieProduit.Bags,        Prix = "90 000 GNF",  Image = "/images/shop/jag-bag.jpg",         EstNouveau = true,  EstEnSolde = false, Note = 5.0, NombreAvis = 4  },
            new Produit { Id = 6,  ClubId = "jag",      NomFr = "Écharpe supporter",         NomEn = "Supporter scarf",         Categorie = CategorieProduit.Accessories, Prix = "40 000 GNF",  Image = "/images/shop/jag-scarf.jpg",       EstNouveau = false, EstEnSolde = true,  AncienPrix = "55 000 GNF", Note = 4.0, NombreAvis = 16 },
            // Atlético
            new Produit { Id = 7,  ClubId = "atletico", NomFr = "Maillot domicile 25/26",    NomEn = "Home jersey 25/26",       Categorie = CategorieProduit.Jerseys,     Prix = "150 000 GNF", Image = "/images/shop/atletico-jersey.jpg", EstNouveau = true,  EstEnSolde = false, Note = 5.0, NombreAvis = 18 },
            new Produit { Id = 8,  ClubId = "atletico", NomFr = "Maillot extérieur 25/26",   NomEn = "Away jersey 25/26",       Categorie = CategorieProduit.Jerseys,     Prix = "150 000 GNF", Image = "/images/shop/atletico-jersey.jpg", EstNouveau = false, EstEnSolde = false, Note = 4.0, NombreAvis = 6  },
            new Produit { Id = 9,  ClubId = "atletico", NomFr = "Écharpe officielle Atlético",NomEn = "Official Atlético scarf",Categorie = CategorieProduit.Accessories, Prix = "45 000 GNF",  Image = "/images/shop/atletico-scarf.jpg",  EstNouveau = false, EstEnSolde = true,  AncienPrix = "60 000 GNF", Note = 5.0, NombreAvis = 29 },
            new Produit { Id = 10, ClubId = "atletico", NomFr = "Casquette Atlético",        NomEn = "Atlético cap",            Categorie = CategorieProduit.Accessories, Prix = "35 000 GNF",  Image = "/images/shop/atletico-cap.jpg",    EstNouveau = false, EstEnSolde = false, Note = 4.0, NombreAvis = 11 },
            new Produit { Id = 11, ClubId = "atletico", NomFr = "Sac de sport Atlético",     NomEn = "Atlético sports bag",     Categorie = CategorieProduit.Bags,        Prix = "90 000 GNF",  Image = "/images/shop/jag-bag.jpg",         EstNouveau = true,  EstEnSolde = false, Note = 5.0, NombreAvis = 3  },
            new Produit { Id = 12, ClubId = "atletico", NomFr = "Écharpe supporter",         NomEn = "Supporter scarf",         Categorie = CategorieProduit.Accessories, Prix = "40 000 GNF",  Image = "/images/shop/atletico-scarf.jpg",  EstNouveau = false, EstEnSolde = true,  AncienPrix = "55 000 GNF", Note = 4.0, NombreAvis = 20 }
        );

        // ── Seed Matches ─────────────────────────────────────────────────────────
        modelBuilder.Entity<Match>().HasData(
            // JAG - calendrier à venir
            new Match { Id = 1,  ClubId = "jag",      DateMatch = "2025-05-10", Adversaire = "FC Kakimbo",       Lieu = LieuMatch.Domicile,  Categorie = Categorie.Juniors,  Competition = "Ligue des Académies", Statut = StatutMatch.Planifie,  Stade = "Stade du 28 Septembre" },
            new Match { Id = 2,  ClubId = "jag",      DateMatch = "2025-05-17", Adversaire = "AS Kaloum Star",   Lieu = LieuMatch.Exterieur, Categorie = Categorie.Cadets,   Competition = "Ligue des Académies", Statut = StatutMatch.Planifie  },
            new Match { Id = 3,  ClubId = "jag",      DateMatch = "2025-05-24", Adversaire = "Horoya AC Academy",Lieu = LieuMatch.Domicile,  Categorie = Categorie.Seniors,  Competition = "Championnat local",   Statut = StatutMatch.Planifie,  Stade = "Terrain JAG" },
            // JAG - résultats
            new Match { Id = 4,  ClubId = "jag",      DateMatch = "2025-04-05", Adversaire = "Hafia FC Academy", Lieu = LieuMatch.Exterieur, Categorie = Categorie.Juniors,  Competition = "Ligue des Académies", Statut = StatutMatch.Termine,   ScoreClub = 2, ScoreAdversaire = 1 },
            new Match { Id = 5,  ClubId = "jag",      DateMatch = "2025-04-12", Adversaire = "Satellite FC",     Lieu = LieuMatch.Domicile,  Categorie = Categorie.Cadets,   Competition = "Ligue des Académies", Statut = StatutMatch.Termine,   ScoreClub = 3, ScoreAdversaire = 0 },
            new Match { Id = 6,  ClubId = "jag",      DateMatch = "2025-04-19", Adversaire = "AS Bananas",       Lieu = LieuMatch.Domicile,  Categorie = Categorie.Seniors,  Competition = "Championnat local",   Statut = StatutMatch.Termine,   ScoreClub = 1, ScoreAdversaire = 1 },
            // Atlético - calendrier à venir
            new Match { Id = 7,  ClubId = "atletico", DateMatch = "2025-05-11", Adversaire = "Kaloum Star",      Lieu = LieuMatch.Domicile,  Categorie = Categorie.Seniors,  Competition = "Championnat Guinée",  Statut = StatutMatch.Planifie,  Stade = "Stade Général Lansana Conté" },
            new Match { Id = 8,  ClubId = "atletico", DateMatch = "2025-05-18", Adversaire = "Hafia FC",         Lieu = LieuMatch.Exterieur, Categorie = Categorie.Juniors,  Competition = "Championnat Guinée",  Statut = StatutMatch.Planifie  },
            new Match { Id = 9,  ClubId = "atletico", DateMatch = "2025-05-25", Adversaire = "Horoya AC",        Lieu = LieuMatch.Domicile,  Categorie = Categorie.Cadets,   Competition = "Coupe de Guinée",     Statut = StatutMatch.Planifie,  Stade = "Stade de Colèah" },
            // Atlético - résultats
            new Match { Id = 10, ClubId = "atletico", DateMatch = "2025-04-06", Adversaire = "AS Kaloum Star",   Lieu = LieuMatch.Exterieur, Categorie = Categorie.Seniors,  Competition = "Championnat Guinée",  Statut = StatutMatch.Termine,   ScoreClub = 3, ScoreAdversaire = 2 },
            new Match { Id = 11, ClubId = "atletico", DateMatch = "2025-04-13", Adversaire = "Satellite FC",     Lieu = LieuMatch.Domicile,  Categorie = Categorie.Juniors,  Competition = "Championnat Guinée",  Statut = StatutMatch.Termine,   ScoreClub = 2, ScoreAdversaire = 2 },
            new Match { Id = 12, ClubId = "atletico", DateMatch = "2025-04-20", Adversaire = "FC Kakimbo",       Lieu = LieuMatch.Domicile,  Categorie = Categorie.Cadets,   Competition = "Coupe de Guinée",     Statut = StatutMatch.Termine,   ScoreClub = 4, ScoreAdversaire = 1 }
        );

        // ── Seed Billets ─────────────────────────────────────────────────────────
        modelBuilder.Entity<Billet>().HasData(
            new Billet { Id = 1, ClubId = "jag",      MatchId = 1,  TypePlace = TypePlace.Tribune, Prix = "20 000 GNF", NombreDisponible = 500,  NombreTotal = 500 },
            new Billet { Id = 2, ClubId = "jag",      MatchId = 1,  TypePlace = TypePlace.VIP,     Prix = "80 000 GNF", NombreDisponible = 50,   NombreTotal = 50  },
            new Billet { Id = 3, ClubId = "atletico", MatchId = 7,  TypePlace = TypePlace.Tribune, Prix = "30 000 GNF", NombreDisponible = 1000, NombreTotal = 1000 },
            new Billet { Id = 4, ClubId = "atletico", MatchId = 7,  TypePlace = TypePlace.VIP,     Prix = "100 000 GNF",NombreDisponible = 100,  NombreTotal = 100 },
            new Billet { Id = 5, ClubId = "atletico", MatchId = 7,  TypePlace = TypePlace.Loge,    Prix = "200 000 GNF",NombreDisponible = 20,   NombreTotal = 20  }
        );

        // ── Seed Classements ─────────────────────────────────────────────────────
        modelBuilder.Entity<ClassementEntree>().HasData(
            new ClassementEntree { Id = 1,  ClubId = "jag",      Competition = "Ligue des Académies", Categorie = Categorie.Juniors, Saison = "2024-2025", Position = 2, Joues = 6, Victoires = 4, Nuls = 1, Defaites = 1, ButsPour = 12, ButsContre = 5, Points = 13 },
            new ClassementEntree { Id = 2,  ClubId = "atletico", Competition = "Ligue des Académies", Categorie = Categorie.Juniors, Saison = "2024-2025", Position = 1, Joues = 6, Victoires = 5, Nuls = 0, Defaites = 1, ButsPour = 15, ButsContre = 4, Points = 15 },
            new ClassementEntree { Id = 3,  ClubId = "jag",      Competition = "Championnat local",   Categorie = Categorie.Seniors, Saison = "2024-2025", Position = 3, Joues = 5, Victoires = 2, Nuls = 2, Defaites = 1, ButsPour = 8,  ButsContre = 6, Points = 8  },
            new ClassementEntree { Id = 4,  ClubId = "atletico", Competition = "Championnat Guinée",  Categorie = Categorie.Seniors, Saison = "2024-2025", Position = 2, Joues = 6, Victoires = 4, Nuls = 1, Defaites = 1, ButsPour = 13, ButsContre = 7, Points = 13 }
        );

        // ── Seed Joueurs ─────────────────────────────────────────────────────────
        modelBuilder.Entity<Joueur>().HasData(JoueurSeed.GetAll());

        // ── Seed Actualites ──────────────────────────────────────────────────────
        modelBuilder.Entity<Actualite>().HasData(
            new Actualite { Id = 1, ClubId = "jag",      Titre = "La JAG termine 2ème de la phase aller",             Contenu = "Excellente performance de nos Juniors lors de la phase aller de la Ligue Guinéenne des Académies. L'équipe a montré un football de qualité tout au long du tournoi.",         DatePublication = new DateTime(2025, 4, 15, 10, 0, 0, DateTimeKind.Utc), CategorieArticle = "Résultats",    EstPublie = true },
            new Actualite { Id = 2, ClubId = "jag",      Titre = "Ouverture des inscriptions saison 2025-2026",       Contenu = "La Jaguar Académie Guinée ouvre ses portes pour la prochaine saison. Venez rejoindre notre académie et développer votre potentiel sportif et académique.",                   DatePublication = new DateTime(2025, 4, 8,  9, 0, 0, DateTimeKind.Utc),  CategorieArticle = "Académie",     EstPublie = true },
            new Actualite { Id = 3, ClubId = "atletico", Titre = "Atlético leader du championnat après 6 journées",   Contenu = "Grâce à une série impressionnante de 5 victoires et 1 défaite, l'Atlético de Colèah trône en tête du classement des Juniors avec 15 points.",                                DatePublication = new DateTime(2025, 4, 14, 11, 0, 0, DateTimeKind.Utc), CategorieArticle = "Résultats",    EstPublie = true },
            new Actualite { Id = 4, ClubId = "atletico", Titre = "Présentation de la nouvelle collection 25/26",       Contenu = "Découvrez les nouveaux maillots domicile et extérieur de la saison 2025/2026. Disponibles dès maintenant dans notre boutique officielle.",                                  DatePublication = new DateTime(2025, 4, 1,  8, 0, 0, DateTimeKind.Utc),  CategorieArticle = "Boutique",     EstPublie = true }
        );

        // ── Seed Photos ──────────────────────────────────────────────────────────
        modelBuilder.Entity<Photo>().HasData(
            new Photo { Id = 1, ClubId = "jag",      Url = "/images/jag-hero.jpg",      Legende = "Stade JAG - Ambiance match",          DatePublication = new DateTime(2025, 4, 1, 12, 0, 0, DateTimeKind.Utc), CategoriePhoto = "Stade"    },
            new Photo { Id = 2, ClubId = "jag",      Url = "/images/jag-logo.jpg",      Legende = "Logo officiel Jaguar Académie Guinée", DatePublication = new DateTime(2025, 4, 2, 12, 0, 0, DateTimeKind.Utc), CategoriePhoto = "Identité" },
            new Photo { Id = 3, ClubId = "atletico", Url = "/images/atletico-hero.jpg", Legende = "Stade Atlético de Colèah",             DatePublication = new DateTime(2025, 4, 1, 12, 0, 0, DateTimeKind.Utc), CategoriePhoto = "Stade"    },
            new Photo { Id = 4, ClubId = "atletico", Url = "/images/atletico-logo.jpg", Legende = "Logo officiel Atlético de Colèah",     DatePublication = new DateTime(2025, 4, 2, 12, 0, 0, DateTimeKind.Utc), CategoriePhoto = "Identité" }
        );
    }
}
