using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GuineaFootballClub.Api.Data;
using GuineaFootballClub.Api.Models;
using GuineaFootballClub.Api.DTOs;

namespace GuineaFootballClub.Api.Controllers;

[ApiController]
[Route("api/clubs/{clubId}/equipes")]
public class JoueursController(AppDbContext db) : ControllerBase
{
    // GET /api/clubs/{clubId}/equipes/{categorie}
    [HttpGet("{categorie}")]
    public async Task<ActionResult<IEnumerable<JoueurDto>>> GetByCategorie(string clubId, string categorie)
    {
        if (!await db.Clubs.AnyAsync(c => c.Id == clubId))
            return NotFound(new { message = $"Club '{clubId}' introuvable." });

        if (!Enum.TryParse<Categorie>(categorie, ignoreCase: true, out var cat))
            return BadRequest(new { message = "Catégorie invalide. Valeurs : Cadets, Juniors, Seniors." });

        var joueurs = await db.Joueurs
            .Where(j => j.ClubId == clubId && j.Categorie == cat)
            .OrderBy(j => j.Numero)
            .Select(j => ToDto(j))
            .ToListAsync();

        return Ok(joueurs);
    }

    // GET /api/clubs/{clubId}/equipes/{categorie}/joueurs/{id}
    [HttpGet("{categorie}/joueurs/{id:int}")]
    public async Task<ActionResult<JoueurDto>> GetById(string clubId, string categorie, int id)
    {
        if (!Enum.TryParse<Categorie>(categorie, ignoreCase: true, out var cat))
            return BadRequest(new { message = "Catégorie invalide." });

        var joueur = await db.Joueurs.FirstOrDefaultAsync(j =>
            j.Id == id && j.ClubId == clubId && j.Categorie == cat);

        if (joueur is null) return NotFound();
        return Ok(ToDto(joueur));
    }

    // POST /api/clubs/{clubId}/equipes/{categorie}/joueurs
    [HttpPost("{categorie}/joueurs")]
    public async Task<ActionResult<JoueurDto>> Create(string clubId, string categorie, JoueurCreateDto dto)
    {
        if (!await db.Clubs.AnyAsync(c => c.Id == clubId))
            return NotFound(new { message = $"Club '{clubId}' introuvable." });

        if (!Enum.TryParse<Categorie>(categorie, ignoreCase: true, out var cat))
            return BadRequest(new { message = "Catégorie invalide." });

        var joueur = new Joueur
        {
            ClubId = clubId,
            Numero = dto.Numero,
            Prenom = dto.Prenom,
            Nom = dto.Nom,
            DateNaissance = dto.DateNaissance,
            Poste = dto.Poste,
            Taille = dto.Taille,
            Categorie = cat
        };

        db.Joueurs.Add(joueur);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById),
            new { clubId, categorie, id = joueur.Id },
            ToDto(joueur));
    }

    // PUT /api/clubs/{clubId}/equipes/{categorie}/joueurs/{id}
    [HttpPut("{categorie}/joueurs/{id:int}")]
    public async Task<ActionResult<JoueurDto>> Update(string clubId, string categorie, int id, JoueurUpdateDto dto)
    {
        if (!Enum.TryParse<Categorie>(categorie, ignoreCase: true, out var cat))
            return BadRequest(new { message = "Catégorie invalide." });

        var joueur = await db.Joueurs.FirstOrDefaultAsync(j =>
            j.Id == id && j.ClubId == clubId && j.Categorie == cat);

        if (joueur is null) return NotFound();

        joueur.Numero = dto.Numero;
        joueur.Prenom = dto.Prenom;
        joueur.Nom = dto.Nom;
        joueur.DateNaissance = dto.DateNaissance;
        joueur.Poste = dto.Poste;
        joueur.Taille = dto.Taille;
        joueur.Categorie = dto.Categorie;

        await db.SaveChangesAsync();
        return Ok(ToDto(joueur));
    }

    // DELETE /api/clubs/{clubId}/equipes/{categorie}/joueurs/{id}
    [HttpDelete("{categorie}/joueurs/{id:int}")]
    public async Task<IActionResult> Delete(string clubId, string categorie, int id)
    {
        if (!Enum.TryParse<Categorie>(categorie, ignoreCase: true, out var cat))
            return BadRequest(new { message = "Catégorie invalide." });

        var joueur = await db.Joueurs.FirstOrDefaultAsync(j =>
            j.Id == id && j.ClubId == clubId && j.Categorie == cat);

        if (joueur is null) return NotFound();

        db.Joueurs.Remove(joueur);
        await db.SaveChangesAsync();
        return NoContent();
    }

    private static JoueurDto ToDto(Joueur j) => new(
        j.Id, j.Numero, j.Prenom, j.Nom,
        j.DateNaissance, j.Poste, j.Taille,
        j.Categorie.ToString(), j.ClubId
    );
}
