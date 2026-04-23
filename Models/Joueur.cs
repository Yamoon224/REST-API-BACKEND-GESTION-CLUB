namespace GuineaFootballClub.Api.Models;

public enum Categorie
{
    Cadets,
    Juniors,
    Seniors
}

public class Joueur
{
    public int Id { get; set; }
    public int Numero { get; set; }
    public string Prenom { get; set; } = string.Empty;
    public string Nom { get; set; } = string.Empty;
    public string DateNaissance { get; set; } = string.Empty;
    public string Poste { get; set; } = string.Empty;
    public string Taille { get; set; } = string.Empty;
    public Categorie Categorie { get; set; }
    public string ClubId { get; set; } = string.Empty;
    public Club Club { get; set; } = null!;
}
