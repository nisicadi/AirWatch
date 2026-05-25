using AirWatch.Application.Common;
using AirWatch.Application.DTOs;
using AirWatch.Application.Interfaces.Repositories;
using AirWatch.Application.Interfaces.Services;
using Microsoft.Extensions.Logging;

namespace AirWatch.Application.Services;

public class AqiService(IAqiSnapshotRepository snapshotRepository, ILogger<AqiService> logger)
    : IAqiService
{
    public async Task<Result<IReadOnlyList<AqiSnapshotDto>>> GetDashboardDataAsync(CancellationToken ct)
    {
        try
        {
            var snapshots = await snapshotRepository.GetLatestPerCityAsync(ct);
            var dtos = snapshots.Select(MapToDto).ToList();
            return Result<IReadOnlyList<AqiSnapshotDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to load dashboard data");
            return Result<IReadOnlyList<AqiSnapshotDto>>.Failure("Could not load dashboard data.");
        }
    }

    public async Task<Result<IReadOnlyList<AqiSnapshotDto>>> GetCityHistoryAsync(int trackedCityId, int days, CancellationToken ct)
    {
        try
        {
            var snapshots = await snapshotRepository.GetHistoryAsync(trackedCityId, days, ct);
            var dtos = snapshots.Select(MapToDto).ToList();
            return Result<IReadOnlyList<AqiSnapshotDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to load history for tracked city {TrackedCityId}", trackedCityId);
            return Result<IReadOnlyList<AqiSnapshotDto>>.Failure("Could not load AQI history.");
        }
    }

    private static AqiSnapshotDto MapToDto(Entities.AqiSnapshot s) =>
        new(s.TrackedCity.City, s.TrackedCity.State, s.TrackedCity.Country,
            s.AqiUs, s.MainPollutant, s.Temperature, s.Humidity, s.WindSpeed, s.WeatherIcon, s.FetchedAt);
}
