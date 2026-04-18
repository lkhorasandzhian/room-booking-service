namespace RoomBookingService.Api.Contracts.Common;

public sealed class ErrorResponse
{
    public ErrorDetails Error { get; set; } = new();

    public sealed class ErrorDetails
    {
        public string Code { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }

    public static ErrorResponse Create(string code, string message)
    {
        return new ErrorResponse
        {
            Error = new ErrorDetails
            {
                Code = code,
                Message = message
            }
        };
    }
}
