using Microsoft.EntityFrameworkCore;
using futbol_api.Models;

namespace futbol_api.Services;

public class PlayerService
{
    private readonly AppDbContext _context;

    public PlayerService(AppDbContext context)
    {
        _context = context;
    }

    public Task<List<player>> GetAll() =>
        _context.players.FromSqlRaw("SELECT * FROM get_all_players()").ToListAsync();

    public Task<player?> GetById(int id) =>
        _context.players.FindAsync(id).AsTask();

    public async Task<player> Create(player p)
    {
        _context.players.Add(p);
        await _context.SaveChangesAsync();
        return p;
    }

    public async Task Update(player p)
    {
        _context.Entry(p).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    public async Task Delete(int id)
    {
        var player = await _context.players.FindAsync(id);
        if (player != null)
        {
            _context.players.Remove(player);
            await _context.SaveChangesAsync();
        }
    }

    public async Task AsignarEquipo(int v1, int v2)
    {
        throw new NotImplementedException();
    }
}
