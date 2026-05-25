using AirWatch.Application.Common;
using AirWatch.Application.Entities;
using AirWatch.Application.Interfaces.Repositories;
using AirWatch.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace AirWatch.Infrastructure.Repositories;

public class TrackedCityRepository(AppDbContext db) : ITrackedCityRepository
{
    private const int SqliteConstraintError = 19;

    public async Task<IReadOnlyList<TrackedCity>> GetAllAsync(CancellationToken ct)
    {
        return await db.TrackedCities.AsNoTracking().OrderBy(c => c.City).ToListAsync(ct);
    }

    public async Task<TrackedCity?> FindAsync(string city, string state, string country, CancellationToken ct)
    {
        return await db.TrackedCities
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.City == city && c.State == state && c.Country == country, ct);
    }

    public async Task<TrackedCity?> FindByIdAsync(int id, CancellationToken ct)
    {
        return await db.TrackedCities.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id, ct);
    }

    public async Task AddAsync(TrackedCity city, CancellationToken ct)
    {
        await db.TrackedCities.AddAsync(city, ct);
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqliteException { SqliteErrorCode: SqliteConstraintError })
        {
            throw new DuplicateTrackedCityException(city.City, city.State, city.Country, ex);
        }
    }

    public async Task RemoveAsync(int id, CancellationToken ct)
    {
        var city = await db.TrackedCities.FindAsync([id], ct);
        if (city is not null)
        {
            db.TrackedCities.Remove(city);
            await db.SaveChangesAsync(ct);
        }
    }
}
