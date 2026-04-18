namespace RoomBookingService.Api.Domain.Entities;

public class Schedule
{
    public Guid Id { get; set; }

    public Guid RoomId { get; set; }
    public Room Room { get; set; } = null!;

    public List<int> DaysOfWeek { get; set; } = [];
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
}
