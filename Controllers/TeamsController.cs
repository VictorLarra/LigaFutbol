using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;    
using futbol_api.Models;

namespace futbol_api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TeamsController : ControllerBase
{
    private readonly AppDbContext _context;

    public TeamsController(AppDbContext context)
    {
        _context = context;
    }

    // GET ALL (Por función de Postgres)
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _context.teams
            .FromSqlRaw("SELECT * FROM get_all_teams()")
            .ToListAsync();

        return Ok(data);
    }

    // GET BY ID
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var team = await _context.teams.FindAsync(id);

        if (team == null)
            return NotFound();

        return Ok(team);
    }

    // CREATE
    [HttpPost]
    [Route("")]
    public async Task<IActionResult> Post([FromBody] team model)
    {

        if (!ModelState.IsValid)
{
    return BadRequest(ModelState);
}

        _context.teams.Add(model);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = model.id }, model);
    }

    // UPDATE
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] team model)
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
        var team = await _context.teams.FindAsync(id);
        if (team == null)
            return NotFound();

        _context.teams.Remove(team);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
