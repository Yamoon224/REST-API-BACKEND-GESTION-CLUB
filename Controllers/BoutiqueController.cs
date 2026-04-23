using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GuineaFootballClub.Api.Data;
using GuineaFootballClub.Api.Models;
using GuineaFootballClub.Api.DTOs;

namespace GuineaFootballClub.Api.Controllers;

[ApiController]
public class BoutiqueController(AppDbContext db) : ControllerBase
{
    // GET /api/clubs/{clubId}/boutique/produits
    [HttpGet("api/clubs/{clubId}/boutique/produits")]
    public async Task<ActionResult<IEnumerable<ProduitDto>>> GetByClub(
        string clubId,
        [FromQuery] string? categorie = null,
        [FromQuery] bool? enSolde = null,
        [FromQuery] bool? nouveau = null)
    {
        if (!await db.Clubs.AnyAsync(c => c.Id == clubId))
            return NotFound(new { message = $"Club '{clubId}' introuvable." });

        var query = db.Produits.Where(p => p.ClubId == clubId);

        if (!string.IsNullOrEmpty(categorie) &&
            Enum.TryParse<CategorieProduit>(categorie, ignoreCase: true, out var cat))
            query = query.Where(p => p.Categorie == cat);

        if (enSolde.HasValue)
            query = query.Where(p => p.EstEnSolde == enSolde.Value);

        if (nouveau.HasValue)
            query = query.Where(p => p.EstNouveau == nouveau.Value);

        var produits = await query.Select(p => ToDto(p)).ToListAsync();
        return Ok(produits);
    }

    // GET /api/boutique/produits/{id}
    [HttpGet("api/boutique/produits/{id:int}")]
    public async Task<ActionResult<ProduitDto>> GetById(int id)
    {
        var produit = await db.Produits.FindAsync(id);
        if (produit is null) return NotFound();
        return Ok(ToDto(produit));
    }

    // POST /api/clubs/{clubId}/boutique/produits
    [HttpPost("api/clubs/{clubId}/boutique/produits")]
    public async Task<ActionResult<ProduitDto>> Create(string clubId, ProduitCreateDto dto)
    {
        if (!await db.Clubs.AnyAsync(c => c.Id == clubId))
            return NotFound(new { message = $"Club '{clubId}' introuvable." });

        var produit = new Produit
        {
            ClubId = clubId,
            NomFr = dto.NomFr,
            NomEn = dto.NomEn,
            Categorie = dto.Categorie,
            Prix = dto.Prix,
            Image = dto.Image,
            EstNouveau = dto.EstNouveau,
            EstEnSolde = dto.EstEnSolde,
            AncienPrix = dto.AncienPrix,
            Stock = dto.Stock
        };

        db.Produits.Add(produit);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = produit.Id }, ToDto(produit));
    }

    // PUT /api/boutique/produits/{id}
    [HttpPut("api/boutique/produits/{id:int}")]
    public async Task<ActionResult<ProduitDto>> Update(int id, ProduitUpdateDto dto)
    {
        var produit = await db.Produits.FindAsync(id);
        if (produit is null) return NotFound();

        produit.NomFr = dto.NomFr;
        produit.NomEn = dto.NomEn;
        produit.Categorie = dto.Categorie;
        produit.Prix = dto.Prix;
        produit.Image = dto.Image;
        produit.EstNouveau = dto.EstNouveau;
        produit.EstEnSolde = dto.EstEnSolde;
        produit.AncienPrix = dto.AncienPrix;
        produit.Note = dto.Note;
        produit.NombreAvis = dto.NombreAvis;
        produit.Stock = dto.Stock;

        await db.SaveChangesAsync();
        return Ok(ToDto(produit));
    }

    // DELETE /api/boutique/produits/{id}
    [HttpDelete("api/boutique/produits/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var produit = await db.Produits.FindAsync(id);
        if (produit is null) return NotFound();

        db.Produits.Remove(produit);
        await db.SaveChangesAsync();
        return NoContent();
    }

    private static ProduitDto ToDto(Produit p) => new(
        p.Id, p.ClubId, p.NomFr, p.NomEn,
        p.Categorie.ToString(), p.Prix, p.Image,
        p.EstNouveau, p.EstEnSolde, p.AncienPrix,
        p.Note, p.NombreAvis, p.Stock
    );
}
