using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AgentieTurism.Data;
using AgentieTurism.Models;

namespace AgentieTurism.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AngajatiController : ControllerBase
{
    private readonly AgentieTurismContext _context;

    public AngajatiController(AgentieTurismContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Obtine toti angajatii
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Angajat>>> GetAngajati()
    {
        return await _context.Angajati.ToListAsync();
    }

    /// <summary>
    /// Obtine un angajat dupa ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<Angajat>> GetAngajat(int id)
    {
        var angajat = await _context.Angajati.FindAsync(id);

        if (angajat == null)
        {
            return NotFound(new { message = "Angajatul nu a fost gasit" });
        }

        return angajat;
    }

    /// <summary>
    /// Creeaza un angajat nou
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Angajat>> CreateAngajat(Angajat angajat)
    {
        _context.Angajati.Add(angajat);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAngajat), new { id = angajat.IdAngajat }, angajat);
    }

    /// <summary>
    /// Actualizeaza un angajat existent
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAngajat(int id, Angajat angajat)
    {
        if (id != angajat.IdAngajat)
        {
            return BadRequest(new { message = "ID-ul nu corespunde" });
        }

        _context.Entry(angajat).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!AngajatExists(id))
            {
                return NotFound(new { message = "Angajatul nu a fost gasit" });
            }
            throw;
        }

        return NoContent();
    }

    /// <summary>
    /// Sterge un angajat
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAngajat(int id)
    {
        var angajat = await _context.Angajati.FindAsync(id);
        if (angajat == null)
        {
            return NotFound(new { message = "Angajatul nu a fost gasit" });
        }

        _context.Angajati.Remove(angajat);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>
    /// Filtreaza angajatii dupa functie
    /// </summary>
    [HttpGet("functie/{functie}")]
    public async Task<ActionResult<IEnumerable<Angajat>>> GetAngajatiByFunctie(string functie)
    {
        return await _context.Angajati
            .Where(a => a.Functie.ToLower().Contains(functie.ToLower()))
            .ToListAsync();
    }

    private bool AngajatExists(int id)
    {
        return _context.Angajati.Any(e => e.IdAngajat == id);
    }
}
