using System.Net.Http.Json;
using System.Text.Json;
using AirWatch.Application.Common;
using AirWatch.Application.DTOs;
using AirWatch.Application.Entities;
using AirWatch.Application.Interfaces.ExternalApis;
using AirWatch.Infrastructure.ExternalApis.IQAir.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AirWatch.Infrastructure.ExternalApis.IQAir;

public class IQAirClient(
    HttpClient httpClient,
    IOptions<IQAirOptions> options,
    ILogger<IQAirClient> logger)
    : IIQAirClient
{
    private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);
    private readonly string _apiKey = options.Value.ApiKey;

    public Task<Result<IReadOnlyList<CountryDto>>> GetCountriesAsync(CancellationToken ct) =>
        SendAsync<IReadOnlyList<CountryDto>>(
            $"countries?key={_apiKey}",
            "countries",
            data => data.Deserialize<List<CountryItem>>(JsonOpts)!
                .Select(c => new CountryDto(c.Country)).ToList(),
            ct);

    public Task<Result<IReadOnlyList<StateDto>>> GetStatesAsync(string country, CancellationToken ct) =>
        SendAsync<IReadOnlyList<StateDto>>(
            $"states?country={Uri.EscapeDataString(country)}&key={_apiKey}",
            $"states for {country}",
            data => data.Deserialize<List<StateItem>>(JsonOpts)!
                .Select(s => new StateDto(s.State)).ToList(),
            ct);

    public Task<Result<IReadOnlyList<CityDto>>> GetCitiesAsync(string state, string country, CancellationToken ct) =>
        SendAsync<IReadOnlyList<CityDto>>(
            $"cities?state={Uri.EscapeDataString(state)}&country={Uri.EscapeDataString(country)}&key={_apiKey}",
            $"cities in {state}, {country}",
            data => data.Deserialize<List<CityItem>>(JsonOpts)!
                .Select(c => new CityDto(c.City)).ToList(),
            ct);

    public Task<Result<AqiSnapshot>> GetCityDataAsync(string city, string state, string country, CancellationToken ct) =>
        SendAsync(
            $"city?city={Uri.EscapeDataString(city)}" +
            $"&state={Uri.EscapeDataString(state)}" +
            $"&country={Uri.EscapeDataString(country)}" +
            $"&key={_apiKey}",
            $"AQI for {city}",
            data => MapToSnapshot(data.Deserialize<CityData>(JsonOpts)!),
            ct);

    private async Task<Result<T>> SendAsync<T>(
        string path,
        string resource,
        Func<JsonElement, T> mapSuccessData,
        CancellationToken ct)
    {
        try
        {
            using var doc = await httpClient.GetFromJsonAsync<JsonDocument>(path, JsonOpts, ct);
            if (doc is null)
                return Result<T>.Failure($"IQAir returned no response for {resource}.");

            var root   = doc.RootElement;
            var status = root.TryGetProperty("status", out var s) ? s.GetString() : null;

            if (status != "success")
            {
                var message = root.TryGetProperty("data", out var fail)
                              && fail.ValueKind == JsonValueKind.Object
                              && fail.TryGetProperty("message", out var m)
                    ? m.GetString()
                    : null;

                var detail = string.IsNullOrEmpty(message) ? "no data returned" : message;
                logger.LogWarning("IQAir error for {Resource}: {Detail}", resource, detail);
                return Result<T>.Failure($"IQAir: {detail}.");
            }

            if (!root.TryGetProperty("data", out var data))
                return Result<T>.Failure($"IQAir returned no data for {resource}.");

            return Result<T>.Success(mapSuccessData(data));
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "HTTP error fetching {Resource}", resource);
            return Result<T>.Failure($"Network error fetching {resource}.");
        }
        catch (JsonException ex)
        {
            logger.LogError(ex, "Could not parse IQAir response for {Resource}", resource);
            return Result<T>.Failure($"Unexpected response shape for {resource}.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error fetching {Resource}", resource);
            return Result<T>.Failure($"Failed to retrieve {resource}.");
        }
    }

    private static AqiSnapshot MapToSnapshot(CityData data)
    {
        var weather   = data.Current?.Weather;
        var pollution = data.Current?.Pollution;

        return new AqiSnapshot
        {
            AqiUs         = pollution?.AqiUs ?? 0,
            MainPollutant = pollution?.MainPollutant ?? string.Empty,
            Temperature   = weather?.Temperature ?? 0,
            Humidity      = weather?.Humidity ?? 0,
            WindSpeed     = weather?.WindSpeed ?? 0,
            WeatherIcon   = weather?.WeatherIcon ?? string.Empty,
            FetchedAt     = DateTime.UtcNow
        };
    }
}
