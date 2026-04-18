using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

using RoomBookingService.Api.Domain.Entities;

namespace RoomBookingService.Api.Infrastructure.Persistence.Configurations;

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

        var daysOfWeekComparer = new ValueComparer<List<int>>(
            (c1, c2) =>
                ReferenceEquals(c1, c2) ||
                (c1 != null && c2 != null && c1.SequenceEqual(c2)),
            c =>
                c == null
                    ? 0
                    : c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
            c => c == null ? new List<int>() : c.ToList());

        entity.ToTable("schedules");

        entity.HasKey(x => x.Id);

        var daysOfWeekProperty = entity.Property(x => x.DaysOfWeek)
            .HasConversion(daysOfWeekConverter)
            .HasColumnType("text")
            .IsRequired();

        daysOfWeekProperty.Metadata.SetValueComparer(daysOfWeekComparer);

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
