using AirWatch.Application.Common;
using AirWatch.Application.Entities;
using AirWatch.Application.Interfaces.ExternalApis;
using AirWatch.Application.Interfaces.Repositories;
using AirWatch.Application.Interfaces.Services;
using Microsoft.Extensions.Logging;

namespace AirWatch.Application.Services;

public class AqiFetchService(
    ITrackedCityRepository cityRepository,
    IAqiSnapshotRepository snapshotRepository,
    IIQAirClient iqAirClient,
    ILogger<AqiFetchService> logger)
    : IAqiFetchService
{
    public async Task<Result<int>> FetchAllCitiesAsync(CancellationToken ct)
    {
        var cities = await cityRepository.GetAllAsync(ct);
        var successCount = 0;

        foreach (var city in cities)
        {
            var result = await FetchAndSaveAsync(city, ct);
            if (result.IsSuccess) successCount++;
        }

        return Result<int>.Success(successCount);
    }

    public async Task<Result> FetchCityAsync(int trackedCityId, CancellationToken ct)
    {
        var city = await cityRepository.FindByIdAsync(trackedCityId, ct);
        if (city is null)
            return Result.Failure($"Tracked city {trackedCityId} not found.");

        return await FetchAndSaveAsync(city, ct);
    }

    private async Task<Result> FetchAndSaveAsync(TrackedCity city, CancellationToken ct)
    {
        try
        {
            var result = await iqAirClient.GetCityDataAsync(city.City, city.State, city.Country, ct);
            if (!result.IsSuccess)
            {
                logger.LogWarning("Fetch failed for {City}: {Error}", city.City, result.ErrorMessage);
                return Result.Failure(result.ErrorMessage ?? "Fetch failed.");
            }

            var snapshot = result.Value!;
            snapshot.TrackedCityId = city.Id;
            await snapshotRepository.AddAsync(snapshot, ct);
            logger.LogInformation("Fetched AQI {Aqi} for {City}, {Country}",
                snapshot.AqiUs, city.City, city.Country);
            return Result.Success();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error fetching {City}, {State}, {Country}",
                city.City, city.State, city.Country);
            return Result.Failure("Unexpected error during fetch.");
        }
    }
}
