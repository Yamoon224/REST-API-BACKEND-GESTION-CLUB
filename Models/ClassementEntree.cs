namespace GuineaFootballClub.Api.Models;

public class ClassementEntree
{
    public int Id { get; set; }
    public string ClubId { get; set; } = string.Empty;
    public Club Club { get; set; } = null!;
    public string Competition { get; set; } = string.Empty;
    public Categorie Categorie { get; set; }
    public string Saison { get; set; } = string.Empty;
    public int Position { get; set; }
    public int Joues { get; set; }
    public int Victoires { get; set; }
    public int Nuls { get; set; }
    public int Defaites { get; set; }
    public int ButsPour { get; set; }
    public int ButsContre { get; set; }
    public int Points { get; set; }
}
