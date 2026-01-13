using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AgentieTurism.Data;
using AgentieTurism.Models;

namespace AgentieTurism.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class PlatiController : ControllerBase
{
    private readonly AgentieTurismContext _context;

    public PlatiController(AgentieTurismContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Obtine toate platile
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Plata>>> GetPlati()
    {
        return await _context.Plati
            .Include(p => p.Rezervare)
                .ThenInclude(r => r!.Client)
            .ToListAsync();
    }

    /// <summary>
    /// Obtine o plata dupa ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<Plata>> GetPlata(int id)
    {
        var plata = await _context.Plati
            .Include(p => p.Rezervare)
                .ThenInclude(r => r!.Client)
            .FirstOrDefaultAsync(p => p.IdPlata == id);

        if (plata == null)
        {
            return NotFound(new { message = "Plata nu a fost gasita" });
        }

        return plata;
    }

    /// <summary>
    /// Creeaza o plata noua
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Plata>> CreatePlata(Plata plata)
    {
        plata.DataPlata = DateTime.UtcNow;
        _context.Plati.Add(plata);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetPlata), new { id = plata.IdPlata }, plata);
    }

    /// <summary>
    /// Actualizeaza o plata existenta
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdatePlata(int id, Plata plata)
    {
        if (id != plata.IdPlata)
        {
            return BadRequest(new { message = "ID-ul nu corespunde" });
        }

        _context.Entry(plata).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!PlataExists(id))
            {
                return NotFound(new { message = "Plata nu a fost gasita" });
            }
            throw;
        }

        return NoContent();
    }

    /// <summary>
    /// Sterge o plata
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePlata(int id)
    {
        var plata = await _context.Plati.FindAsync(id);
        if (plata == null)
        {
            return NotFound(new { message = "Plata nu a fost gasita" });
        }

        _context.Plati.Remove(plata);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>
    /// Filtreaza platile dupa rezervare
    /// </summary>
    [HttpGet("rezervare/{idRezervare}")]
    public async Task<ActionResult<IEnumerable<Plata>>> GetPlatiByRezervare(int idRezervare)
    {
        return await _context.Plati
            .Where(p => p.IdRezervare == idRezervare)
            .ToListAsync();
    }

    /// <summary>
    /// Filtreaza platile dupa metoda de plata
    /// </summary>
    [HttpGet("metoda/{metoda}")]
    public async Task<ActionResult<IEnumerable<Plata>>> GetPlatiByMetoda(string metoda)
    {
        return await _context.Plati
            .Include(p => p.Rezervare)
            .Where(p => p.MetodaPlata.ToLower() == metoda.ToLower())
            .ToListAsync();
    }

    /// <summary>
    /// Obtine totalul platit pentru o rezervare
    /// </summary>
    [HttpGet("rezervare/{idRezervare}/total")]
    public async Task<ActionResult<object>> GetTotalPlatitRezervare(int idRezervare)
    {
        var total = await _context.Plati
            .Where(p => p.IdRezervare == idRezervare)
            .SumAsync(p => p.Suma);

        return Ok(new { idRezervare, totalPlatit = total });
    }

    private bool PlataExists(int id)
    {
        return _context.Plati.Any(e => e.IdPlata == id);
    }
}
