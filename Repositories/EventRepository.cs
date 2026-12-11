using Lokallagsportalen.Data;
using Lokallagsportalen.Models;
using Lokallagsportalen.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Lokallagsportalen.Repositories;

public class EventRepository : IEventRepository
{

    private readonly AppDbContext _context;

    public EventRepository(AppDbContext context)
    {
        _context = context;
    }
    
    // Henter alle kommende arrangementer, sortert etter starttid.
    public async Task<List<Event>> GetUpcomingAsync()
    {
        return await _context.Events
            .AsNoTracking()
            .Where(e => e.StartTime > DateTime.UtcNow)
            .OrderBy(e => e.StartTime)
            .Include(e => e.Lokallag)
            .ToListAsync();
    }
    
    public async Task<Event?> GetByIdAsync(int id)
    {
        return await _context.Events
            .AsNoTracking()
            .Include(e => e.Lokallag)
            .ThenInclude(l => l.Parish)
            .ThenInclude(p => p.City)
            .Where(e => e.Id == id)
            .FirstOrDefaultAsync();
        // hent første den finner, hvis ikke null
    }
}