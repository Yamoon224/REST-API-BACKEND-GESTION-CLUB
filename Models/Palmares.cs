namespace GuineaFootballClub.Api.Models;

public class Palmares
{
    public int Id { get; set; }
    public string ClubId { get; set; } = string.Empty;
    public Club Club { get; set; } = null!;
    public string Competition { get; set; } = string.Empty;
    public int Annee { get; set; }
    public string Rang { get; set; } = string.Empty;
    public string? Description { get; set; }
}
