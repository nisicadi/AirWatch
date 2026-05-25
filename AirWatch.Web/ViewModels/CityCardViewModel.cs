namespace AirWatch.Web.ViewModels;

public record CityCardViewModel(
    string City,
    string State,
    string Country,
    int AqiUs,
    string AqiLabel,
    string BadgeClass,
    string? BadgeStyle,
    string MainPollutant,
    double Temperature,
    int Humidity,
    double WindSpeed,
    string WeatherIcon,
    DateTime FetchedAt);
