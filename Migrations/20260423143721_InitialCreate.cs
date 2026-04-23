using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GuineaFootballClub.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Clubs",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", nullable: false),
                    Nom = table.Column<string>(type: "TEXT", nullable: false),
                    Acronyme = table.Column<string>(type: "TEXT", nullable: false),
                    Fondation = table.Column<string>(type: "TEXT", nullable: false),
                    Ville = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false),
                    Logo = table.Column<string>(type: "TEXT", nullable: false),
                    Hero = table.Column<string>(type: "TEXT", nullable: false),
                    CouleurPrimaire = table.Column<string>(type: "TEXT", nullable: false),
                    CouleurSecondaire = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clubs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Actualites",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ClubId = table.Column<string>(type: "TEXT", nullable: false),
                    Titre = table.Column<string>(type: "TEXT", nullable: false),
                    Contenu = table.Column<string>(type: "TEXT", nullable: false),
                    Image = table.Column<string>(type: "TEXT", nullable: true),
                    DatePublication = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CategorieArticle = table.Column<string>(type: "TEXT", nullable: false),
                    EstPublie = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Actualites", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Actualites_Clubs_ClubId",
                        column: x => x.ClubId,
                        principalTable: "Clubs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Classements",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ClubId = table.Column<string>(type: "TEXT", nullable: false),
                    Competition = table.Column<string>(type: "TEXT", nullable: false),
                    Categorie = table.Column<int>(type: "INTEGER", nullable: false),
                    Saison = table.Column<string>(type: "TEXT", nullable: false),
                    Position = table.Column<int>(type: "INTEGER", nullable: false),
                    Joues = table.Column<int>(type: "INTEGER", nullable: false),
                    Victoires = table.Column<int>(type: "INTEGER", nullable: false),
                    Nuls = table.Column<int>(type: "INTEGER", nullable: false),
                    Defaites = table.Column<int>(type: "INTEGER", nullable: false),
                    ButsPour = table.Column<int>(type: "INTEGER", nullable: false),
                    ButsContre = table.Column<int>(type: "INTEGER", nullable: false),
                    Points = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Classements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Classements_Clubs_ClubId",
                        column: x => x.ClubId,
                        principalTable: "Clubs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ClubStats",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ClubId = table.Column<string>(type: "TEXT", nullable: false),
                    Label = table.Column<string>(type: "TEXT", nullable: false),
                    Value = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClubStats", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClubStats_Clubs_ClubId",
                        column: x => x.ClubId,
                        principalTable: "Clubs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Joueurs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Numero = table.Column<int>(type: "INTEGER", nullable: false),
                    Prenom = table.Column<string>(type: "TEXT", nullable: false),
                    Nom = table.Column<string>(type: "TEXT", nullable: false),
                    DateNaissance = table.Column<string>(type: "TEXT", nullable: false),
                    Poste = table.Column<string>(type: "TEXT", nullable: false),
                    Taille = table.Column<string>(type: "TEXT", nullable: false),
                    Categorie = table.Column<int>(type: "INTEGER", nullable: false),
                    ClubId = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Joueurs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Joueurs_Clubs_ClubId",
                        column: x => x.ClubId,
                        principalTable: "Clubs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Matches",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ClubId = table.Column<string>(type: "TEXT", nullable: false),
                    DateMatch = table.Column<string>(type: "TEXT", nullable: false),
                    Adversaire = table.Column<string>(type: "TEXT", nullable: false),
                    Lieu = table.Column<int>(type: "INTEGER", nullable: false),
                    Categorie = table.Column<int>(type: "INTEGER", nullable: false),
                    ScoreClub = table.Column<int>(type: "INTEGER", nullable: true),
                    ScoreAdversaire = table.Column<int>(type: "INTEGER", nullable: true),
                    Competition = table.Column<string>(type: "TEXT", nullable: false),
                    Statut = table.Column<int>(type: "INTEGER", nullable: false),
                    Stade = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Matches", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Matches_Clubs_ClubId",
                        column: x => x.ClubId,
                        principalTable: "Clubs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Palmares",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ClubId = table.Column<string>(type: "TEXT", nullable: false),
                    Competition = table.Column<string>(type: "TEXT", nullable: false),
                    Annee = table.Column<int>(type: "INTEGER", nullable: false),
                    Rang = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Palmares", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Palmares_Clubs_ClubId",
                        column: x => x.ClubId,
                        principalTable: "Clubs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Photos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ClubId = table.Column<string>(type: "TEXT", nullable: false),
                    Url = table.Column<string>(type: "TEXT", nullable: false),
                    Legende = table.Column<string>(type: "TEXT", nullable: true),
                    DatePublication = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CategoriePhoto = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Photos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Photos_Clubs_ClubId",
                        column: x => x.ClubId,
                        principalTable: "Clubs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Produits",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ClubId = table.Column<string>(type: "TEXT", nullable: false),
                    NomFr = table.Column<string>(type: "TEXT", nullable: false),
                    NomEn = table.Column<string>(type: "TEXT", nullable: false),
                    Categorie = table.Column<int>(type: "INTEGER", nullable: false),
                    Prix = table.Column<string>(type: "TEXT", nullable: false),
                    Image = table.Column<string>(type: "TEXT", nullable: true),
                    EstNouveau = table.Column<bool>(type: "INTEGER", nullable: false),
                    EstEnSolde = table.Column<bool>(type: "INTEGER", nullable: false),
                    AncienPrix = table.Column<string>(type: "TEXT", nullable: true),
                    Note = table.Column<double>(type: "REAL", nullable: false),
                    NombreAvis = table.Column<int>(type: "INTEGER", nullable: false),
                    Stock = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Produits", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Produits_Clubs_ClubId",
                        column: x => x.ClubId,
                        principalTable: "Clubs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Billets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ClubId = table.Column<string>(type: "TEXT", nullable: false),
                    MatchId = table.Column<int>(type: "INTEGER", nullable: false),
                    TypePlace = table.Column<int>(type: "INTEGER", nullable: false),
                    Prix = table.Column<string>(type: "TEXT", nullable: false),
                    NombreDisponible = table.Column<int>(type: "INTEGER", nullable: false),
                    NombreTotal = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Billets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Billets_Clubs_ClubId",
                        column: x => x.ClubId,
                        principalTable: "Clubs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Billets_Matches_MatchId",
                        column: x => x.MatchId,
                        principalTable: "Matches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Clubs",
                columns: new[] { "Id", "Acronyme", "CouleurPrimaire", "CouleurSecondaire", "Description", "Fondation", "Hero", "Logo", "Nom", "Ville" },
                values: new object[,]
                {
                    { "atletico", "Atlético", "#CC0000", "#FFFFFF", "Fondé le 2 octobre 1998 à Colèah, l'Atlético de Colèah est l'un des clubs les plus anciens et titrés de Conakry. Vice-champion de Guinée trois fois (2010-2012), vainqueur de la Coupe Rusal 2005, de la 1ʳᵉ édition des Trophées Areeba 2007. Depuis 2025, refondé par le président Touré Moussa, il dispose d'une structure complète hommes et femmes.", "2 octobre 1998", "/images/atletico-hero.jpg", "/images/atletico-logo.jpg", "Club Atlético de Colèah", "Colèah, Conakry" },
                    { "jag", "JAG", "#D4A017", "#111111", "Fondée le 28 août 2024 à Conakry par Moussa Touré, la Jaguar Académie est une école de sport dédiée à la jeunesse guinéenne. Elle allie excellence académique et performance sportive, formant des joueurs talentueux et des citoyens responsables. En 2025, elle participe pour la première fois à la Ligue Guinéenne des Académies (3ᵉ édition).", "28 août 2024", "/images/jag-hero.jpg", "/images/jag-logo.jpg", "Jaguar Académie Guinée", "Conakry, Guinée" }
                });

            migrationBuilder.InsertData(
                table: "Actualites",
                columns: new[] { "Id", "CategorieArticle", "ClubId", "Contenu", "DatePublication", "EstPublie", "Image", "Titre" },
                values: new object[,]
                {
                    { 1, "Résultats", "jag", "Excellente performance de nos Juniors lors de la phase aller de la Ligue Guinéenne des Académies. L'équipe a montré un football de qualité tout au long du tournoi.", new DateTime(2025, 4, 15, 10, 0, 0, 0, DateTimeKind.Utc), true, null, "La JAG termine 2ème de la phase aller" },
                    { 2, "Académie", "jag", "La Jaguar Académie Guinée ouvre ses portes pour la prochaine saison. Venez rejoindre notre académie et développer votre potentiel sportif et académique.", new DateTime(2025, 4, 8, 9, 0, 0, 0, DateTimeKind.Utc), true, null, "Ouverture des inscriptions saison 2025-2026" },
                    { 3, "Résultats", "atletico", "Grâce à une série impressionnante de 5 victoires et 1 défaite, l'Atlético de Colèah trône en tête du classement des Juniors avec 15 points.", new DateTime(2025, 4, 14, 11, 0, 0, 0, DateTimeKind.Utc), true, null, "Atlético leader du championnat après 6 journées" },
                    { 4, "Boutique", "atletico", "Découvrez les nouveaux maillots domicile et extérieur de la saison 2025/2026. Disponibles dès maintenant dans notre boutique officielle.", new DateTime(2025, 4, 1, 8, 0, 0, 0, DateTimeKind.Utc), true, null, "Présentation de la nouvelle collection 25/26" }
                });

            migrationBuilder.InsertData(
                table: "Classements",
                columns: new[] { "Id", "ButsContre", "ButsPour", "Categorie", "ClubId", "Competition", "Defaites", "Joues", "Nuls", "Points", "Position", "Saison", "Victoires" },
                values: new object[,]
                {
                    { 1, 5, 12, 1, "jag", "Ligue des Académies", 1, 6, 1, 13, 2, "2024-2025", 4 },
                    { 2, 4, 15, 1, "atletico", "Ligue des Académies", 1, 6, 0, 15, 1, "2024-2025", 5 },
                    { 3, 6, 8, 2, "jag", "Championnat local", 1, 5, 2, 8, 3, "2024-2025", 2 },
                    { 4, 7, 13, 2, "atletico", "Championnat Guinée", 1, 6, 1, 13, 2, "2024-2025", 4 }
                });

            migrationBuilder.InsertData(
                table: "ClubStats",
                columns: new[] { "Id", "ClubId", "Label", "Value" },
                values: new object[,]
                {
                    { 1, "jag", "Cadets", "37" },
                    { 2, "jag", "Juniors", "44" },
                    { 3, "jag", "Seniors", "18" },
                    { 4, "jag", "Staff technique", "22" },
                    { 5, "atletico", "Cadets", "44" },
                    { 6, "atletico", "Juniors", "35" },
                    { 7, "atletico", "Seniors", "24" },
                    { 8, "atletico", "Fondé en", "1998" }
                });

            migrationBuilder.InsertData(
                table: "Joueurs",
                columns: new[] { "Id", "Categorie", "ClubId", "DateNaissance", "Nom", "Numero", "Poste", "Prenom", "Taille" },
                values: new object[,]
                {
                    { 1, 0, "jag", "2009-03-14", "Diallo", 1, "Gardien", "Mamadou", "1.78 m" },
                    { 2, 0, "jag", "2009-07-22", "Bah", 2, "Défenseur", "Ibrahima", "1.72 m" },
                    { 3, 0, "jag", "2010-01-05", "Camara", 3, "Défenseur", "Sekou", "1.70 m" },
                    { 4, 0, "jag", "2009-11-18", "Sylla", 4, "Défenseur", "Abdoulaye", "1.74 m" },
                    { 5, 0, "jag", "2010-04-30", "Touré", 5, "Défenseur", "Oumar", "1.68 m" },
                    { 6, 0, "jag", "2009-08-12", "Kouyaté", 6, "Milieu", "Lansana", "1.75 m" },
                    { 7, 0, "jag", "2010-02-19", "Barry", 7, "Milieu", "Alpha", "1.71 m" },
                    { 8, 0, "jag", "2009-06-03", "Keita", 8, "Milieu", "Souleymane", "1.73 m" },
                    { 9, 0, "jag", "2010-09-25", "Fofana", 9, "Attaquant", "Mohamed", "1.76 m" },
                    { 10, 0, "jag", "2009-12-08", "Baldé", 10, "Attaquant", "Thierno", "1.74 m" },
                    { 11, 0, "jag", "2010-05-17", "Sow", 11, "Attaquant", "Mamou", "1.69 m" },
                    { 12, 0, "jag", "2009-10-22", "Diallo", 12, "Gardien", "Abdourahmane", "1.80 m" },
                    { 13, 0, "jag", "2010-03-11", "Barry", 13, "Défenseur", "Elhadj", "1.71 m" },
                    { 14, 0, "jag", "2009-07-04", "Soumah", 14, "Milieu", "Naby", "1.72 m" },
                    { 15, 0, "jag", "2010-01-28", "Bangoura", 15, "Attaquant", "Ousmane", "1.73 m" },
                    { 16, 0, "jag", "2009-08-16", "Condé", 16, "Défenseur", "Karamo", "1.75 m" },
                    { 17, 0, "jag", "2010-06-09", "Diakité", 17, "Milieu", "Moussa", "1.70 m" },
                    { 18, 0, "jag", "2009-11-01", "Bah", 18, "Attaquant", "Saliou", "1.77 m" },
                    { 19, 0, "jag", "2010-04-14", "Camara", 19, "Milieu", "Tidiane", "1.71 m" },
                    { 20, 0, "jag", "2009-09-27", "Bah", 20, "Défenseur", "Amadou", "1.73 m" },
                    { 21, 0, "jag", "2010-02-03", "Kourouma", 21, "Attaquant", "Ibrahima", "1.72 m" },
                    { 22, 0, "jag", "2009-05-20", "Mansaré", 22, "Milieu", "Fode", "1.74 m" },
                    { 23, 0, "jag", "2010-08-07", "Kouyaté", 23, "Défenseur", "Daouda", "1.70 m" },
                    { 24, 0, "jag", "2009-03-31", "Sanoh", 24, "Gardien", "Mamadi", "1.79 m" },
                    { 25, 0, "jag", "2010-07-15", "Diallo", 25, "Milieu", "Boubacar", "1.71 m" },
                    { 26, 0, "jag", "2009-12-22", "Sylla", 26, "Attaquant", "Yaya", "1.75 m" },
                    { 27, 0, "jag", "2010-01-11", "Condé", 27, "Défenseur", "Bangaly", "1.72 m" },
                    { 28, 0, "jag", "2009-06-29", "Touré", 28, "Milieu", "Aboubacar", "1.73 m" },
                    { 29, 0, "jag", "2010-09-18", "Diallo", 29, "Attaquant", "Mamadou Lamine", "1.74 m" },
                    { 30, 0, "jag", "2009-04-05", "Barry", 30, "Défenseur", "Hamidou", "1.71 m" },
                    { 31, 0, "jag", "2010-11-23", "Bah", 31, "Milieu", "Sory", "1.70 m" },
                    { 32, 0, "jag", "2009-02-14", "Camara", 32, "Attaquant", "Dramane", "1.76 m" },
                    { 33, 0, "jag", "2010-05-07", "Diallo", 33, "Défenseur", "Mamadou Oury", "1.72 m" },
                    { 34, 0, "jag", "2009-10-10", "Keita", 34, "Milieu", "Siaka", "1.73 m" },
                    { 35, 0, "jag", "2010-07-01", "Kouyaté", 35, "Attaquant", "Kabine", "1.71 m" },
                    { 36, 0, "jag", "2009-08-19", "Diallo", 36, "Gardien", "Ibrahima Sory", "1.80 m" },
                    { 37, 0, "jag", "2010-03-28", "Camara", 37, "Milieu", "Seydouba", "1.72 m" },
                    { 101, 1, "jag", "2007-02-10", "Kouyaté", 1, "Gardien", "Oumar", "1.83 m" },
                    { 102, 1, "jag", "2006-08-25", "Camara", 2, "Défenseur", "Mamadou", "1.76 m" },
                    { 103, 1, "jag", "2007-04-13", "Diallo", 3, "Défenseur", "Alpha Oumar", "1.74 m" },
                    { 104, 1, "jag", "2006-11-07", "Sylla", 4, "Défenseur", "Ibrahima", "1.78 m" },
                    { 105, 1, "jag", "2007-06-19", "Bah", 5, "Défenseur", "Mohamed", "1.75 m" },
                    { 106, 1, "jag", "2006-03-28", "Bangoura", 6, "Milieu", "Sekou", "1.77 m" },
                    { 107, 1, "jag", "2007-09-04", "Barry", 7, "Milieu", "Abdoulaye", "1.73 m" },
                    { 108, 1, "jag", "2006-12-16", "Condé", 8, "Milieu", "Lansana", "1.76 m" },
                    { 109, 1, "jag", "2007-01-22", "Diallo", 9, "Attaquant", "Thierno", "1.79 m" },
                    { 110, 1, "jag", "2006-07-11", "Touré", 10, "Attaquant", "Naby", "1.76 m" },
                    { 111, 1, "jag", "2007-03-05", "Keita", 11, "Attaquant", "Moussa", "1.74 m" },
                    { 112, 1, "jag", "2006-10-30", "Camara", 12, "Gardien", "Fode", "1.85 m" },
                    { 113, 1, "jag", "2007-05-18", "Diallo", 13, "Défenseur", "Saliou", "1.75 m" },
                    { 114, 1, "jag", "2006-09-07", "Kouyaté", 14, "Milieu", "Amadou", "1.77 m" },
                    { 115, 1, "jag", "2007-02-25", "Bah", 15, "Attaquant", "Elhadj", "1.76 m" },
                    { 116, 1, "jag", "2006-06-14", "Sylla", 16, "Défenseur", "Mamadou Lamine", "1.78 m" },
                    { 117, 1, "jag", "2007-11-02", "Barry", 17, "Milieu", "Boubacar", "1.74 m" },
                    { 118, 1, "jag", "2006-04-20", "Diallo", 18, "Attaquant", "Ibrahima Kalil", "1.77 m" },
                    { 119, 1, "jag", "2007-08-09", "Camara", 19, "Milieu", "Ousmane", "1.73 m" },
                    { 120, 1, "jag", "2006-01-28", "Condé", 20, "Défenseur", "Yaya", "1.76 m" },
                    { 121, 1, "jag", "2007-07-16", "Keita", 21, "Attaquant", "Bangaly", "1.75 m" },
                    { 122, 1, "jag", "2006-02-03", "Bah", 22, "Milieu", "Daouda", "1.77 m" },
                    { 123, 1, "jag", "2007-10-21", "Diallo", 23, "Défenseur", "Mamadi", "1.74 m" },
                    { 124, 1, "jag", "2006-05-09", "Kouyaté", 24, "Gardien", "Tidiane", "1.82 m" },
                    { 125, 1, "jag", "2007-12-14", "Camara", 25, "Milieu", "Hamidou", "1.75 m" },
                    { 126, 1, "jag", "2006-08-31", "Diallo", 26, "Attaquant", "Sory", "1.78 m" },
                    { 127, 1, "jag", "2007-04-07", "Barry", 27, "Défenseur", "Dramane", "1.74 m" },
                    { 128, 1, "jag", "2006-11-25", "Sylla", 28, "Milieu", "Kabine", "1.76 m" },
                    { 129, 1, "jag", "2007-03-18", "Condé", 29, "Attaquant", "Siaka", "1.75 m" },
                    { 130, 1, "jag", "2006-09-12", "Bah", 30, "Défenseur", "Aboubacar", "1.77 m" },
                    { 131, 1, "jag", "2007-06-27", "Camara", 31, "Milieu", "Karamo", "1.73 m" },
                    { 132, 1, "jag", "2006-02-15", "Diallo", 32, "Attaquant", "Souleymane", "1.76 m" },
                    { 133, 1, "jag", "2007-10-03", "Barry", 33, "Défenseur", "Mamadou Oury", "1.75 m" },
                    { 134, 1, "jag", "2006-07-20", "Keita", 34, "Milieu", "Ibrahima Sory", "1.77 m" },
                    { 135, 1, "jag", "2007-01-08", "Kouyaté", 35, "Attaquant", "Alpha", "1.74 m" },
                    { 136, 1, "jag", "2006-12-29", "Diallo", 36, "Gardien", "Seydouba", "1.81 m" },
                    { 137, 1, "jag", "2007-08-14", "Bah", 37, "Milieu", "Oumar Fanta", "1.75 m" },
                    { 138, 1, "jag", "2006-04-01", "Camara", 38, "Défenseur", "Mamadou Alpha", "1.76 m" },
                    { 139, 1, "jag", "2007-09-22", "Condé", 39, "Attaquant", "Lamine", "1.74 m" },
                    { 140, 1, "jag", "2006-05-30", "Diallo", 40, "Milieu", "Cellou", "1.76 m" },
                    { 141, 1, "jag", "2007-11-16", "Barry", 41, "Défenseur", "Facine", "1.73 m" },
                    { 142, 1, "jag", "2006-03-05", "Diallo", 42, "Attaquant", "Mamadou Pathé", "1.77 m" },
                    { 143, 1, "jag", "2007-07-24", "Camara", 43, "Milieu", "Ibrahima Kalil", "1.74 m" },
                    { 144, 1, "jag", "2006-01-13", "Keita", 44, "Défenseur", "Oumar Balde", "1.75 m" },
                    { 201, 2, "jag", "2001-04-15", "Sylla", 1, "Gardien", "Aboubacar", "1.88 m" },
                    { 202, 2, "jag", "2000-09-22", "Kouyaté", 2, "Défenseur", "Mamadou", "1.80 m" },
                    { 203, 2, "jag", "2001-03-08", "Diallo", 3, "Défenseur", "Ibrahima", "1.78 m" },
                    { 204, 2, "jag", "2000-07-17", "Camara", 4, "Défenseur", "Lansana", "1.82 m" },
                    { 205, 2, "jag", "2001-11-30", "Condé", 5, "Défenseur", "Mohamed", "1.79 m" },
                    { 206, 2, "jag", "2000-05-14", "Touré", 6, "Milieu", "Sekou", "1.76 m" },
                    { 207, 2, "jag", "2001-01-27", "Diallo", 7, "Milieu", "Alpha", "1.74 m" },
                    { 208, 2, "jag", "2000-08-05", "Barry", 8, "Milieu", "Naby", "1.77 m" },
                    { 209, 2, "jag", "2001-06-19", "Keita", 9, "Attaquant", "Thierno", "1.81 m" },
                    { 210, 2, "jag", "2000-12-03", "Bah", 10, "Attaquant", "Moussa", "1.79 m" },
                    { 211, 2, "jag", "2001-02-21", "Bangoura", 11, "Attaquant", "Saliou", "1.76 m" },
                    { 212, 2, "jag", "2000-10-09", "Kouyaté", 12, "Gardien", "Ousmane", "1.86 m" },
                    { 213, 2, "jag", "2001-07-28", "Sylla", 13, "Défenseur", "Fode", "1.80 m" },
                    { 214, 2, "jag", "2000-04-16", "Diallo", 14, "Milieu", "Amadou", "1.77 m" },
                    { 215, 2, "jag", "2001-09-04", "Camara", 15, "Attaquant", "Elhadj", "1.78 m" },
                    { 216, 2, "jag", "2000-03-23", "Barry", 16, "Défenseur", "Daouda", "1.79 m" },
                    { 217, 2, "jag", "2001-08-11", "Condé", 17, "Milieu", "Mamadi", "1.75 m" },
                    { 218, 2, "jag", "2000-06-30", "Bah", 18, "Attaquant", "Ibrahima Sory", "1.80 m" },
                    { 301, 0, "atletico", "2009-05-10", "Diallo", 1, "Gardien", "Mamadou", "1.77 m" },
                    { 302, 0, "atletico", "2009-08-23", "Sylla", 2, "Défenseur", "Ibrahima", "1.73 m" },
                    { 303, 0, "atletico", "2010-02-07", "Barry", 3, "Défenseur", "Sekou", "1.71 m" },
                    { 304, 0, "atletico", "2009-11-20", "Camara", 4, "Défenseur", "Abdoulaye", "1.75 m" },
                    { 305, 0, "atletico", "2010-04-14", "Condé", 5, "Défenseur", "Oumar", "1.69 m" },
                    { 306, 0, "atletico", "2009-09-01", "Bah", 6, "Milieu", "Lansana", "1.76 m" },
                    { 307, 0, "atletico", "2010-01-28", "Kouyaté", 7, "Milieu", "Alpha", "1.70 m" },
                    { 308, 0, "atletico", "2009-07-15", "Diallo", 8, "Milieu", "Souleymane", "1.74 m" },
                    { 309, 0, "atletico", "2010-10-02", "Touré", 9, "Attaquant", "Mohamed", "1.77 m" },
                    { 310, 0, "atletico", "2009-12-19", "Barry", 10, "Attaquant", "Thierno", "1.75 m" },
                    { 311, 0, "atletico", "2010-06-06", "Keita", 11, "Attaquant", "Mamou", "1.70 m" },
                    { 312, 0, "atletico", "2009-10-24", "Sylla", 12, "Gardien", "Abdourahmane", "1.81 m" },
                    { 313, 0, "atletico", "2010-03-13", "Camara", 13, "Défenseur", "Elhadj", "1.72 m" },
                    { 314, 0, "atletico", "2009-07-07", "Diallo", 14, "Milieu", "Naby", "1.73 m" },
                    { 315, 0, "atletico", "2010-01-31", "Barry", 15, "Attaquant", "Ousmane", "1.74 m" },
                    { 316, 0, "atletico", "2009-08-18", "Bah", 16, "Défenseur", "Karamo", "1.76 m" },
                    { 317, 0, "atletico", "2010-05-22", "Condé", 17, "Milieu", "Moussa", "1.71 m" },
                    { 318, 0, "atletico", "2009-11-09", "Kouyaté", 18, "Attaquant", "Saliou", "1.78 m" },
                    { 319, 0, "atletico", "2010-04-27", "Diallo", 19, "Milieu", "Tidiane", "1.72 m" },
                    { 320, 0, "atletico", "2009-09-15", "Sylla", 20, "Défenseur", "Amadou", "1.74 m" },
                    { 321, 0, "atletico", "2010-02-21", "Kourouma", 21, "Attaquant", "Ibrahima", "1.73 m" },
                    { 322, 0, "atletico", "2009-06-03", "Barry", 22, "Milieu", "Fode", "1.75 m" },
                    { 323, 0, "atletico", "2010-08-19", "Diallo", 23, "Défenseur", "Daouda", "1.71 m" },
                    { 324, 0, "atletico", "2009-04-08", "Bah", 24, "Gardien", "Mamadi", "1.80 m" },
                    { 325, 0, "atletico", "2010-07-26", "Keita", 25, "Milieu", "Boubacar", "1.72 m" },
                    { 326, 0, "atletico", "2009-12-14", "Camara", 26, "Attaquant", "Yaya", "1.76 m" },
                    { 327, 0, "atletico", "2010-01-02", "Diallo", 27, "Défenseur", "Bangaly", "1.73 m" },
                    { 328, 0, "atletico", "2009-07-20", "Sylla", 28, "Milieu", "Aboubacar", "1.74 m" },
                    { 329, 0, "atletico", "2010-10-07", "Barry", 29, "Attaquant", "Mamadou Lamine", "1.75 m" },
                    { 330, 0, "atletico", "2009-05-25", "Condé", 30, "Défenseur", "Hamidou", "1.72 m" },
                    { 331, 0, "atletico", "2010-11-11", "Kouyaté", 31, "Milieu", "Sory", "1.71 m" },
                    { 332, 0, "atletico", "2009-03-04", "Bah", 32, "Attaquant", "Dramane", "1.77 m" },
                    { 333, 0, "atletico", "2010-06-18", "Diallo", 33, "Défenseur", "Mamadou Oury", "1.73 m" },
                    { 334, 0, "atletico", "2009-10-31", "Barry", 34, "Milieu", "Siaka", "1.74 m" },
                    { 335, 0, "atletico", "2010-07-14", "Sylla", 35, "Attaquant", "Kabine", "1.72 m" },
                    { 336, 0, "atletico", "2009-08-28", "Camara", 36, "Gardien", "Ibrahima Sory", "1.79 m" },
                    { 337, 0, "atletico", "2010-04-06", "Condé", 37, "Milieu", "Seydouba", "1.73 m" },
                    { 338, 0, "atletico", "2009-09-17", "Diallo", 38, "Défenseur", "Oumar Fanta", "1.74 m" },
                    { 339, 0, "atletico", "2010-02-09", "Barry", 39, "Attaquant", "Mamadou Alpha", "1.75 m" },
                    { 340, 0, "atletico", "2009-06-22", "Keita", 40, "Milieu", "Lamine", "1.73 m" },
                    { 341, 0, "atletico", "2010-11-28", "Bah", 41, "Défenseur", "Cellou", "1.72 m" },
                    { 342, 0, "atletico", "2009-04-14", "Diallo", 42, "Attaquant", "Facine", "1.74 m" },
                    { 343, 0, "atletico", "2010-08-31", "Sylla", 43, "Milieu", "Mamadou Pathé", "1.75 m" },
                    { 344, 0, "atletico", "2009-01-18", "Barry", 44, "Défenseur", "Ibrahima Kalil", "1.73 m" },
                    { 401, 1, "atletico", "2007-03-12", "Bangoura", 1, "Gardien", "Oumar", "1.84 m" },
                    { 402, 1, "atletico", "2006-09-27", "Sylla", 2, "Défenseur", "Mamadou", "1.77 m" },
                    { 403, 1, "atletico", "2007-05-15", "Barry", 3, "Défenseur", "Alpha Oumar", "1.75 m" },
                    { 404, 1, "atletico", "2006-12-04", "Camara", 4, "Défenseur", "Ibrahima", "1.79 m" },
                    { 405, 1, "atletico", "2007-07-23", "Keita", 5, "Défenseur", "Mohamed", "1.76 m" },
                    { 406, 1, "atletico", "2006-04-09", "Diallo", 6, "Milieu", "Sekou", "1.78 m" },
                    { 407, 1, "atletico", "2007-10-18", "Condé", 7, "Milieu", "Abdoulaye", "1.74 m" },
                    { 408, 1, "atletico", "2006-01-31", "Bah", 8, "Milieu", "Lansana", "1.77 m" },
                    { 409, 1, "atletico", "2007-02-19", "Kouyaté", 9, "Attaquant", "Thierno", "1.80 m" },
                    { 410, 1, "atletico", "2006-08-08", "Sylla", 10, "Attaquant", "Naby", "1.77 m" },
                    { 411, 1, "atletico", "2007-04-26", "Diallo", 11, "Attaquant", "Moussa", "1.75 m" },
                    { 412, 1, "atletico", "2006-11-14", "Barry", 12, "Gardien", "Fode", "1.86 m" },
                    { 413, 1, "atletico", "2007-06-02", "Camara", 13, "Défenseur", "Saliou", "1.76 m" },
                    { 414, 1, "atletico", "2006-10-21", "Bah", 14, "Milieu", "Amadou", "1.78 m" },
                    { 415, 1, "atletico", "2007-03-10", "Condé", 15, "Attaquant", "Elhadj", "1.77 m" },
                    { 416, 1, "atletico", "2006-07-29", "Keita", 16, "Défenseur", "Mamadou Lamine", "1.79 m" },
                    { 417, 1, "atletico", "2007-12-17", "Diallo", 17, "Milieu", "Boubacar", "1.75 m" },
                    { 418, 1, "atletico", "2006-05-05", "Sylla", 18, "Attaquant", "Ibrahima Kalil", "1.78 m" },
                    { 419, 1, "atletico", "2007-09-24", "Barry", 19, "Milieu", "Ousmane", "1.74 m" },
                    { 420, 1, "atletico", "2006-03-13", "Camara", 20, "Défenseur", "Yaya", "1.77 m" },
                    { 421, 1, "atletico", "2007-08-01", "Bah", 21, "Attaquant", "Bangaly", "1.76 m" },
                    { 422, 1, "atletico", "2006-02-20", "Keita", 22, "Milieu", "Daouda", "1.78 m" },
                    { 423, 1, "atletico", "2007-11-08", "Condé", 23, "Défenseur", "Mamadi", "1.75 m" },
                    { 424, 1, "atletico", "2006-06-17", "Diallo", 24, "Gardien", "Tidiane", "1.83 m" },
                    { 425, 1, "atletico", "2007-01-25", "Barry", 25, "Milieu", "Hamidou", "1.76 m" },
                    { 426, 1, "atletico", "2006-09-06", "Sylla", 26, "Attaquant", "Sory", "1.79 m" },
                    { 427, 1, "atletico", "2007-04-22", "Camara", 27, "Défenseur", "Dramane", "1.75 m" },
                    { 428, 1, "atletico", "2006-12-10", "Bah", 28, "Milieu", "Kabine", "1.77 m" },
                    { 429, 1, "atletico", "2007-07-29", "Keita", 29, "Attaquant", "Siaka", "1.76 m" },
                    { 430, 1, "atletico", "2006-10-16", "Diallo", 30, "Défenseur", "Aboubacar", "1.78 m" },
                    { 431, 1, "atletico", "2007-08-04", "Condé", 31, "Milieu", "Karamo", "1.74 m" },
                    { 432, 1, "atletico", "2006-03-23", "Barry", 32, "Attaquant", "Souleymane", "1.77 m" },
                    { 433, 1, "atletico", "2007-11-11", "Sylla", 33, "Défenseur", "Mamadou Oury", "1.76 m" },
                    { 434, 1, "atletico", "2006-08-30", "Diallo", 34, "Milieu", "Ibrahima Sory", "1.78 m" },
                    { 435, 1, "atletico", "2007-01-18", "Barry", 35, "Attaquant", "Alpha", "1.75 m" },
                    { 501, 2, "atletico", "2001-06-17", "Camara", 1, "Gardien", "Aboubacar", "1.89 m" },
                    { 502, 2, "atletico", "2000-10-24", "Barry", 2, "Défenseur", "Mamadou", "1.81 m" },
                    { 503, 2, "atletico", "2001-04-10", "Kouyaté", 3, "Défenseur", "Ibrahima", "1.79 m" },
                    { 504, 2, "atletico", "2000-08-19", "Diallo", 4, "Défenseur", "Lansana", "1.83 m" },
                    { 505, 2, "atletico", "2001-12-07", "Sylla", 5, "Défenseur", "Mohamed", "1.80 m" },
                    { 506, 2, "atletico", "2000-06-26", "Camara", 6, "Milieu", "Sekou", "1.77 m" },
                    { 507, 2, "atletico", "2001-02-13", "Barry", 7, "Milieu", "Alpha", "1.75 m" },
                    { 508, 2, "atletico", "2000-09-01", "Condé", 8, "Milieu", "Naby", "1.78 m" },
                    { 509, 2, "atletico", "2001-07-25", "Diallo", 9, "Attaquant", "Thierno", "1.82 m" },
                    { 510, 2, "atletico", "2000-01-14", "Keita", 10, "Attaquant", "Moussa", "1.80 m" },
                    { 511, 2, "atletico", "2001-03-29", "Touré", 11, "Attaquant", "Saliou", "1.77 m" },
                    { 512, 2, "atletico", "2000-11-17", "Barry", 12, "Gardien", "Ousmane", "1.87 m" },
                    { 513, 2, "atletico", "2001-08-06", "Diallo", 13, "Défenseur", "Fode", "1.81 m" },
                    { 514, 2, "atletico", "2000-05-23", "Camara", 14, "Milieu", "Amadou", "1.78 m" },
                    { 515, 2, "atletico", "2001-10-11", "Sylla", 15, "Attaquant", "Elhadj", "1.79 m" },
                    { 516, 2, "atletico", "2000-04-30", "Kouyaté", 16, "Défenseur", "Daouda", "1.80 m" },
                    { 517, 2, "atletico", "2001-09-18", "Barry", 17, "Milieu", "Mamadi", "1.76 m" },
                    { 518, 2, "atletico", "2000-07-07", "Diallo", 18, "Attaquant", "Ibrahima Sory", "1.81 m" },
                    { 519, 2, "atletico", "2001-02-28", "Camara", 19, "Milieu", "Bangaly", "1.77 m" },
                    { 520, 2, "atletico", "2000-12-15", "Sylla", 20, "Défenseur", "Hamidou", "1.80 m" },
                    { 521, 2, "atletico", "2001-05-04", "Diallo", 21, "Milieu", "Karamo", "1.76 m" },
                    { 522, 2, "atletico", "2000-03-21", "Barry", 22, "Attaquant", "Souleymane", "1.79 m" },
                    { 523, 2, "atletico", "2001-11-09", "Condé", 23, "Défenseur", "Daouda Alpha", "1.81 m" },
                    { 524, 2, "atletico", "2000-08-27", "Kouyaté", 24, "Gardien", "Facine", "1.85 m" }
                });

            migrationBuilder.InsertData(
                table: "Matches",
                columns: new[] { "Id", "Adversaire", "Categorie", "ClubId", "Competition", "DateMatch", "Lieu", "ScoreAdversaire", "ScoreClub", "Stade", "Statut" },
                values: new object[,]
                {
                    { 1, "FC Kakimbo", 1, "jag", "Ligue des Académies", "2025-05-10", 0, null, null, "Stade du 28 Septembre", 0 },
                    { 2, "AS Kaloum Star", 0, "jag", "Ligue des Académies", "2025-05-17", 1, null, null, null, 0 },
                    { 3, "Horoya AC Academy", 2, "jag", "Championnat local", "2025-05-24", 0, null, null, "Terrain JAG", 0 },
                    { 4, "Hafia FC Academy", 1, "jag", "Ligue des Académies", "2025-04-05", 1, 1, 2, null, 2 },
                    { 5, "Satellite FC", 0, "jag", "Ligue des Académies", "2025-04-12", 0, 0, 3, null, 2 },
                    { 6, "AS Bananas", 2, "jag", "Championnat local", "2025-04-19", 0, 1, 1, null, 2 },
                    { 7, "Kaloum Star", 2, "atletico", "Championnat Guinée", "2025-05-11", 0, null, null, "Stade Général Lansana Conté", 0 },
                    { 8, "Hafia FC", 1, "atletico", "Championnat Guinée", "2025-05-18", 1, null, null, null, 0 },
                    { 9, "Horoya AC", 0, "atletico", "Coupe de Guinée", "2025-05-25", 0, null, null, "Stade de Colèah", 0 },
                    { 10, "AS Kaloum Star", 2, "atletico", "Championnat Guinée", "2025-04-06", 1, 2, 3, null, 2 },
                    { 11, "Satellite FC", 1, "atletico", "Championnat Guinée", "2025-04-13", 0, 2, 2, null, 2 },
                    { 12, "FC Kakimbo", 0, "atletico", "Coupe de Guinée", "2025-04-20", 0, 1, 4, null, 2 }
                });

            migrationBuilder.InsertData(
                table: "Palmares",
                columns: new[] { "Id", "Annee", "ClubId", "Competition", "Description", "Rang" },
                values: new object[,]
                {
                    { 1, 2010, "atletico", "Vice-championnat de Guinée", "3 fois vice-champion (2010-2012)", "2ème" },
                    { 2, 2011, "atletico", "Vice-championnat de Guinée", null, "2ème" },
                    { 3, 2012, "atletico", "Vice-championnat de Guinée", null, "2ème" },
                    { 4, 2005, "atletico", "Coupe Rusal", "Vainqueur de la Coupe Rusal 2005", "1er" },
                    { 5, 2007, "atletico", "Trophées Areeba (1ère éd.)", "Vainqueur de la 1ère édition des Trophées Areeba", "1er" },
                    { 6, 2025, "jag", "Ligue Guinéenne des Académies (3ème éd.)", "Première participation de la JAG", "Participant" }
                });

            migrationBuilder.InsertData(
                table: "Photos",
                columns: new[] { "Id", "CategoriePhoto", "ClubId", "DatePublication", "Legende", "Url" },
                values: new object[,]
                {
                    { 1, "Stade", "jag", new DateTime(2025, 4, 1, 12, 0, 0, 0, DateTimeKind.Utc), "Stade JAG - Ambiance match", "/images/jag-hero.jpg" },
                    { 2, "Identité", "jag", new DateTime(2025, 4, 2, 12, 0, 0, 0, DateTimeKind.Utc), "Logo officiel Jaguar Académie Guinée", "/images/jag-logo.jpg" },
                    { 3, "Stade", "atletico", new DateTime(2025, 4, 1, 12, 0, 0, 0, DateTimeKind.Utc), "Stade Atlético de Colèah", "/images/atletico-hero.jpg" },
                    { 4, "Identité", "atletico", new DateTime(2025, 4, 2, 12, 0, 0, 0, DateTimeKind.Utc), "Logo officiel Atlético de Colèah", "/images/atletico-logo.jpg" }
                });

            migrationBuilder.InsertData(
                table: "Produits",
                columns: new[] { "Id", "AncienPrix", "Categorie", "ClubId", "EstEnSolde", "EstNouveau", "Image", "NomEn", "NomFr", "NombreAvis", "Note", "Prix", "Stock" },
                values: new object[,]
                {
                    { 1, null, 0, "jag", false, true, "/images/shop/jag-jersey.jpg", "Home jersey 25/26", "Maillot domicile 25/26", 12, 5.0, "150 000 GNF", 100 },
                    { 2, null, 0, "jag", false, false, "/images/shop/jag-jersey-away.jpg", "Away jersey 25/26", "Maillot extérieur 25/26", 7, 4.0, "150 000 GNF", 100 },
                    { 3, "60 000 GNF", 1, "jag", true, false, "/images/shop/jag-scarf.jpg", "Official JAG scarf", "Écharpe officielle JAG", 23, 5.0, "45 000 GNF", 100 },
                    { 4, null, 1, "jag", false, false, "/images/shop/jag-cap.jpg", "JAG cap", "Casquette JAG", 9, 4.0, "35 000 GNF", 100 },
                    { 5, null, 2, "jag", false, true, "/images/shop/jag-bag.jpg", "JAG sports bag", "Sac de sport JAG", 4, 5.0, "90 000 GNF", 100 },
                    { 6, "55 000 GNF", 1, "jag", true, false, "/images/shop/jag-scarf.jpg", "Supporter scarf", "Écharpe supporter", 16, 4.0, "40 000 GNF", 100 },
                    { 7, null, 0, "atletico", false, true, "/images/shop/atletico-jersey.jpg", "Home jersey 25/26", "Maillot domicile 25/26", 18, 5.0, "150 000 GNF", 100 },
                    { 8, null, 0, "atletico", false, false, "/images/shop/atletico-jersey.jpg", "Away jersey 25/26", "Maillot extérieur 25/26", 6, 4.0, "150 000 GNF", 100 },
                    { 9, "60 000 GNF", 1, "atletico", true, false, "/images/shop/atletico-scarf.jpg", "Official Atlético scarf", "Écharpe officielle Atlético", 29, 5.0, "45 000 GNF", 100 },
                    { 10, null, 1, "atletico", false, false, "/images/shop/atletico-cap.jpg", "Atlético cap", "Casquette Atlético", 11, 4.0, "35 000 GNF", 100 },
                    { 11, null, 2, "atletico", false, true, "/images/shop/jag-bag.jpg", "Atlético sports bag", "Sac de sport Atlético", 3, 5.0, "90 000 GNF", 100 },
                    { 12, "55 000 GNF", 1, "atletico", true, false, "/images/shop/atletico-scarf.jpg", "Supporter scarf", "Écharpe supporter", 20, 4.0, "40 000 GNF", 100 }
                });

            migrationBuilder.InsertData(
                table: "Billets",
                columns: new[] { "Id", "ClubId", "MatchId", "NombreDisponible", "NombreTotal", "Prix", "TypePlace" },
                values: new object[,]
                {
                    { 1, "jag", 1, 500, 500, "20 000 GNF", 0 },
                    { 2, "jag", 1, 50, 50, "80 000 GNF", 2 },
                    { 3, "atletico", 7, 1000, 1000, "30 000 GNF", 0 },
                    { 4, "atletico", 7, 100, 100, "100 000 GNF", 2 },
                    { 5, "atletico", 7, 20, 20, "200 000 GNF", 3 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Actualites_ClubId",
                table: "Actualites",
                column: "ClubId");

            migrationBuilder.CreateIndex(
                name: "IX_Billets_ClubId",
                table: "Billets",
                column: "ClubId");

            migrationBuilder.CreateIndex(
                name: "IX_Billets_MatchId",
                table: "Billets",
                column: "MatchId");

            migrationBuilder.CreateIndex(
                name: "IX_Classements_ClubId",
                table: "Classements",
                column: "ClubId");

            migrationBuilder.CreateIndex(
                name: "IX_ClubStats_ClubId",
                table: "ClubStats",
                column: "ClubId");

            migrationBuilder.CreateIndex(
                name: "IX_Joueurs_ClubId",
                table: "Joueurs",
                column: "ClubId");

            migrationBuilder.CreateIndex(
                name: "IX_Matches_ClubId",
                table: "Matches",
                column: "ClubId");

            migrationBuilder.CreateIndex(
                name: "IX_Palmares_ClubId",
                table: "Palmares",
                column: "ClubId");

            migrationBuilder.CreateIndex(
                name: "IX_Photos_ClubId",
                table: "Photos",
                column: "ClubId");

            migrationBuilder.CreateIndex(
                name: "IX_Produits_ClubId",
                table: "Produits",
                column: "ClubId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Actualites");

            migrationBuilder.DropTable(
                name: "Billets");

            migrationBuilder.DropTable(
                name: "Classements");

            migrationBuilder.DropTable(
                name: "ClubStats");

            migrationBuilder.DropTable(
                name: "Joueurs");

            migrationBuilder.DropTable(
                name: "Palmares");

            migrationBuilder.DropTable(
                name: "Photos");

            migrationBuilder.DropTable(
                name: "Produits");

            migrationBuilder.DropTable(
                name: "Matches");

            migrationBuilder.DropTable(
                name: "Clubs");
        }
    }
}
