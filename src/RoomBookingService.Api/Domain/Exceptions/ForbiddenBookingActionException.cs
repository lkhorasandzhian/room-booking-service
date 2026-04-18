namespace RoomBookingService.Api.Domain.Exceptions;

public sealed class ForbiddenBookingActionException(string message) :
    Exception(message)
{
}
