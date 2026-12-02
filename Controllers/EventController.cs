using Lokallagsportalen.Models.DTOs;
using Lokallagsportalen.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Lokallagsportalen.Controllers;

[ApiController]
[Route("api/events")]
public class EventController(IEventRepository events) : ControllerBase
{
    [HttpGet]
    public Task<List<EventDto>> GetAllEvents() => events.GetAllEvents();
}
