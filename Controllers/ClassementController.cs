using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GuineaFootballClub.Api.Data;
using GuineaFootballClub.Api.Models;
using GuineaFootballClub.Api.DTOs;

namespace GuineaFootballClub.Api.Controllers;

[ApiController]
[Route("api/classement")]
public class ClassementController(AppDbContext db) : ControllerBase
{
    // GET /api/classement
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ClassementDto>>> GetAll(
        [FromQuery] string? competition = null,
        [FromQuery] string? categorie = null,
        [FromQuery] string? saison = null)
    {
        var query = db.Classements.Include(c => c.Club);

        IQueryable<ClassementEntree> filtered = query;

        if (!string.IsNullOrEmpty(competition))
            filtered = filtered.Where(c => c.Competition == competition);

        if (!string.IsNullOrEmpty(categorie) &&
            Enum.TryParse<Categorie>(categorie, ignoreCase: true, out var cat))
            filtered = filtered.Where(c => c.Categorie == cat);

        if (!string.IsNullOrEmpty(saison))
            filtered = filtered.Where(c => c.Saison == saison);

        var result = await filtered
            .OrderBy(c => c.Competition)
            .ThenBy(c => c.Position)
            .Select(c => ToDto(c))
            .ToListAsync();

        return Ok(result);
    }

    // GET /api/classement/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClassementDto>> GetById(int id)
    {
        var entry = await db.Classements.Include(c => c.Club).FirstOrDefaultAsync(c => c.Id == id);
        if (entry is null) return NotFound();
        return Ok(ToDto(entry));
    }

    // GET /api/classement/clubs/{clubId}
    [HttpGet("clubs/{clubId}")]
    public async Task<ActionResult<IEnumerable<ClassementDto>>> GetByClub(string clubId)
    {
        if (!await db.Clubs.AnyAsync(c => c.Id == clubId))
            return NotFound(new { message = $"Club '{clubId}' introuvable." });

        var result = await db.Classements
            .Include(c => c.Club)
            .Where(c => c.ClubId == clubId)
            .OrderByDescending(c => c.Saison)
            .Select(c => ToDto(c))
            .ToListAsync();

        return Ok(result);
    }

    // POST /api/classement/clubs/{clubId}
    [HttpPost("clubs/{clubId}")]
    public async Task<ActionResult<ClassementDto>> Create(string clubId, ClassementCreateDto dto)
    {
        if (!await db.Clubs.AnyAsync(c => c.Id == clubId))
            return NotFound(new { message = $"Club '{clubId}' introuvable." });

        var entry = new ClassementEntree
        {
            ClubId = clubId,
            Competition = dto.Competition,
            Categorie = dto.Categorie,
            Saison = dto.Saison,
            Position = dto.Position,
            Joues = dto.Joues,
            Victoires = dto.Victoires,
            Nuls = dto.Nuls,
            Defaites = dto.Defaites,
            ButsPour = dto.ButsPour,
            ButsContre = dto.ButsContre,
            Points = dto.Victoires * 3 + dto.Nuls
        };

        db.Classements.Add(entry);
        await db.SaveChangesAsync();
        await db.Entry(entry).Reference(e => e.Club).LoadAsync();

        return CreatedAtAction(nameof(GetById), new { id = entry.Id }, ToDto(entry));
    }

    // PUT /api/classement/{id}
    [HttpPut("{id:int}")]
    public async Task<ActionResult<ClassementDto>> Update(int id, ClassementUpdateDto dto)
    {
        var entry = await db.Classements.Include(c => c.Club).FirstOrDefaultAsync(c => c.Id == id);
        if (entry is null) return NotFound();

        entry.Competition = dto.Competition;
        entry.Categorie = dto.Categorie;
        entry.Saison = dto.Saison;
        entry.Position = dto.Position;
        entry.Joues = dto.Joues;
        entry.Victoires = dto.Victoires;
        entry.Nuls = dto.Nuls;
        entry.Defaites = dto.Defaites;
        entry.ButsPour = dto.ButsPour;
        entry.ButsContre = dto.ButsContre;
        entry.Points = dto.Victoires * 3 + dto.Nuls;

        await db.SaveChangesAsync();
        return Ok(ToDto(entry));
    }

    // DELETE /api/classement/{id}
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var entry = await db.Classements.FindAsync(id);
        if (entry is null) return NotFound();

        db.Classements.Remove(entry);
        await db.SaveChangesAsync();
        return NoContent();
    }

    private static ClassementDto ToDto(ClassementEntree c) => new(
        c.Id, c.ClubId,
        c.Club?.Nom ?? string.Empty,
        c.Club?.Logo ?? string.Empty,
        c.Club?.CouleurPrimaire ?? string.Empty,
        c.Competition, c.Categorie.ToString(), c.Saison,
        c.Position, c.Joues, c.Victoires, c.Nuls, c.Defaites,
        c.ButsPour, c.ButsContre,
        c.ButsPour - c.ButsContre,
        c.Points
    );
}
