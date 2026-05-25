namespace AirWatch.Application.Common;

public static class AqiClassifier
{
    private record AqiTier(int MaxValue, string Label, string BadgeClass, string? BadgeStyle);

    private static readonly IReadOnlyList<AqiTier> Tiers =
    [
        new(50,  "Good",                             "success", null),
        new(100, "Moderate",                          "warning", null),
        new(150, "Unhealthy for Sensitive Groups",    "",        "background-color:#fd7e14;color:#fff"),
        new(200, "Unhealthy",                         "danger",  null),
        new(300, "Very Unhealthy",                    "",        "background-color:#6f42c1;color:#fff"),
        new(int.MaxValue, "Hazardous",                "",        "background-color:#800000;color:#fff"),
    ];

    private static AqiTier ResolveTier(int aqi)
    {
        foreach (var tier in Tiers)
        {
            if (aqi <= tier.MaxValue)
                return tier;
        }
        return Tiers[^1];
    }

    public static string GetLabel(int aqi) => ResolveTier(aqi).Label;

    public static string GetBadgeClass(int aqi) => ResolveTier(aqi).BadgeClass;

    public static string? GetBadgeStyle(int aqi) => ResolveTier(aqi).BadgeStyle;
}
