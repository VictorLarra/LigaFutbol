using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using futbol_api.Models;

namespace futbol_api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PlayersController : ControllerBase
{
    private readonly AppDbContext _context;

    public PlayersController(AppDbContext context)
    {
        _context = context;
    }

    // GET ALL (via función Postgres)
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _context.players
            .FromSqlRaw("SELECT * FROM get_all_players()")
            .ToListAsync();

        return Ok(data);
    }

    // GET BY ID
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var player = await _context.players.FindAsync(id);
        if (player == null)
            return NotFound();

        return Ok(player);
    }

    // CREATE
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] player model)
    {
        _context.players.Add(model);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = model.id }, model);
    }

    // UPDATE
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] player model)
    {
        if (id != model.id)
            return BadRequest();

        _context.Entry(model).State = EntityState.Modified;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var p = await _context.players.FindAsync(id);
        if (p == null)
            return NotFound();

        _context.players.Remove(p);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
