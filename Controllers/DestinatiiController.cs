using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AgentieTurism.Data;
using AgentieTurism.Models;

namespace AgentieTurism.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class DestinatiiController : ControllerBase
{
    private readonly AgentieTurismContext _context;

    public DestinatiiController(AgentieTurismContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Obtine toate destinatiile
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Destinatie>>> GetDestinatii()
    {
        return await _context.Destinatii.ToListAsync();
    }

    /// <summary>
    /// Obtine o destinatie dupa ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<Destinatie>> GetDestinatie(int id)
    {
        var destinatie = await _context.Destinatii.FindAsync(id);

        if (destinatie == null)
        {
            return NotFound(new { message = "Destinatia nu a fost gasita" });
        }

        return destinatie;
    }

    /// <summary>
    /// Creeaza o destinatie noua
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Destinatie>> CreateDestinatie(Destinatie destinatie)
    {
        _context.Destinatii.Add(destinatie);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetDestinatie), new { id = destinatie.IdDestinatie }, destinatie);
    }

    /// <summary>
    /// Actualizeaza o destinatie existenta
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateDestinatie(int id, Destinatie destinatie)
    {
        if (id != destinatie.IdDestinatie)
        {
            return BadRequest(new { message = "ID-ul nu corespunde" });
        }

        _context.Entry(destinatie).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!DestinatieExists(id))
            {
                return NotFound(new { message = "Destinatia nu a fost gasita" });
            }
            throw;
        }

        return NoContent();
    }

    /// <summary>
    /// Sterge o destinatie
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteDestinatie(int id)
    {
        var destinatie = await _context.Destinatii.FindAsync(id);
        if (destinatie == null)
        {
            return NotFound(new { message = "Destinatia nu a fost gasita" });
        }

        _context.Destinatii.Remove(destinatie);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>
    /// Filtreaza destinatiile dupa continent
    /// </summary>
    [HttpGet("continent/{continent}")]
    public async Task<ActionResult<IEnumerable<Destinatie>>> GetDestinatiiByContinent(string continent)
    {
        return await _context.Destinatii
            .Where(d => d.Continent != null && d.Continent.ToLower() == continent.ToLower())
            .ToListAsync();
    }

    private bool DestinatieExists(int id)
    {
        return _context.Destinatii.Any(e => e.IdDestinatie == id);
    }
}
