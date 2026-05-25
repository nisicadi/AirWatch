using AirWatch.Application.Entities;
using AirWatch.Application.Interfaces.Repositories;
using AirWatch.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AirWatch.Infrastructure.Repositories;

public class AqiSnapshotRepository(AppDbContext db) : IAqiSnapshotRepository
{
    public async Task<IReadOnlyList<AqiSnapshot>> GetLatestPerCityAsync(CancellationToken ct)
    {
        return await db.AqiSnapshots
            .Where(s => s.Id == db.AqiSnapshots
                .Where(inner => inner.TrackedCityId == s.TrackedCityId)
                .Max(inner => inner.Id))
            .Include(s => s.TrackedCity)
            .AsNoTracking()
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<AqiSnapshot>> GetHistoryAsync(int trackedCityId, int days, CancellationToken ct)
    {
        var since = DateTime.UtcNow.AddDays(-days);
        return await db.AqiSnapshots
            .Where(s => s.TrackedCityId == trackedCityId && s.FetchedAt >= since)
            .Include(s => s.TrackedCity)
            .OrderByDescending(s => s.FetchedAt)
            .AsNoTracking()
            .ToListAsync(ct);
    }

    public async Task AddAsync(AqiSnapshot snapshot, CancellationToken ct)
    {
        await db.AqiSnapshots.AddAsync(snapshot, ct);
        await db.SaveChangesAsync(ct);
    }
}
