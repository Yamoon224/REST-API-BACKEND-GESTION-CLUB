namespace GuineaFootballClub.Api.Models;

public enum CategorieProduit
{
    Jerseys,
    Accessories,
    Bags
}

public class Produit
{
    public int Id { get; set; }
    public string ClubId { get; set; } = string.Empty;
    public Club Club { get; set; } = null!;
    public string NomFr { get; set; } = string.Empty;
    public string NomEn { get; set; } = string.Empty;
    public CategorieProduit Categorie { get; set; }
    public string Prix { get; set; } = string.Empty;
    public string? Image { get; set; }
    public bool EstNouveau { get; set; }
    public bool EstEnSolde { get; set; }
    public string? AncienPrix { get; set; }
    public double Note { get; set; }
    public int NombreAvis { get; set; }
    public int Stock { get; set; } = 100;
}
