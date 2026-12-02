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
        
        var registeredCount = 0; // placeholder, oppdateres i registreringsoppgaven
        int? spotsLeft = ev.Capacity == null ? null : ev.Capacity - registeredCount;

        var deadlineNotPassed = ev.RegisterDeadline > DateTime.UtcNow;
        var isRegistrationOpen = deadlineNotPassed && (spotsLeft == null || spotsLeft > 0);

        return new EventDetailsDto
        {
            Id = ev.Id,
            Title = ev.Name,
            Description = ev.Description,
            Location = ev.Location,
            StartsAt = ev.StartTime,
            EndsAt = ev.EndTime,
            GroupName = ev.Lokallag.Name,
            Capacity = ev.Capacity,
            RegistrationDeadline = ev.RegisterDeadline,
            RegisteredCount = registeredCount,
            SpotsLeft = spotsLeft,
            IsRegistrationOpen = isRegistrationOpen
        };
        
    }
}