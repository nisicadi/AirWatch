using AirWatch.Application.Common;
using AirWatch.Application.DTOs;
using AirWatch.Application.Entities;

namespace AirWatch.Application.Interfaces.ExternalApis;

public interface IIQAirClient
{
    Task<Result<IReadOnlyList<CountryDto>>> GetCountriesAsync(CancellationToken ct);

    Task<Result<IReadOnlyList<StateDto>>> GetStatesAsync(string country, CancellationToken ct);

    Task<Result<IReadOnlyList<CityDto>>> GetCitiesAsync(string state, string country, CancellationToken ct);

    Task<Result<AqiSnapshot>> GetCityDataAsync(string city, string state, string country, CancellationToken ct);
}
