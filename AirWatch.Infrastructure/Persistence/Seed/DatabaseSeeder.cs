using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AirWatch.Infrastructure.Persistence.Seed;

public static class DatabaseSeeder
{
    public static async Task MigrateAsync(AppDbContext context, ILogger logger, CancellationToken ct = default)
    {
        try
        {
            await context.Database.MigrateAsync(ct);
            logger.LogInformation("Database migration completed successfully");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Database migration failed");
            throw;
        }
    }
}
