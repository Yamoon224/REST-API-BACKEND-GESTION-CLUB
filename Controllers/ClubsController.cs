using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GuineaFootballClub.Api.Data;
using GuineaFootballClub.Api.Models;
using GuineaFootballClub.Api.DTOs;

namespace GuineaFootballClub.Api.Controllers;

[ApiController]
[Route("api/clubs")]
public class ClubsController(AppDbContext db) : ControllerBase
{
    // GET /api/clubs
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ClubDto>>> GetAll()
    {
        var clubs = await db.Clubs
            .Include(c => c.Stats)
            .ToListAsync();

        return Ok(clubs.Select(ToDto));
    }

    // GET /api/clubs/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<ClubDto>> GetById(string id)
    {
        var club = await db.Clubs
            .Include(c => c.Stats)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (club is null) return NotFound();
        return Ok(ToDto(club));
    }

    // POST /api/clubs
    [HttpPost]
    public async Task<ActionResult<ClubDto>> Create(ClubCreateDto dto)
    {
        if (await db.Clubs.AnyAsync(c => c.Id == dto.Id))
            return Conflict(new { message = $"Un club avec l'id '{dto.Id}' existe déjà." });

        var club = new Club
        {
            Id = dto.Id,
            Nom = dto.Nom,
            Acronyme = dto.Acronyme,
            Fondation = dto.Fondation,
            Ville = dto.Ville,
            Description = dto.Description,
            Logo = dto.Logo,
            Hero = dto.Hero,
            CouleurPrimaire = dto.CouleurPrimaire,
            CouleurSecondaire = dto.CouleurSecondaire
        };

        db.Clubs.Add(club);
        await db.SaveChangesAsync();

        var created = await db.Clubs.Include(c => c.Stats).FirstAsync(c => c.Id == club.Id);
        return CreatedAtAction(nameof(GetById), new { id = club.Id }, ToDto(created));
    }

    // PUT /api/clubs/{id}
    [HttpPut("{id}")]
    public async Task<ActionResult<ClubDto>> Update(string id, ClubUpdateDto dto)
    {
        var club = await db.Clubs.Include(c => c.Stats).FirstOrDefaultAsync(c => c.Id == id);
        if (club is null) return NotFound();

        club.Nom = dto.Nom;
        club.Acronyme = dto.Acronyme;
        club.Fondation = dto.Fondation;
        club.Ville = dto.Ville;
        club.Description = dto.Description;
        club.Logo = dto.Logo;
        club.Hero = dto.Hero;
        club.CouleurPrimaire = dto.CouleurPrimaire;
        club.CouleurSecondaire = dto.CouleurSecondaire;

        await db.SaveChangesAsync();
        return Ok(ToDto(club));
    }

    // DELETE /api/clubs/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var club = await db.Clubs.FindAsync(id);
        if (club is null) return NotFound();

        db.Clubs.Remove(club);
        await db.SaveChangesAsync();
        return NoContent();
    }

    // GET /api/clubs/{clubId}/stats
    [HttpGet("{clubId}/stats")]
    public async Task<ActionResult<IEnumerable<StatDto>>> GetStats(string clubId)
    {
        if (!await db.Clubs.AnyAsync(c => c.Id == clubId)) return NotFound();

        var stats = await db.ClubStats
            .Where(s => s.ClubId == clubId)
            .Select(s => new StatDto(s.Label, s.Value))
            .ToListAsync();

        return Ok(stats);
    }

    // POST /api/clubs/{clubId}/stats
    [HttpPost("{clubId}/stats")]
    public async Task<IActionResult> AddStat(string clubId, StatDto dto)
    {
        if (!await db.Clubs.AnyAsync(c => c.Id == clubId)) return NotFound();

        db.ClubStats.Add(new ClubStat { ClubId = clubId, Label = dto.Label, Value = dto.Value });
        await db.SaveChangesAsync();
        return NoContent();
    }

    private static ClubDto ToDto(Club c) => new(
        c.Id, c.Nom, c.Acronyme, c.Fondation, c.Ville,
        c.Description, c.Logo, c.Hero, c.CouleurPrimaire, c.CouleurSecondaire,
        c.Stats.Select(s => new StatDto(s.Label, s.Value)).ToList()
    );
}
