using GuineaFootballClub.Api.Models;

namespace GuineaFootballClub.Api.DTOs;

// ── Club ────────────────────────────────────────────────────────────────────
public record ClubDto(
    string Id,
    string Nom,
    string Acronyme,
    string Fondation,
    string Ville,
    string Description,
    string Logo,
    string Hero,
    string CouleurPrimaire,
    string CouleurSecondaire,
    List<StatDto> Stats
);

public record StatDto(string Label, string Value);

public record ClubCreateDto(
    string Id,
    string Nom,
    string Acronyme,
    string Fondation,
    string Ville,
    string Description,
    string Logo,
    string Hero,
    string CouleurPrimaire,
    string CouleurSecondaire
);

public record ClubUpdateDto(
    string Nom,
    string Acronyme,
    string Fondation,
    string Ville,
    string Description,
    string Logo,
    string Hero,
    string CouleurPrimaire,
    string CouleurSecondaire
);

// ── Joueur ──────────────────────────────────────────────────────────────────
public record JoueurDto(
    int Id,
    int Numero,
    string Prenom,
    string Nom,
    string DateNaissance,
    string Poste,
    string Taille,
    string Categorie,
    string ClubId
);

public record JoueurCreateDto(
    int Numero,
    string Prenom,
    string Nom,
    string DateNaissance,
    string Poste,
    string Taille,
    Categorie Categorie
);

public record JoueurUpdateDto(
    int Numero,
    string Prenom,
    string Nom,
    string DateNaissance,
    string Poste,
    string Taille,
    Categorie Categorie
);

// ── Match ───────────────────────────────────────────────────────────────────
public record MatchDto(
    int Id,
    string ClubId,
    string DateMatch,
    string Adversaire,
    string Lieu,
    string Categorie,
    int? ScoreClub,
    int? ScoreAdversaire,
    string Competition,
    string Statut,
    string? Stade
);

public record MatchCreateDto(
    string DateMatch,
    string Adversaire,
    LieuMatch Lieu,
    Categorie Categorie,
    int? ScoreClub,
    int? ScoreAdversaire,
    string Competition,
    StatutMatch Statut,
    string? Stade
);

public record MatchUpdateDto(
    string DateMatch,
    string Adversaire,
    LieuMatch Lieu,
    Categorie Categorie,
    int? ScoreClub,
    int? ScoreAdversaire,
    string Competition,
    StatutMatch Statut,
    string? Stade
);

// ── Actualite ───────────────────────────────────────────────────────────────
public record ActualiteDto(
    int Id,
    string ClubId,
    string Titre,
    string Contenu,
    string? Image,
    DateTime DatePublication,
    string CategorieArticle,
    bool EstPublie
);

public record ActualiteCreateDto(
    string Titre,
    string Contenu,
    string? Image,
    string CategorieArticle
);

public record ActualiteUpdateDto(
    string Titre,
    string Contenu,
    string? Image,
    string CategorieArticle,
    bool EstPublie
);

// ── Palmares ─────────────────────────────────────────────────────────────────
public record PalmaresDto(
    int Id,
    string ClubId,
    string Competition,
    int Annee,
    string Rang,
    string? Description
);

public record PalmaresCreateDto(
    string Competition,
    int Annee,
    string Rang,
    string? Description
);

// ── Photo ────────────────────────────────────────────────────────────────────
public record PhotoDto(
    int Id,
    string ClubId,
    string Url,
    string? Legende,
    DateTime DatePublication,
    string? CategoriePhoto
);

public record PhotoCreateDto(
    string Url,
    string? Legende,
    string? CategoriePhoto
);

// ── Produit ──────────────────────────────────────────────────────────────────
public record ProduitDto(
    int Id,
    string ClubId,
    string NomFr,
    string NomEn,
    string Categorie,
    string Prix,
    string? Image,
    bool EstNouveau,
    bool EstEnSolde,
    string? AncienPrix,
    double Note,
    int NombreAvis,
    int Stock
);

public record ProduitCreateDto(
    string NomFr,
    string NomEn,
    CategorieProduit Categorie,
    string Prix,
    string? Image,
    bool EstNouveau,
    bool EstEnSolde,
    string? AncienPrix,
    int Stock
);

public record ProduitUpdateDto(
    string NomFr,
    string NomEn,
    CategorieProduit Categorie,
    string Prix,
    string? Image,
    bool EstNouveau,
    bool EstEnSolde,
    string? AncienPrix,
    double Note,
    int NombreAvis,
    int Stock
);

// ── Billet ───────────────────────────────────────────────────────────────────
public record BilletDto(
    int Id,
    string ClubId,
    int MatchId,
    string MatchInfo,
    string TypePlace,
    string Prix,
    int NombreDisponible,
    int NombreTotal
);

public record BilletCreateDto(
    int MatchId,
    TypePlace TypePlace,
    string Prix,
    int NombreDisponible,
    int NombreTotal
);

public record BilletUpdateDto(
    TypePlace TypePlace,
    string Prix,
    int NombreDisponible,
    int NombreTotal
);

// ── Classement ────────────────────────────────────────────────────────────────
public record ClassementDto(
    int Id,
    string ClubId,
    string ClubNom,
    string ClubLogo,
    string CouleurPrimaire,
    string Competition,
    string Categorie,
    string Saison,
    int Position,
    int Joues,
    int Victoires,
    int Nuls,
    int Defaites,
    int ButsPour,
    int ButsContre,
    int DifferenceButs,
    int Points
);

public record ClassementCreateDto(
    string Competition,
    Categorie Categorie,
    string Saison,
    int Position,
    int Joues,
    int Victoires,
    int Nuls,
    int Defaites,
    int ButsPour,
    int ButsContre
);

public record ClassementUpdateDto(
    string Competition,
    Categorie Categorie,
    string Saison,
    int Position,
    int Joues,
    int Victoires,
    int Nuls,
    int Defaites,
    int ButsPour,
    int ButsContre
);
