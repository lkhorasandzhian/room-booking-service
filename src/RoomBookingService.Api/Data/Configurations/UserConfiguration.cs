using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RoomBookingService.Api.Models;

namespace RoomBookingService.Api.Data.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> entity)
    {
        entity.ToTable("users");

        entity.HasKey(x => x.Id);

        entity.Property(x => x.Email)
            .IsRequired()
            .HasMaxLength(255);

        entity.HasIndex(x => x.Email)
            .IsUnique();

        entity.Property(x => x.Role)
            .IsRequired()
            .HasMaxLength(20);

        entity.Property(x => x.CreatedAt)
            .IsRequired();
    }
}
