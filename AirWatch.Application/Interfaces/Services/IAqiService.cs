using AirWatch.Application.Common;
using AirWatch.Application.DTOs;

namespace AirWatch.Application.Interfaces.Services;

public interface IAqiService
{
    Task<Result<IReadOnlyList<AqiSnapshotDto>>> GetDashboardDataAsync(CancellationToken ct);

    Task<Result<IReadOnlyList<AqiSnapshotDto>>> GetCityHistoryAsync(int trackedCityId, int days, CancellationToken ct);
}
