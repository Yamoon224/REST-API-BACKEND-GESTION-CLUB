using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GuineaFootballClub.Api.Data;
using GuineaFootballClub.Api.Models;
using GuineaFootballClub.Api.DTOs;

namespace GuineaFootballClub.Api.Controllers;

[ApiController]
public class PhotosController(AppDbContext db) : ControllerBase
{
    // GET /api/clubs/{clubId}/photos
    [HttpGet("api/clubs/{clubId}/photos")]
    public async Task<ActionResult<IEnumerable<PhotoDto>>> GetByClub(
        string clubId,
        [FromQuery] string? categorie = null)
    {
        if (!await db.Clubs.AnyAsync(c => c.Id == clubId))
            return NotFound(new { message = $"Club '{clubId}' introuvable." });

        var query = db.Photos.Where(p => p.ClubId == clubId);

        if (!string.IsNullOrEmpty(categorie))
            query = query.Where(p => p.CategoriePhoto == categorie);

        var photos = await query
            .OrderByDescending(p => p.DatePublication)
            .Select(p => ToDto(p))
            .ToListAsync();

        return Ok(photos);
    }

    // GET /api/photos/{id}
    [HttpGet("api/photos/{id:int}")]
    public async Task<ActionResult<PhotoDto>> GetById(int id)
    {
        var photo = await db.Photos.FindAsync(id);
        if (photo is null) return NotFound();
        return Ok(ToDto(photo));
    }

    // POST /api/clubs/{clubId}/photos
    [HttpPost("api/clubs/{clubId}/photos")]
    public async Task<ActionResult<PhotoDto>> Create(string clubId, PhotoCreateDto dto)
    {
        if (!await db.Clubs.AnyAsync(c => c.Id == clubId))
            return NotFound(new { message = $"Club '{clubId}' introuvable." });

        var photo = new Photo
        {
            ClubId = clubId,
            Url = dto.Url,
            Legende = dto.Legende,
            DatePublication = DateTime.UtcNow,
            CategoriePhoto = dto.CategoriePhoto
        };

        db.Photos.Add(photo);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = photo.Id }, ToDto(photo));
    }

    // PUT /api/photos/{id}
    [HttpPut("api/photos/{id:int}")]
    public async Task<ActionResult<PhotoDto>> Update(int id, PhotoCreateDto dto)
    {
        var photo = await db.Photos.FindAsync(id);
        if (photo is null) return NotFound();

        photo.Url = dto.Url;
        photo.Legende = dto.Legende;
        photo.CategoriePhoto = dto.CategoriePhoto;

        await db.SaveChangesAsync();
        return Ok(ToDto(photo));
    }

    // DELETE /api/photos/{id}
    [HttpDelete("api/photos/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var photo = await db.Photos.FindAsync(id);
        if (photo is null) return NotFound();

        db.Photos.Remove(photo);
        await db.SaveChangesAsync();
        return NoContent();
    }

    private static PhotoDto ToDto(Photo p) => new(
        p.Id, p.ClubId, p.Url, p.Legende, p.DatePublication, p.CategoriePhoto
    );
}
