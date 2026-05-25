using AirWatch.Application.Extensions;
using AirWatch.Infrastructure.Extensions;

namespace AirWatch.Web.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddAirWatchServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddApplicationServices();
        services.AddInfrastructureServices(configuration);
        return services;
    }
}
