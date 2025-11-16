using Microsoft.EntityFrameworkCore;
using futbol_api.Models;

namespace futbol_api.Services;

public class MatchService
{
    private readonly AppDbContext _context;

    public MatchService(AppDbContext context)
    {
        _context = context;
    }

    public Task<List<match>> GetAll() =>
        _context.matches.FromSqlRaw("SELECT * FROM get_all_matches()").ToListAsync();

    public Task<match?> GetById(int id) =>
        _context.matches.FindAsync(id).AsTask();

    public async Task<match> Create(match m)
    {
        _context.matches.Add(m);
        await _context.SaveChangesAsync();
        return m;
    }

    public async Task Update(match m)
    {
        _context.Entry(m).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    public async Task Delete(int id)
    {
        var match = await _context.matches.FindAsync(id);
        if (match != null)
        {
            _context.matches.Remove(match);
            await _context.SaveChangesAsync();
        }
    }
}
