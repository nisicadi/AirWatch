namespace AirWatch.Application.Entities;

public class AqiSnapshot
{
    public int Id { get; set; }

    public int TrackedCityId { get; set; }

    public TrackedCity TrackedCity { get; set; } = null!;

    public int AqiUs { get; set; }

    public string MainPollutant { get; set; } = string.Empty;

    public double Temperature { get; set; }

    public int Humidity { get; set; }

    public double WindSpeed { get; set; }

    public string WeatherIcon { get; set; } = string.Empty;

    public DateTime FetchedAt { get; set; }
}
