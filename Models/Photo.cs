namespace GuineaFootballClub.Api.Models;

public class Photo
{
    public int Id { get; set; }
    public string ClubId { get; set; } = string.Empty;
    public Club Club { get; set; } = null!;
    public string Url { get; set; } = string.Empty;
    public string? Legende { get; set; }
    public DateTime DatePublication { get; set; } = DateTime.UtcNow;
    public string? CategoriePhoto { get; set; }
}
