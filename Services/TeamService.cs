using Microsoft.EntityFrameworkCore;
using futbol_api.Models;

namespace futbol_api.Services;

public class TeamService
{
    private readonly AppDbContext _context;

    public TeamService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<team>> GetAll()
    {
        return await _context.teams
            .FromSqlRaw("SELECT * FROM get_all_teams()")
            .ToListAsync();
    }

    public async Task<team?> GetById(int id)
    {
        return await _context.teams.FindAsync(id);
    }

    public async Task<team> Create(team t)
    {
        _context.teams.Add(t);
        await _context.SaveChangesAsync();
        return t;
    }

    public async Task Update(team t)
    {
        _context.Entry(t).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    public async Task Delete(int id)
    {
        var team = await _context.teams.FindAsync(id);
        if (team != null)
        {
            _context.teams.Remove(team);
            await _context.SaveChangesAsync();
        }
    }
}
