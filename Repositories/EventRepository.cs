using Lokallagsportalen.Data;
using Lokallagsportalen.Models.DTOs;
using Lokallagsportalen.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Lokallagsportalen.Repositories;

public class EventRepository(AppDbContext db) : IEventRepository
{
    public Task<List<EventDto>> GetAllEvents() =>
        db.Events
            .AsNoTracking()
            .OrderBy(e => e.StartTime)
            .Select(e => new EventDto(
                e.Id, e.Name, e.Description, e.Location,
                e.StartTime, e.EndTime, e.RegisterDeadline,
                e.Capacity, e.AgeLimit, e.LokallagId))
            .ToListAsync();
}
