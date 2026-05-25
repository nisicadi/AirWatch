using AirWatch.Application.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AirWatch.Infrastructure.Persistence.Configurations;

public class TrackedCityConfiguration : IEntityTypeConfiguration<TrackedCity>
{
    public void Configure(EntityTypeBuilder<TrackedCity> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.City).IsRequired().HasMaxLength(100);
        builder.Property(c => c.State).IsRequired().HasMaxLength(100);
        builder.Property(c => c.Country).IsRequired().HasMaxLength(100);
        builder.Property(c => c.AddedAt).IsRequired();

        builder.HasIndex(c => new { c.City, c.State, c.Country }).IsUnique();
    }
}
