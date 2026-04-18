using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using RoomBookingService.Api.Domain.Entities;

namespace RoomBookingService.Api.Infrastructure.Persistence.Configurations;

public class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> entity)
    {
        entity.ToTable("bookings");

        entity.HasKey(x => x.Id);

        entity.Property(x => x.Status)
            .IsRequired()
            .HasMaxLength(20);

        entity.Property(x => x.ConferenceLink)
            .HasMaxLength(2000);

        entity.Property(x => x.CreatedAt)
            .IsRequired();

        entity.HasOne(x => x.User)
            .WithMany(x => x.Bookings)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(x => x.Slot)
            .WithMany(x => x.Bookings)
            .HasForeignKey(x => x.SlotId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(x => new { x.UserId, x.CreatedAt });

        entity.HasIndex(x => x.SlotId)
            .IsUnique()
            .HasFilter("\"Status\" = 'active'");
    }
}
