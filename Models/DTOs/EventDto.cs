namespace Lokallagsportalen.Models.DTOs;

public record EventDto(
    int Id,
    string Name,
    string Description,
    string Location,
    DateTime StartTime,
    DateTime? EndTime,
    DateTime RegisterDeadline,
    int? Capacity,
    int? AgeLimit,
    int LokallagId);