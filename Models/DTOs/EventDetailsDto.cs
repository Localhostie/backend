namespace Lokallagsportalen.Models.DTOs;

public class EventDetailsDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public DateTime StartsAt { get; set; }
    public DateTime? EndsAt { get; set; }
    public string GroupName { get; set; } = string.Empty;
    public int? Capacity { get; set; }
    public DateTime RegistrationDeadline { get; set; }
    public int RegisteredCount { get; set; }
    public int? SpotsLeft { get; set; }
    public bool IsRegistrationOpen { get; set; }
    
}