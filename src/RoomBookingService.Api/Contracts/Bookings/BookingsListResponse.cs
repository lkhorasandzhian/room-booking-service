namespace RoomBookingService.Api.Contracts.Bookings;

public sealed class BookingsListResponse
{
    public List<BookingResponse> Bookings { get; set; } = [];
    public PaginationResponse Pagination { get; set; } = default!;
}
