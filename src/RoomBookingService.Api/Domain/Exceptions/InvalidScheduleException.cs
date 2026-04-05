namespace RoomBookingService.Api.Domain.Exceptions;

public sealed class InvalidScheduleException(string message) :
    Exception(message)
{
}
