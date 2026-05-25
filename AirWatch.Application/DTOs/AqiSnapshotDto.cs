namespace AirWatch.Application.DTOs;

public record AqiSnapshotDto(
    string City,
    string State,
    string Country,
    int AqiUs,
    string MainPollutant,
    double Temperature,
    int Humidity,
    double WindSpeed,
    string WeatherIcon,
    DateTime FetchedAt);
