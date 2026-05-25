using AirWatch.Application.Interfaces.ExternalApis;
using AirWatch.Application.Interfaces.Repositories;
using AirWatch.Infrastructure.BackgroundServices;
using AirWatch.Infrastructure.ExternalApis.IQAir;
using AirWatch.Infrastructure.Persistence;
using AirWatch.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AirWatch.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddOptions<IQAirOptions>()
            .Bind(configuration.GetSection(IQAirOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddOptions<FetchOptions>()
            .Bind(configuration.GetSection(FetchOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        var dbPath = Path.Combine(AppContext.BaseDirectory, "airwatch.db");
        services.AddDbContext<AppDbContext>(opt =>
            opt.UseSqlite($"Data Source={dbPath}"));

        services.AddScoped<IAqiSnapshotRepository, AqiSnapshotRepository>();
        services.AddScoped<ITrackedCityRepository, TrackedCityRepository>();

        services.AddHttpClient<IIQAirClient, IQAirClient>((sp, client) =>
        {
            var opts = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<IQAirOptions>>().Value;
            client.BaseAddress = new Uri(opts.BaseUrl.TrimEnd('/') + "/");
        });

        services.AddHostedService<AqiFetcherService>();

        return services;
    }
}
