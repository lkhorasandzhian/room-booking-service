using RoomBookingService.Api.Contracts.Schedules;

namespace RoomBookingService.Api.Services.Schedules;

public interface IScheduleService
{
    Task<ScheduleResponse> CreateAsync(Guid roomId, CreateScheduleRequest request);
}
