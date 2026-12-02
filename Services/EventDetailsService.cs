using Lokallagsportalen.Exceptions;
using Lokallagsportalen.Models.DTOs;
using Lokallagsportalen.Repositories.Interfaces;
using Lokallagsportalen.Services.Interfaces;

namespace Lokallagsportalen.Services;

public class EventDetailsService : IEventDetailsService
{
    private readonly IEventRepository _eventRepository;
    public EventDetailsService(IEventRepository eventRepository)
    {
        _eventRepository = eventRepository;
    }
    
    public async Task<EventDetailsDto> GetByIdAsync(int id)
    {
        var ev  = await _eventRepository.GetByIdAsync(id);
        
        if (ev is null) 
            throw new NotFoundException($"Event {id} was not found");
        
        return new EventDetailsDto
        {
            Id = ev.Id,
            Name = ev.Name,
            Description = ev.Description,
            Location = ev.Location,
            StartTime = ev.StartTime,
            EndTime = ev.EndTime,
            Capacity = ev.Capacity,
            RegisterDeadline = ev.RegisterDeadline,
        };
        
    }
}