using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AgentieTurism.Data;
using AgentieTurism.Models;

namespace AgentieTurism.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class TransportController : ControllerBase
{
    private readonly AgentieTurismContext _context;

    public TransportController(AgentieTurismContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Obtine toate mijloacele de transport
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Transport>>> GetTransporturi()
    {
        return await _context.Transporturi.ToListAsync();
    }

    /// <summary>
    /// Obtine un transport dupa ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<Transport>> GetTransport(int id)
    {
        var transport = await _context.Transporturi.FindAsync(id);

        if (transport == null)
        {
            return NotFound(new { message = "Transportul nu a fost gasit" });
        }

        return transport;
    }

    /// <summary>
    /// Creeaza un transport nou
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Transport>> CreateTransport(Transport transport)
    {
        _context.Transporturi.Add(transport);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetTransport), new { id = transport.IdTransport }, transport);
    }

    /// <summary>
    /// Actualizeaza un transport existent
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTransport(int id, Transport transport)
    {
        if (id != transport.IdTransport)
        {
            return BadRequest(new { message = "ID-ul nu corespunde" });
        }

        _context.Entry(transport).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!TransportExists(id))
            {
                return NotFound(new { message = "Transportul nu a fost gasit" });
            }
            throw;
        }

        return NoContent();
    }

    /// <summary>
    /// Sterge un transport
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTransport(int id)
    {
        var transport = await _context.Transporturi.FindAsync(id);
        if (transport == null)
        {
            return NotFound(new { message = "Transportul nu a fost gasit" });
        }

        _context.Transporturi.Remove(transport);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>
    /// Filtreaza transporturile dupa tip
    /// </summary>
    [HttpGet("tip/{tip}")]
    public async Task<ActionResult<IEnumerable<Transport>>> GetTransporturiByTip(string tip)
    {
        return await _context.Transporturi
            .Where(t => t.TipTransport.ToLower() == tip.ToLower())
            .ToListAsync();
    }

    private bool TransportExists(int id)
    {
        return _context.Transporturi.Any(e => e.IdTransport == id);
    }
}
