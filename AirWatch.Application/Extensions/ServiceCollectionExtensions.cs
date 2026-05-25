using AirWatch.Application.Interfaces.Services;
using AirWatch.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace AirWatch.Application.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IAqiService, AqiService>();
        services.AddScoped<ITrackedCityService, TrackedCityService>();
        services.AddScoped<ILocationService, LocationService>();
        services.AddScoped<IAqiFetchService, AqiFetchService>();
        return services;
    }
}
