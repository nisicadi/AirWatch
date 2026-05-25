namespace AirWatch.Application.Common;

public sealed class DuplicateTrackedCityException(string city, string state, string country, Exception? inner = null)
    : Exception($"{city}, {state}, {country} is already being tracked.", inner)
{
    public string City    { get; } = city;
    public string State   { get; } = state;
    public string Country { get; } = country;
}
