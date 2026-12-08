using Lokallagsportalen.DTOs;
using Lokallagsportalen.Repositories.Interfaces;
using Lokallagsportalen.Services.Interfaces;

namespace Lokallagsportalen.Services;

public class EventService : IEventService
{
    private readonly IEventRepository _eventRepository;
    
    public EventService(IEventRepository eventRepository)
    {
        _eventRepository = eventRepository;
    }

    public async Task<List<EventSummaryDto>> GetUpcomingAsync()
    {
        var events = await _eventRepository.GetUpcomingAsync();

        return events.Select(e => new EventSummaryDto
        {
            Id = e.Id,
            Name = e.Name,
            Location = e.Location,
            LokallagName = e.Lokallag.Name,
            StartTime = e.StartTime,
            EndTime = e.EndTime,
            Capacity = e.Capacity,
            AgeLimit = e.AgeLimit,
            
        }).ToList();
    }

}