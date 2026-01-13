using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AgentieTurism.Data;
using AgentieTurism.Models;

namespace AgentieTurism.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ClientiController : ControllerBase
{
    private readonly AgentieTurismContext _context;

    public ClientiController(AgentieTurismContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Obtine toti clientii
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Client>>> GetClienti()
    {
        return await _context.Clienti.ToListAsync();
    }

    /// <summary>
    /// Obtine un client dupa ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<Client>> GetClient(int id)
    {
        var client = await _context.Clienti.FindAsync(id);

        if (client == null)
        {
            return NotFound(new { message = "Clientul nu a fost gasit" });
        }

        return client;
    }

    /// <summary>
    /// Creeaza un client nou
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Client>> CreateClient(Client client)
    {
        _context.Clienti.Add(client);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetClient), new { id = client.IdClient }, client);
    }

    /// <summary>
    /// Actualizeaza un client existent
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateClient(int id, Client client)
    {
        if (id != client.IdClient)
        {
            return BadRequest(new { message = "ID-ul nu corespunde" });
        }

        _context.Entry(client).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!ClientExists(id))
            {
                return NotFound(new { message = "Clientul nu a fost gasit" });
            }
            throw;
        }

        return NoContent();
    }

    /// <summary>
    /// Sterge un client
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteClient(int id)
    {
        var client = await _context.Clienti.FindAsync(id);
        if (client == null)
        {
            return NotFound(new { message = "Clientul nu a fost gasit" });
        }

        _context.Clienti.Remove(client);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>
    /// Cauta clienti dupa nume
    /// </summary>
    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<Client>>> SearchClienti([FromQuery] string nume)
    {
        return await _context.Clienti
            .Where(c => c.Nume.ToLower().Contains(nume.ToLower()) ||
                        c.Prenume.ToLower().Contains(nume.ToLower()))
            .ToListAsync();
    }

    private bool ClientExists(int id)
    {
        return _context.Clienti.Any(e => e.IdClient == id);
    }
}
