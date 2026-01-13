using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AgentieTurism.Data;
using AgentieTurism.Models;

namespace AgentieTurism.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class RezervariController : ControllerBase
{
    private readonly AgentieTurismContext _context;

    public RezervariController(AgentieTurismContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Obtine toate rezervarile
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Rezervare>>> GetRezervari()
    {
        return await _context.Rezervari
            .Include(r => r.Client)
            .Include(r => r.Pachet)
                .ThenInclude(p => p!.Destinatie)
            .Include(r => r.Angajat)
            .ToListAsync();
    }

    /// <summary>
    /// Obtine o rezervare dupa ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<Rezervare>> GetRezervare(int id)
    {
        var rezervare = await _context.Rezervari
            .Include(r => r.Client)
            .Include(r => r.Pachet)
                .ThenInclude(p => p!.Destinatie)
            .Include(r => r.Angajat)
            .Include(r => r.Plati)
            .FirstOrDefaultAsync(r => r.IdRezervare == id);

        if (rezervare == null)
        {
            return NotFound(new { message = "Rezervarea nu a fost gasita" });
        }

        return rezervare;
    }

    /// <summary>
    /// Creeaza o rezervare noua
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Rezervare>> CreateRezervare(Rezervare rezervare)
    {
        rezervare.DataRezervare = DateTime.UtcNow;
        _context.Rezervari.Add(rezervare);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetRezervare), new { id = rezervare.IdRezervare }, rezervare);
    }

    /// <summary>
    /// Actualizeaza o rezervare existenta
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateRezervare(int id, Rezervare rezervare)
    {
        if (id != rezervare.IdRezervare)
        {
            return BadRequest(new { message = "ID-ul nu corespunde" });
        }

        _context.Entry(rezervare).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!RezervareExists(id))
            {
                return NotFound(new { message = "Rezervarea nu a fost gasita" });
            }
            throw;
        }

        return NoContent();
    }

    /// <summary>
    /// Sterge o rezervare
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteRezervare(int id)
    {
        var rezervare = await _context.Rezervari.FindAsync(id);
        if (rezervare == null)
        {
            return NotFound(new { message = "Rezervarea nu a fost gasita" });
        }

        _context.Rezervari.Remove(rezervare);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>
    /// Filtreaza rezervarile dupa client
    /// </summary>
    [HttpGet("client/{idClient}")]
    public async Task<ActionResult<IEnumerable<Rezervare>>> GetRezervariByClient(int idClient)
    {
        return await _context.Rezervari
            .Include(r => r.Client)
            .Include(r => r.Pachet)
                .ThenInclude(p => p!.Destinatie)
            .Include(r => r.Angajat)
            .Where(r => r.IdClient == idClient)
            .ToListAsync();
    }

    /// <summary>
    /// Filtreaza rezervarile dupa status
    /// </summary>
    [HttpGet("status/{status}")]
    public async Task<ActionResult<IEnumerable<Rezervare>>> GetRezervariByStatus(string status)
    {
        return await _context.Rezervari
            .Include(r => r.Client)
            .Include(r => r.Pachet)
                .ThenInclude(p => p!.Destinatie)
            .Include(r => r.Angajat)
            .Where(r => r.Status.ToLower() == status.ToLower())
            .ToListAsync();
    }

    /// <summary>
    /// Actualizeaza statusul unei rezervari
    /// </summary>
    [HttpPatch("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] string status)
    {
        var rezervare = await _context.Rezervari.FindAsync(id);
        if (rezervare == null)
        {
            return NotFound(new { message = "Rezervarea nu a fost gasita" });
        }

        rezervare.Status = status;
        await _context.SaveChangesAsync();

        return Ok(new { message = "Status actualizat cu succes" });
    }

    private bool RezervareExists(int id)
    {
        return _context.Rezervari.Any(e => e.IdRezervare == id);
    }
}
