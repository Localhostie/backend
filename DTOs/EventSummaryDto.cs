namespace Lokallagsportalen.DTOs;

public class EventSummaryDto
{
    public required int Id { get; set; }
    public required string Name { get; set; }
    public required string LokallagName { get; set; }
    public required string Location { get; set; }
    public required DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public int? Capacity { get; set; }
    public int? AgeLimit { get; set; }
}