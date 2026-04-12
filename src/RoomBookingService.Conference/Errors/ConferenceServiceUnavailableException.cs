namespace RoomBookingService.Conference.Errors;

public sealed class ConferenceServiceUnavailableException : Exception
{
    public ConferenceServiceUnavailableException(string message) :
        base(message)
    { }

    public ConferenceServiceUnavailableException(string message, Exception innerException) :
        base(message, innerException)
    { }
}
