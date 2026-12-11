using Lokallagsportalen.DTOs;

namespace Lokallagsportalen.Services.Interfaces;

public interface IEventService
{
    Task<List<EventSummaryDto>> GetUpcomingAsync();
}