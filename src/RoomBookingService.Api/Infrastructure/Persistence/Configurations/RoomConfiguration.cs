using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using RoomBookingService.Api.Domain.Entities;

namespace RoomBookingService.Api.Infrastructure.Persistence.Configurations;

public class RoomConfiguration : IEntityTypeConfiguration<Room>
{
    public void Configure(EntityTypeBuilder<Room> entity)
    {
        entity.ToTable("rooms");

        entity.HasKey(x => x.Id);

        entity.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(255);

        entity.Property(x => x.Description)
            .HasMaxLength(1000);

        entity.Property(x => x.CreatedAt)
            .IsRequired();
    }
}
