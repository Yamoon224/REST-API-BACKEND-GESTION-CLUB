namespace GuineaFootballClub.Api.Models;

public class Club
{
    public string Id { get; set; } = string.Empty;
    public string Nom { get; set; } = string.Empty;
    public string Acronyme { get; set; } = string.Empty;
    public string Fondation { get; set; } = string.Empty;
    public string Ville { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Logo { get; set; } = string.Empty;
    public string Hero { get; set; } = string.Empty;
    public string CouleurPrimaire { get; set; } = string.Empty;
    public string CouleurSecondaire { get; set; } = string.Empty;

    public ICollection<Joueur> Joueurs { get; set; } = [];
    public ICollection<Match> Matches { get; set; } = [];
    public ICollection<Actualite> Actualites { get; set; } = [];
    public ICollection<Palmares> Palmares { get; set; } = [];
    public ICollection<Photo> Photos { get; set; } = [];
    public ICollection<Produit> Produits { get; set; } = [];
    public ICollection<Billet> Billets { get; set; } = [];
    public ICollection<ClubStat> Stats { get; set; } = [];
    public ICollection<ClassementEntree> Classements { get; set; } = [];
}
