using AirWatch.Application.Common;
using AirWatch.Application.DTOs;
using AirWatch.Application.Entities;
using AirWatch.Application.Interfaces.Repositories;
using AirWatch.Application.Interfaces.Services;
using Microsoft.Extensions.Logging;

namespace AirWatch.Application.Services;

public class TrackedCityService(
    ITrackedCityRepository cityRepository,
    ILogger<TrackedCityService> logger)
    : ITrackedCityService
{
    public async Task<Result<IReadOnlyList<TrackedCityDto>>> GetTrackedCitiesAsync(CancellationToken ct)
    {
        try
        {
            var cities = await cityRepository.GetAllAsync(ct);
            var dtos = cities.Select(MapToDto).ToList();
            return Result<IReadOnlyList<TrackedCityDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to load tracked cities");
            return Result<IReadOnlyList<TrackedCityDto>>.Failure("Could not load tracked cities.");
        }
    }

    public async Task<Result<TrackedCityDto>> AddCityAsync(AddCityDto dto, CancellationToken ct)
    {
        var existing = await cityRepository.FindAsync(dto.City, dto.State, dto.Country, ct);
        if (existing is not null)
            return Result<TrackedCityDto>.Failure($"{dto.City}, {dto.State} is already being tracked.");

        var city = new TrackedCity
        {
            City    = dto.City,
            State   = dto.State,
            Country = dto.Country,
            AddedAt = DateTime.UtcNow
        };

        try
        {
            await cityRepository.AddAsync(city, ct);
            return Result<TrackedCityDto>.Success(MapToDto(city));
        }
        catch (DuplicateTrackedCityException)
        {
            return Result<TrackedCityDto>.Failure($"{dto.City}, {dto.State} is already being tracked.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to add city {City}, {State}, {Country}", dto.City, dto.State, dto.Country);
            return Result<TrackedCityDto>.Failure("Could not add city.");
        }
    }

    public async Task<Result> RemoveCityAsync(int id, CancellationToken ct)
    {
        try
        {
            await cityRepository.RemoveAsync(id, ct);
            return Result.Success();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to remove city with id {Id}", id);
            return Result.Failure("Could not remove city.");
        }
    }

    private static TrackedCityDto MapToDto(TrackedCity c) =>
        new(c.Id, c.City, c.State, c.Country, c.AddedAt);
}
