using Lokallagsportalen.DTOs;
using Lokallagsportalen.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Lokallagsportalen.Controllers;


[Route("api/[controller]")]
[ApiController]
public class EventsController : ControllerBase
{
    private readonly IEventService _eventService;

    public EventsController(IEventService eventService)
    {
        _eventService = eventService;
    }

    [HttpGet]
    [ProducesResponseType(200, Type = typeof(List<EventSummaryDto>))]
    
    public async Task<IActionResult> GetUpcomingEvents()
    {
        var events = await _eventService.GetUpcomingAsync();
        
        return Ok(events);
    }
}