namespace RoomBookingService.Api.Domain.Entities;

public class Slot
{
    public Guid Id { get; set; }

    public Guid RoomId { get; set; }
    public Room Room { get; set; } = null!;

    public DateTime Start { get; set; }
    public DateTime End { get; set; }

    public List<Booking> Bookings { get; set; } = [];
}
