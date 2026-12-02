using Lokallagsportalen.Models;

namespace Lokallagsportalen.Repositories.Interfaces;

public interface IEventRepository
{
    public Task<Event?> GetByIdAsync(int id);
}