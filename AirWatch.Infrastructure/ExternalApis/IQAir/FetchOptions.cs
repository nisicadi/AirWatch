using System.ComponentModel.DataAnnotations;

namespace AirWatch.Infrastructure.ExternalApis.IQAir;

public class FetchOptions
{
    public const string SectionName = "Fetch";

    [Range(1, 1440)]
    public int IntervalMinutes { get; set; } = 15;
}
