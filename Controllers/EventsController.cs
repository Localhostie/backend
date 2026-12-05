using Lokallagsportalen.Models.DTOs;
 using Lokallagsportalen.Services.Interfaces;
 using Microsoft.AspNetCore.Mvc;

 namespace Lokallagsportalen.Controllers
 {
     [Route("api/[controller]")]
     [ApiController]
     public class EventsController : Controller
     {
         private readonly IEventDetailsService _eventDetailsService;

         public EventsController(IEventDetailsService eventDetailsService)
         {
             _eventDetailsService = eventDetailsService;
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
 }