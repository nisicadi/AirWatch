using AirWatch.Application.Entities;

namespace AirWatch.Application.Interfaces.Repositories;

public interface ITrackedCityRepository
{
    Task<IReadOnlyList<TrackedCity>> GetAllAsync(CancellationToken ct);

    Task<TrackedCity?> FindAsync(string city, string state, string country, CancellationToken ct);

    Task<TrackedCity?> FindByIdAsync(int id, CancellationToken ct);

    Task AddAsync(TrackedCity city, CancellationToken ct);

    Task RemoveAsync(int id, CancellationToken ct);
}
