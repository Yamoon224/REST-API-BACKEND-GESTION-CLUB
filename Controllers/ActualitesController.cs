using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GuineaFootballClub.Api.Data;
using GuineaFootballClub.Api.Models;
using GuineaFootballClub.Api.DTOs;

namespace GuineaFootballClub.Api.Controllers;

[ApiController]
public class ActualitesController(AppDbContext db) : ControllerBase
{
    // GET /api/clubs/{clubId}/actualites
    [HttpGet("api/clubs/{clubId}/actualites")]
    public async Task<ActionResult<IEnumerable<ActualiteDto>>> GetByClub(
        string clubId,
        [FromQuery] string? categorie = null,
        [FromQuery] bool? publie = null)
    {
        if (!await db.Clubs.AnyAsync(c => c.Id == clubId))
            return NotFound(new { message = $"Club '{clubId}' introuvable." });

        var query = db.Actualites.Where(a => a.ClubId == clubId);

        if (!string.IsNullOrEmpty(categorie))
            query = query.Where(a => a.CategorieArticle == categorie);

        if (publie.HasValue)
            query = query.Where(a => a.EstPublie == publie.Value);

        var actualites = await query
            .OrderByDescending(a => a.DatePublication)
            .Select(a => ToDto(a))
            .ToListAsync();

        return Ok(actualites);
    }

    // POST /api/clubs/{clubId}/actualites
    [HttpPost("api/clubs/{clubId}/actualites")]
    public async Task<ActionResult<ActualiteDto>> Create(string clubId, ActualiteCreateDto dto)
    {
        if (!await db.Clubs.AnyAsync(c => c.Id == clubId))
            return NotFound(new { message = $"Club '{clubId}' introuvable." });

        var article = new Actualite
        {
            ClubId = clubId,
            Titre = dto.Titre,
            Contenu = dto.Contenu,
            Image = dto.Image,
            CategorieArticle = dto.CategorieArticle,
            DatePublication = DateTime.UtcNow,
            EstPublie = true
        };

        db.Actualites.Add(article);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = article.Id }, ToDto(article));
    }

    // GET /api/actualites/{id}
    [HttpGet("api/actualites/{id:int}")]
    public async Task<ActionResult<ActualiteDto>> GetById(int id)
    {
        var article = await db.Actualites.FindAsync(id);
        if (article is null) return NotFound();
        return Ok(ToDto(article));
    }

    // PUT /api/actualites/{id}
    [HttpPut("api/actualites/{id:int}")]
    public async Task<ActionResult<ActualiteDto>> Update(int id, ActualiteUpdateDto dto)
    {
        var article = await db.Actualites.FindAsync(id);
        if (article is null) return NotFound();

        article.Titre = dto.Titre;
        article.Contenu = dto.Contenu;
        article.Image = dto.Image;
        article.CategorieArticle = dto.CategorieArticle;
        article.EstPublie = dto.EstPublie;

        await db.SaveChangesAsync();
        return Ok(ToDto(article));
    }

    // DELETE /api/actualites/{id}
    [HttpDelete("api/actualites/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var article = await db.Actualites.FindAsync(id);
        if (article is null) return NotFound();

        db.Actualites.Remove(article);
        await db.SaveChangesAsync();
        return NoContent();
    }

    private static ActualiteDto ToDto(Actualite a) => new(
        a.Id, a.ClubId, a.Titre, a.Contenu,
        a.Image, a.DatePublication,
        a.CategorieArticle, a.EstPublie
    );
}
