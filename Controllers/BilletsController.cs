using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GuineaFootballClub.Api.Data;
using GuineaFootballClub.Api.Models;
using GuineaFootballClub.Api.DTOs;

namespace GuineaFootballClub.Api.Controllers;

[ApiController]
public class BilletsController(AppDbContext db) : ControllerBase
{
    // GET /api/clubs/{clubId}/billets
    [HttpGet("api/clubs/{clubId}/billets")]
    public async Task<ActionResult<IEnumerable<BilletDto>>> GetByClub(
        string clubId,
        [FromQuery] int? matchId = null)
    {
        if (!await db.Clubs.AnyAsync(c => c.Id == clubId))
            return NotFound(new { message = $"Club '{clubId}' introuvable." });

        var query = db.Billets
            .Include(b => b.Match)
            .Where(b => b.ClubId == clubId);

        if (matchId.HasValue)
            query = query.Where(b => b.MatchId == matchId.Value);

        var billets = await query.Select(b => ToDto(b)).ToListAsync();
        return Ok(billets);
    }

    // GET /api/billets/{id}
    [HttpGet("api/billets/{id:int}")]
    public async Task<ActionResult<BilletDto>> GetById(int id)
    {
        var billet = await db.Billets.Include(b => b.Match).FirstOrDefaultAsync(b => b.Id == id);
        if (billet is null) return NotFound();
        return Ok(ToDto(billet));
    }

    // POST /api/clubs/{clubId}/billets
    [HttpPost("api/clubs/{clubId}/billets")]
    public async Task<ActionResult<BilletDto>> Create(string clubId, BilletCreateDto dto)
    {
        if (!await db.Clubs.AnyAsync(c => c.Id == clubId))
            return NotFound(new { message = $"Club '{clubId}' introuvable." });

        var match = await db.Matches.FirstOrDefaultAsync(m => m.Id == dto.MatchId && m.ClubId == clubId);
        if (match is null)
            return BadRequest(new { message = "Match introuvable pour ce club." });

        var billet = new Billet
        {
            ClubId = clubId,
            MatchId = dto.MatchId,
            TypePlace = dto.TypePlace,
            Prix = dto.Prix,
            NombreDisponible = dto.NombreDisponible,
            NombreTotal = dto.NombreTotal
        };

        db.Billets.Add(billet);
        await db.SaveChangesAsync();

        await db.Entry(billet).Reference(b => b.Match).LoadAsync();
        return CreatedAtAction(nameof(GetById), new { id = billet.Id }, ToDto(billet));
    }

    // PUT /api/billets/{id}
    [HttpPut("api/billets/{id:int}")]
    public async Task<ActionResult<BilletDto>> Update(int id, BilletUpdateDto dto)
    {
        var billet = await db.Billets.Include(b => b.Match).FirstOrDefaultAsync(b => b.Id == id);
        if (billet is null) return NotFound();

        billet.TypePlace = dto.TypePlace;
        billet.Prix = dto.Prix;
        billet.NombreDisponible = dto.NombreDisponible;
        billet.NombreTotal = dto.NombreTotal;

        await db.SaveChangesAsync();
        return Ok(ToDto(billet));
    }

    // DELETE /api/billets/{id}
    [HttpDelete("api/billets/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var billet = await db.Billets.FindAsync(id);
        if (billet is null) return NotFound();

        db.Billets.Remove(billet);
        await db.SaveChangesAsync();
        return NoContent();
    }

    private static BilletDto ToDto(Billet b) => new(
        b.Id, b.ClubId, b.MatchId,
        b.Match is not null
            ? $"{b.Match.Adversaire} - {b.Match.DateMatch}"
            : string.Empty,
        b.TypePlace.ToString(), b.Prix,
        b.NombreDisponible, b.NombreTotal
    );
}
