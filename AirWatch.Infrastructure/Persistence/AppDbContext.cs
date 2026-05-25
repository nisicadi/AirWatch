using AirWatch.Application.Entities;
using Microsoft.EntityFrameworkCore;

namespace AirWatch.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<AqiSnapshot> AqiSnapshots => Set<AqiSnapshot>();

    public DbSet<TrackedCity> TrackedCities => Set<TrackedCity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
