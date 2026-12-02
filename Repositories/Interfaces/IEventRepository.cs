using Lokallagsportalen.Models.DTOs;

namespace Lokallagsportalen.Repositories.Interfaces;

public interface IEventRepository
{
    Task<List<EventDto>> GetAllEvents();
}
