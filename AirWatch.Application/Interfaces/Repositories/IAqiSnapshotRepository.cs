using AirWatch.Application.Entities;

namespace AirWatch.Application.Interfaces.Repositories;

public interface IAqiSnapshotRepository
{
    Task<IReadOnlyList<AqiSnapshot>> GetLatestPerCityAsync(CancellationToken ct);

    Task<IReadOnlyList<AqiSnapshot>> GetHistoryAsync(int trackedCityId, int days, CancellationToken ct);

    Task AddAsync(AqiSnapshot snapshot, CancellationToken ct);
}
