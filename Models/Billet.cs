namespace GuineaFootballClub.Api.Models;

public enum TypePlace
{
    Tribune,
    Pelouse,
    VIP,
    Loge
}

public class Billet
{
    public int Id { get; set; }
    public string ClubId { get; set; } = string.Empty;
    public Club Club { get; set; } = null!;
    public int MatchId { get; set; }
    public Match Match { get; set; } = null!;
    public TypePlace TypePlace { get; set; }
    public string Prix { get; set; } = string.Empty;
    public int NombreDisponible { get; set; }
    public int NombreTotal { get; set; }
}
