namespace GuineaFootballClub.Api.Models;

public class Actualite
{
    public int Id { get; set; }
    public string ClubId { get; set; } = string.Empty;
    public Club Club { get; set; } = null!;
    public string Titre { get; set; } = string.Empty;
    public string Contenu { get; set; } = string.Empty;
    public string? Image { get; set; }
    public DateTime DatePublication { get; set; } = DateTime.UtcNow;
    public string CategorieArticle { get; set; } = "Général";
    public bool EstPublie { get; set; } = true;
}
