namespace Lokallagsportalen.Repositories.Interfaces;
using Lokallagsportalen.Models;

public interface IEventRepository
{
    Task<Event?> GetByIdAsync(int id);
    Task<List<Event>> GetUpcomingAsync();
    
}