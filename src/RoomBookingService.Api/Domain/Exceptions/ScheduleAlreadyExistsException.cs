namespace RoomBookingService.Api.Domain.Exceptions;

public sealed class ScheduleAlreadyExistsException(Guid roomId) :
    Exception($"Schedule for room '{roomId}' already exists.")
{
}
