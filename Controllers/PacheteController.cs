using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AgentieTurism.Data;
using AgentieTurism.Models;

namespace AgentieTurism.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class PacheteController : ControllerBase
{
    private readonly AgentieTurismContext _context;

    public PacheteController(AgentieTurismContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Obtine toate pachetele turistice
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Pachet>>> GetPachete()
    {
        return await _context.Pachete
            .Include(p => p.Destinatie)
            .Include(p => p.Hotel)
            .Include(p => p.Transport)
            .ToListAsync();
    }

    /// <summary>
    /// Obtine un pachet dupa ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<Pachet>> GetPachet(int id)
    {
        var pachet = await _context.Pachete
            .Include(p => p.Destinatie)
            .Include(p => p.Hotel)
            .Include(p => p.Transport)
            .FirstOrDefaultAsync(p => p.IdPachet == id);

        if (pachet == null)
        {
            return NotFound(new { message = "Pachetul nu a fost gasit" });
        }

        return pachet;
    }

    /// <summary>
    /// Creeaza un pachet nou
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Pachet>> CreatePachet(Pachet pachet)
    {
        _context.Pachete.Add(pachet);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetPachet), new { id = pachet.IdPachet }, pachet);
    }

    /// <summary>
    /// Actualizeaza un pachet existent
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdatePachet(int id, Pachet pachet)
    {
        if (id != pachet.IdPachet)
        {
            return BadRequest(new { message = "ID-ul nu corespunde" });
        }

        _context.Entry(pachet).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!PachetExists(id))
            {
                return NotFound(new { message = "Pachetul nu a fost gasit" });
            }
            throw;
        }

        return NoContent();
    }

    /// <summary>
    /// Sterge un pachet
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePachet(int id)
    {
        var pachet = await _context.Pachete.FindAsync(id);
        if (pachet == null)
        {
            return NotFound(new { message = "Pachetul nu a fost gasit" });
        }

        _context.Pachete.Remove(pachet);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>
    /// Filtreaza pachetele dupa tip
    /// </summary>
    [HttpGet("tip/{tip}")]
    public async Task<ActionResult<IEnumerable<Pachet>>> GetPacheteByTip(string tip)
    {
        return await _context.Pachete
            .Include(p => p.Destinatie)
            .Include(p => p.Hotel)
            .Include(p => p.Transport)
            .Where(p => p.TipPachet != null && p.TipPachet.ToLower().Contains(tip.ToLower()))
            .ToListAsync();
    }

    /// <summary>
    /// Filtreaza pachetele dupa destinatie
    /// </summary>
    [HttpGet("destinatie/{idDestinatie}")]
    public async Task<ActionResult<IEnumerable<Pachet>>> GetPacheteByDestinatie(int idDestinatie)
    {
        return await _context.Pachete
            .Include(p => p.Destinatie)
            .Include(p => p.Hotel)
            .Include(p => p.Transport)
            .Where(p => p.IdDestinatie == idDestinatie)
            .ToListAsync();
    }

    /// <summary>
    /// Filtreaza pachetele dupa pret maxim
    /// </summary>
    [HttpGet("pret-max/{pretMax}")]
    public async Task<ActionResult<IEnumerable<Pachet>>> GetPacheteByPretMax(decimal pretMax)
    {
        return await _context.Pachete
            .Include(p => p.Destinatie)
            .Include(p => p.Hotel)
            .Include(p => p.Transport)
            .Where(p => p.PretTotal <= pretMax)
            .OrderBy(p => p.PretTotal)
            .ToListAsync();
    }

    private bool PachetExists(int id)
    {
        return _context.Pachete.Any(e => e.IdPachet == id);
    }
}
