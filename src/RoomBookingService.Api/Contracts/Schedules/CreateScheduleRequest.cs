namespace RoomBookingService.Api.Contracts.Schedules;

public sealed class CreateScheduleRequest
{
    public List<int> DaysOfWeek { get; set; } = [];
    public string StartTime { get; set; } = default!;
    public string EndTime { get; set; } = default!;
}
