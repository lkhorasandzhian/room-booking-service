namespace RoomBookingService.Api.Contracts.Bookings;

public sealed class PaginationResponse
{
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int Total { get; set; }
}
