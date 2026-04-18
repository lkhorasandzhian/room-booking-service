namespace RoomBookingService.Api.Contracts.Schedules;

public sealed class ScheduleResponse
{
    public Guid Id { get; set; }
    public Guid RoomId { get; set; }
    public List<int> DaysOfWeek { get; set; } = [];
    public string StartTime { get; set; } = default!;
    public string EndTime { get; set; } = default!;
}
