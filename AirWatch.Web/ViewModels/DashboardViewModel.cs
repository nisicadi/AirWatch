namespace AirWatch.Web.ViewModels;

public class DashboardViewModel
{
    public IReadOnlyList<CityCardViewModel> Cards { get; init; } = [];

    public bool HasTrackedCities { get; init; }
}
