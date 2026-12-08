using Lokallagsportalen.Data;
using Lokallagsportalen.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Lokallagsportalen.Repositories;
using Lokallagsportalen.Models;

public class EventRepository : IEventRepository
{
    private readonly AppDbContext _context;
    public EventRepository(AppDbContext context)
    {
        _context = context;
    }
    public async Task<List<Event>> GetUpcomingAsync()
    {
        return await _context.Events
            .AsNoTracking()
            .Where(e => e.StartTime > DateTime.UtcNow)
            .OrderBy(e => e.StartTime)
            .Include(e => e.Lokallag)
            .ToListAsync();
    }
    
}