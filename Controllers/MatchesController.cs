using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using futbol_api.Models;

namespace futbol_api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MatchesController : ControllerBase
{
    private readonly AppDbContext _context;

    public MatchesController(AppDbContext context)
    {
        _context = context;
    }

    // GET ALL (por función en Postgres)
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _context.matches
            .FromSqlRaw("SELECT * FROM get_all_matches()")
            .ToListAsync();

        return Ok(data);
    }

    // GET BY ID
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var match = await _context.matches.FindAsync(id);
        if (match == null)
            return NotFound();

        return Ok(match);
    }

    // CREATE
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] match model)
    {
        _context.matches.Add(model);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = model.id }, model);
    }

    // UPDATE
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] match model)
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
        var m = await _context.matches.FindAsync(id);
        if (m == null)
            return NotFound();

        _context.matches.Remove(m);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
