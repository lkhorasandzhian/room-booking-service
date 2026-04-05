namespace RoomBookingService.Api.Contracts.Rooms;

public class RoomsListResponse
{
    public List<RoomResponse> Rooms { get; set; } = new();
}
