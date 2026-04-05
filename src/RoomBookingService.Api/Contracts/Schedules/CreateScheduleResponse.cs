namespace RoomBookingService.Api.Contracts.Schedules;

public sealed class CreateScheduleResponse
{
    public ScheduleResponse Schedule { get; set; } = default!;
}
