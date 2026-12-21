namespace Lokallagsportalen.DTOs;

public class EventDetailsDto
{
    public required int Id { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }
    public required string Location { get; set; }
    public required DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public required DateTime RegisterDeadline { get; set; }
    public int? Capacity { get; set; }
    public int? AgeLimit { get; set; }
    public required int LokallagId { get; set; }

    public required string LokallagName { get; set; }
    public required string ParishName { get; set; }
    public required string CityName { get; set; }
}