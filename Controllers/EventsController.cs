using Lokallagsportalen.DTOs;
using Lokallagsportalen.Models.DTOs;
using Lokallagsportalen.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Lokallagsportalen.Controllers;


[Route("api/[controller]")]
[ApiController]
public class EventsController : ControllerBase
{
    private readonly IEventService _eventService;
    private readonly IEventDetailsService _eventDetailsService;

    public EventsController(
        IEventService eventService,
        IEventDetailsService eventDetailsService)
    {
        _eventService = eventService;
        _eventDetailsService = eventDetailsService;
    }

    [HttpGet("upcoming")]
    [ProducesResponseType(200, Type = typeof(List<EventSummaryDto>))]
    
    public async Task<IActionResult> GetUpcomingEvents()
    {
        var events = await _eventService.GetUpcomingAsync();
        
        return Ok(events);
    }


    [HttpGet("{id:int}")]
    [ProducesResponseType(200, Type = typeof(EventDetailsDto))]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetEventDetails(int id)
    {
        var eventDetails = await _eventDetailsService.GetByIdAsync(id);
        return Ok(eventDetails);
    }
}