using RoomBookingService.Api.Contracts.Bookings;

namespace RoomBookingService.Api.Services.Bookings;

public interface IBookingService
{
    Task<BookingResponse> CreateAsync(Guid userId, CreateBookingRequest request);
    Task<List<BookingResponse>> GetMyFutureBookingsAsync(Guid userId);
    Task<BookingResponse> CancelAsync(Guid bookingId, Guid userId);
    Task<(List<BookingResponse> Bookings, int Total)> GetAllAsync(int page, int pageSize);
}
