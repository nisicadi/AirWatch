using AirWatch.Application.DTOs;

namespace AirWatch.Web.ViewModels;

public class CitiesIndexViewModel
{
    public IReadOnlyList<TrackedCityDto> TrackedCities { get; init; } = [];

    public AddCityDto? NewCity { get; init; }
}
