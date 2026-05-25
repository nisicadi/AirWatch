using AirWatch.Application.Common;

namespace AirWatch.Application.Interfaces.Services;

public interface IAqiFetchService
{
    Task<Result<int>> FetchAllCitiesAsync(CancellationToken ct);

    Task<Result> FetchCityAsync(int trackedCityId, CancellationToken ct);
}
