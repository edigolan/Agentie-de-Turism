using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AgentieTurism.Data;
using AgentieTurism.Models;

namespace AgentieTurism.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class HoteluriController : ControllerBase
{
    private readonly AgentieTurismContext _context;

    public HoteluriController(AgentieTurismContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Obtine toate hotelurile
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Hotel>>> GetHoteluri()
    {
        return await _context.Hoteluri
            .Include(h => h.Destinatie)
            .ToListAsync();
    }

    /// <summary>
    /// Obtine un hotel dupa ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<Hotel>> GetHotel(int id)
    {
        var hotel = await _context.Hoteluri
            .Include(h => h.Destinatie)
            .FirstOrDefaultAsync(h => h.IdHotel == id);

        if (hotel == null)
        {
            return NotFound(new { message = "Hotelul nu a fost gasit" });
        }

        return hotel;
    }

    /// <summary>
    /// Creeaza un hotel nou
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Hotel>> CreateHotel(Hotel hotel)
    {
        _context.Hoteluri.Add(hotel);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetHotel), new { id = hotel.IdHotel }, hotel);
    }

    /// <summary>
    /// Actualizeaza un hotel existent
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateHotel(int id, Hotel hotel)
    {
        if (id != hotel.IdHotel)
        {
            return BadRequest(new { message = "ID-ul nu corespunde" });
        }

        _context.Entry(hotel).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!HotelExists(id))
            {
                return NotFound(new { message = "Hotelul nu a fost gasit" });
            }
            throw;
        }

        return NoContent();
    }

    /// <summary>
    /// Sterge un hotel
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteHotel(int id)
    {
        var hotel = await _context.Hoteluri.FindAsync(id);
        if (hotel == null)
        {
            return NotFound(new { message = "Hotelul nu a fost gasit" });
        }

        _context.Hoteluri.Remove(hotel);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>
    /// Filtreaza hotelurile dupa numarul de stele
    /// </summary>
    [HttpGet("stele/{nrStele}")]
    public async Task<ActionResult<IEnumerable<Hotel>>> GetHoteluriByStele(int nrStele)
    {
        return await _context.Hoteluri
            .Include(h => h.Destinatie)
            .Where(h => h.NrStele == nrStele)
            .ToListAsync();
    }

    /// <summary>
    /// Filtreaza hotelurile dupa destinatie
    /// </summary>
    [HttpGet("destinatie/{idDestinatie}")]
    public async Task<ActionResult<IEnumerable<Hotel>>> GetHoteluriByDestinatie(int idDestinatie)
    {
        return await _context.Hoteluri
            .Include(h => h.Destinatie)
            .Where(h => h.IdDestinatie == idDestinatie)
            .ToListAsync();
    }

    private bool HotelExists(int id)
    {
        return _context.Hoteluri.Any(e => e.IdHotel == id);
    }
}
