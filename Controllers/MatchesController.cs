using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GuineaFootballClub.Api.Data;
using GuineaFootballClub.Api.Models;
using GuineaFootballClub.Api.DTOs;

namespace GuineaFootballClub.Api.Controllers;

[ApiController]
public class MatchesController(AppDbContext db) : ControllerBase
{
    // ── Routes imbriquées sous /api/clubs/{clubId} ───────────────────────────

    // GET /api/clubs/{clubId}/calendrier
    [HttpGet("api/clubs/{clubId}/calendrier")]
    public async Task<ActionResult<IEnumerable<MatchDto>>> GetCalendrier(
        string clubId,
        [FromQuery] string? categorie = null)
    {
        if (!await db.Clubs.AnyAsync(c => c.Id == clubId))
            return NotFound(new { message = $"Club '{clubId}' introuvable." });

        var query = db.Matches
            .Where(m => m.ClubId == clubId &&
                        (m.Statut == StatutMatch.Planifie || m.Statut == StatutMatch.EnCours));

        if (!string.IsNullOrEmpty(categorie) &&
            Enum.TryParse<Categorie>(categorie, ignoreCase: true, out var cat))
            query = query.Where(m => m.Categorie == cat);

        var matches = await query.OrderBy(m => m.DateMatch).Select(m => ToDto(m)).ToListAsync();
        return Ok(matches);
    }

    // GET /api/clubs/{clubId}/resultats
    [HttpGet("api/clubs/{clubId}/resultats")]
    public async Task<ActionResult<IEnumerable<MatchDto>>> GetResultats(
        string clubId,
        [FromQuery] string? categorie = null)
    {
        if (!await db.Clubs.AnyAsync(c => c.Id == clubId))
            return NotFound(new { message = $"Club '{clubId}' introuvable." });

        var query = db.Matches
            .Where(m => m.ClubId == clubId && m.Statut == StatutMatch.Termine);

        if (!string.IsNullOrEmpty(categorie) &&
            Enum.TryParse<Categorie>(categorie, ignoreCase: true, out var cat))
            query = query.Where(m => m.Categorie == cat);

        var matches = await query.OrderByDescending(m => m.DateMatch).Select(m => ToDto(m)).ToListAsync();
        return Ok(matches);
    }

    // GET /api/clubs/{clubId}/matches
    [HttpGet("api/clubs/{clubId}/matches")]
    public async Task<ActionResult<IEnumerable<MatchDto>>> GetAll(
        string clubId,
        [FromQuery] string? categorie = null,
        [FromQuery] string? statut = null)
    {
        if (!await db.Clubs.AnyAsync(c => c.Id == clubId))
            return NotFound(new { message = $"Club '{clubId}' introuvable." });

        var query = db.Matches.Where(m => m.ClubId == clubId);

        if (!string.IsNullOrEmpty(categorie) &&
            Enum.TryParse<Categorie>(categorie, ignoreCase: true, out var cat))
            query = query.Where(m => m.Categorie == cat);

        if (!string.IsNullOrEmpty(statut) &&
            Enum.TryParse<StatutMatch>(statut, ignoreCase: true, out var stat))
            query = query.Where(m => m.Statut == stat);

        var matches = await query.OrderBy(m => m.DateMatch).Select(m => ToDto(m)).ToListAsync();
        return Ok(matches);
    }

    // POST /api/clubs/{clubId}/matches
    [HttpPost("api/clubs/{clubId}/matches")]
    public async Task<ActionResult<MatchDto>> Create(string clubId, MatchCreateDto dto)
    {
        if (!await db.Clubs.AnyAsync(c => c.Id == clubId))
            return NotFound(new { message = $"Club '{clubId}' introuvable." });

        var match = new Match
        {
            ClubId = clubId,
            DateMatch = dto.DateMatch,
            Adversaire = dto.Adversaire,
            Lieu = dto.Lieu,
            Categorie = dto.Categorie,
            ScoreClub = dto.ScoreClub,
            ScoreAdversaire = dto.ScoreAdversaire,
            Competition = dto.Competition,
            Statut = dto.Statut,
            Stade = dto.Stade
        };

        db.Matches.Add(match);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = match.Id }, ToDto(match));
    }

    // ── Routes autonomes /api/matches/{id} ───────────────────────────────────

    // GET /api/matches/{id}
    [HttpGet("api/matches/{id:int}")]
    public async Task<ActionResult<MatchDto>> GetById(int id)
    {
        var match = await db.Matches.FindAsync(id);
        if (match is null) return NotFound();
        return Ok(ToDto(match));
    }

    // PUT /api/matches/{id}
    [HttpPut("api/matches/{id:int}")]
    public async Task<ActionResult<MatchDto>> Update(int id, MatchUpdateDto dto)
    {
        var match = await db.Matches.FindAsync(id);
        if (match is null) return NotFound();

        match.DateMatch = dto.DateMatch;
        match.Adversaire = dto.Adversaire;
        match.Lieu = dto.Lieu;
        match.Categorie = dto.Categorie;
        match.ScoreClub = dto.ScoreClub;
        match.ScoreAdversaire = dto.ScoreAdversaire;
        match.Competition = dto.Competition;
        match.Statut = dto.Statut;
        match.Stade = dto.Stade;

        await db.SaveChangesAsync();
        return Ok(ToDto(match));
    }

    // DELETE /api/matches/{id}
    [HttpDelete("api/matches/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var match = await db.Matches.FindAsync(id);
        if (match is null) return NotFound();

        db.Matches.Remove(match);
        await db.SaveChangesAsync();
        return NoContent();
    }

    private static MatchDto ToDto(Match m) => new(
        m.Id, m.ClubId, m.DateMatch, m.Adversaire,
        m.Lieu.ToString(), m.Categorie.ToString(),
        m.ScoreClub, m.ScoreAdversaire,
        m.Competition, m.Statut.ToString(), m.Stade
    );
}
