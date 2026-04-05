using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using RoomBookingService.Api.Models;

namespace RoomBookingService.Api.Data.Configurations;

public class ScheduleConfiguration : IEntityTypeConfiguration<Schedule>
{
    public void Configure(EntityTypeBuilder<Schedule> entity)
    {
        var daysOfWeekConverter = new ValueConverter<List<int>, string>(
            v => string.Join(',', v),
            v => string.IsNullOrWhiteSpace(v)
                ? new List<int>()
                : v.Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(int.Parse)
                    .ToList());

        entity.ToTable("schedules");

        entity.HasKey(x => x.Id);

        entity.Property(x => x.DaysOfWeek)
            .HasConversion(daysOfWeekConverter)
            .HasColumnType("text")
            .IsRequired();

        entity.Property(x => x.StartTime)
            .IsRequired();

        entity.Property(x => x.EndTime)
            .IsRequired();

        entity.HasOne(x => x.Room)
            .WithOne(x => x.Schedule)
            .HasForeignKey<Schedule>(x => x.RoomId)
            .OnDelete(DeleteBehavior.Cascade);

        entity.HasIndex(x => x.RoomId)
            .IsUnique();
    }
}
