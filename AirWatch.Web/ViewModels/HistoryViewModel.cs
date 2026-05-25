using AirWatch.Application.DTOs;

namespace AirWatch.Web.ViewModels;

public class HistoryViewModel
{
    public IReadOnlyList<TrackedCityDto> TrackedCities { get; init; } = [];
}
