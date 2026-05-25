using AirWatch.Application.Common;
using AirWatch.Application.DTOs;
using AirWatch.Application.Interfaces.ExternalApis;
using AirWatch.Application.Interfaces.Services;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace AirWatch.Application.Services;

public class LocationService(
    IIQAirClient iqAirClient,
    IMemoryCache cache,
    ILogger<LocationService> logger)
    : ILocationService
{
    private static readonly MemoryCacheEntryOptions CacheEntry = new()
    {
        AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1),
        Size = 1
    };

    public Task<Result<IReadOnlyList<CountryDto>>> GetCountriesAsync(CancellationToken ct) =>
        GetOrFetchAsync("iqair:countries", iqAirClient.GetCountriesAsync, ct);

    public Task<Result<IReadOnlyList<StateDto>>> GetStatesAsync(string country, CancellationToken ct) =>
        GetOrFetchAsync($"iqair:states:{country}", c => iqAirClient.GetStatesAsync(country, c), ct);

    public Task<Result<IReadOnlyList<CityDto>>> GetCitiesAsync(string state, string country, CancellationToken ct) =>
        GetOrFetchAsync($"iqair:cities:{country}:{state}", c => iqAirClient.GetCitiesAsync(state, country, c), ct);

    private async Task<Result<IReadOnlyList<T>>> GetOrFetchAsync<T>(
        string key,
        Func<CancellationToken, Task<Result<IReadOnlyList<T>>>> fetch,
        CancellationToken ct)
    {
        if (cache.TryGetValue(key, out IReadOnlyList<T>? cached) && cached is not null)
            return Result<IReadOnlyList<T>>.Success(cached);

        var result = await fetch(ct);
        if (result.IsSuccess && result.Value is not null)
            cache.Set(key, result.Value, CacheEntry);
        else
            logger.LogWarning("Location lookup failed for {Key}: {Error}", key, result.ErrorMessage);

        return result;
    }
}
