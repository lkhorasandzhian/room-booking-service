using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using RoomBookingService.Api.Domain.Entities;

namespace RoomBookingService.Api.Infrastructure.Persistence.Configurations;

public class SlotConfiguration : IEntityTypeConfiguration<Slot>
{
    public void Configure(EntityTypeBuilder<Slot> entity)
    {
        entity.ToTable("slots");

        entity.HasKey(x => x.Id);

        entity.Property(x => x.Start)
            .IsRequired();

        entity.Property(x => x.End)
            .IsRequired();

        entity.HasOne(x => x.Room)
            .WithMany(x => x.Slots)
            .HasForeignKey(x => x.RoomId)
            .OnDelete(DeleteBehavior.Cascade);

        entity.HasIndex(x => new { x.RoomId, x.Start, x.End })
            .IsUnique();
    }
}
