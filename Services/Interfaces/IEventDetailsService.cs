using Lokallagsportalen.Models.DTOs;

namespace Lokallagsportalen.Services.Interfaces;

public interface IEventDetailsService
{
    public Task<EventDetailsDto> GetByIdAsync(int id);
}