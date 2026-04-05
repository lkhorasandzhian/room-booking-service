using RoomBookingService.Api.Contracts.Rooms;

namespace RoomBookingService.Api.Services.Rooms;

public interface IRoomService
{
    Task<List<RoomResponse>> GetRoomsAsync();
    Task<RoomResponse> CreateRoomAsync(CreateRoomRequest request);
}
