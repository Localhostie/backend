namespace Lokallagsportalen.Repositories.Interfaces;
using Lokallagsportalen.Models;

public interface IEventRepository
{ 
    Task<List<Event>> GetUpcomingAsync();

}