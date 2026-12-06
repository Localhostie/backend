namespace Lokallagsportalen.Models.DTOs;

public class EventDetailsDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    public string Location { get; set; } = null!;
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public DateTime RegisterDeadline { get; set; }
    public int? Capacity { get; set; }
    public int? AgeLimit { get; set; }
    public int LokallagId { get; set; }
    
    public string LokallagName { get; set; } = null!;
    public string ParishName { get; set; } = null!;
    public string CityName { get; set; } = null!;
}