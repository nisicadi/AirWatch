using System.Text.Json.Serialization;

namespace AirWatch.Infrastructure.ExternalApis.IQAir.Models;

internal record CountryItem(
    [property: JsonPropertyName("country")] string Country);

internal record StateItem(
    [property: JsonPropertyName("state")] string State);

internal record CityItem(
    [property: JsonPropertyName("city")] string City);

internal record CityData(
    [property: JsonPropertyName("city")]    string City,
    [property: JsonPropertyName("state")]   string State,
    [property: JsonPropertyName("country")] string Country,
    [property: JsonPropertyName("current")] CurrentData? Current);

internal record CurrentData(
    [property: JsonPropertyName("weather")]   WeatherData? Weather,
    [property: JsonPropertyName("pollution")] PollutionData? Pollution);

internal record WeatherData(
    [property: JsonPropertyName("tp")] double Temperature,
    [property: JsonPropertyName("hu")] int    Humidity,
    [property: JsonPropertyName("ws")] double WindSpeed,
    [property: JsonPropertyName("ic")] string WeatherIcon);

internal record PollutionData(
    [property: JsonPropertyName("aqius")]  int    AqiUs,
    [property: JsonPropertyName("mainus")] string MainPollutant);
