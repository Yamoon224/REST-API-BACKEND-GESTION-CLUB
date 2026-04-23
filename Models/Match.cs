namespace GuineaFootballClub.Api.Models;

public enum StatutMatch
{
    Planifie,
    EnCours,
    Termine,
    Annule
}

public enum LieuMatch
{
    Domicile,
    Exterieur
}

public class Match
{
    public int Id { get; set; }
    public string ClubId { get; set; } = string.Empty;
    public Club Club { get; set; } = null!;
    public string DateMatch { get; set; } = string.Empty;
    public string Adversaire { get; set; } = string.Empty;
    public LieuMatch Lieu { get; set; }
    public Categorie Categorie { get; set; }
    public int? ScoreClub { get; set; }
    public int? ScoreAdversaire { get; set; }
    public string Competition { get; set; } = string.Empty;
    public StatutMatch Statut { get; set; }
    public string? Stade { get; set; }
    public ICollection<Billet> Billets { get; set; } = [];
}
