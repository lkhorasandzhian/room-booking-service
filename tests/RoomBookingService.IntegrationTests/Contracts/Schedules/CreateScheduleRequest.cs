namespace RoomBookingService.IntegrationTests.Contracts.Schedules;

public sealed class CreateScheduleRequest
{
    public Guid RoomId { get; set; }
    public int[] DaysOfWeek { get; set; } = [];
    public string StartTime { get; set; } = string.Empty;
    public string EndTime { get; set; } = string.Empty;
}
