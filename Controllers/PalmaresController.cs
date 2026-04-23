using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GuineaFootballClub.Api.Data;
using GuineaFootballClub.Api.Models;
using GuineaFootballClub.Api.DTOs;

namespace GuineaFootballClub.Api.Controllers;

[ApiController]
public class PalmaresController(AppDbContext db) : ControllerBase
{
    // GET /api/clubs/{clubId}/palmares
    [HttpGet("api/clubs/{clubId}/palmares")]
    public async Task<ActionResult<IEnumerable<PalmaresDto>>> GetByClub(string clubId)
    {
        if (!await db.Clubs.AnyAsync(c => c.Id == clubId))
            return NotFound(new { message = $"Club '{clubId}' introuvable." });

        var palmares = await db.Palmares
            .Where(p => p.ClubId == clubId)
            .OrderByDescending(p => p.Annee)
            .Select(p => ToDto(p))
            .ToListAsync();

        return Ok(palmares);
    }

    // GET /api/palmares/{id}
    [HttpGet("api/palmares/{id:int}")]
    public async Task<ActionResult<PalmaresDto>> GetById(int id)
    {
        var p = await db.Palmares.FindAsync(id);
        if (p is null) return NotFound();
        return Ok(ToDto(p));
    }

    // POST /api/clubs/{clubId}/palmares
    [HttpPost("api/clubs/{clubId}/palmares")]
    public async Task<ActionResult<PalmaresDto>> Create(string clubId, PalmaresCreateDto dto)
    {
        if (!await db.Clubs.AnyAsync(c => c.Id == clubId))
            return NotFound(new { message = $"Club '{clubId}' introuvable." });

        var palmares = new Palmares
        {
            ClubId = clubId,
            Competition = dto.Competition,
            Annee = dto.Annee,
            Rang = dto.Rang,
            Description = dto.Description
        };

        db.Palmares.Add(palmares);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = palmares.Id }, ToDto(palmares));
    }

    // PUT /api/palmares/{id}
    [HttpPut("api/palmares/{id:int}")]
    public async Task<ActionResult<PalmaresDto>> Update(int id, PalmaresCreateDto dto)
    {
        var palmares = await db.Palmares.FindAsync(id);
        if (palmares is null) return NotFound();

        palmares.Competition = dto.Competition;
        palmares.Annee = dto.Annee;
        palmares.Rang = dto.Rang;
        palmares.Description = dto.Description;

        await db.SaveChangesAsync();
        return Ok(ToDto(palmares));
    }

    // DELETE /api/palmares/{id}
    [HttpDelete("api/palmares/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var palmares = await db.Palmares.FindAsync(id);
        if (palmares is null) return NotFound();

        db.Palmares.Remove(palmares);
        await db.SaveChangesAsync();
        return NoContent();
    }

    private static PalmaresDto ToDto(Palmares p) => new(
        p.Id, p.ClubId, p.Competition, p.Annee, p.Rang, p.Description
    );
}
