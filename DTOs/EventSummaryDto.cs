namespace Lokallagsportalen.DTOs;

public class EventSummaryDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string LokallagName { get; set; }
    public string Location { get; set; }
    public DateTime StartTime { get; set; }
}