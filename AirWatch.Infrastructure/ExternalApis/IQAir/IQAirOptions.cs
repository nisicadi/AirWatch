using System.ComponentModel.DataAnnotations;

namespace AirWatch.Infrastructure.ExternalApis.IQAir;

public class IQAirOptions
{
    public const string SectionName = "IQAir";

    [Required]
    public string ApiKey { get; set; } = string.Empty;

    [Required]
    public string BaseUrl { get; set; } = string.Empty;
}
