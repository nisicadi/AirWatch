using AirWatch.Application.Common;
using AirWatch.Application.DTOs;

namespace AirWatch.Application.Interfaces.Services;

public interface ITrackedCityService
{
    Task<Result<IReadOnlyList<TrackedCityDto>>> GetTrackedCitiesAsync(CancellationToken ct);

    Task<Result<TrackedCityDto>> AddCityAsync(AddCityDto dto, CancellationToken ct);

    Task<Result> RemoveCityAsync(int id, CancellationToken ct);
}
