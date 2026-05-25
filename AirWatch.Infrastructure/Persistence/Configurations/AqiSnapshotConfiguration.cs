using AirWatch.Application.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AirWatch.Infrastructure.Persistence.Configurations;

public class AqiSnapshotConfiguration : IEntityTypeConfiguration<AqiSnapshot>
{
    public void Configure(EntityTypeBuilder<AqiSnapshot> builder)
    {
        builder.HasKey(s => s.Id);
        builder.Property(s => s.MainPollutant).HasMaxLength(20);
        builder.Property(s => s.WeatherIcon).HasMaxLength(10);
        builder.Property(s => s.FetchedAt).IsRequired();

        builder.HasOne(s => s.TrackedCity)
               .WithMany()
               .HasForeignKey(s => s.TrackedCityId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(s => s.TrackedCityId);
        builder.HasIndex(s => s.FetchedAt);
    }
}
