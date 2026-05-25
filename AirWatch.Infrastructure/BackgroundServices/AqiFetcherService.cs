using AirWatch.Application.Interfaces.Services;
using AirWatch.Infrastructure.ExternalApis.IQAir;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AirWatch.Infrastructure.BackgroundServices;

public class AqiFetcherService(
    IServiceScopeFactory scopeFactory,
    IOptions<FetchOptions> fetchOptions,
    ILogger<AqiFetcherService> logger)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("AQI fetcher started — interval: {Minutes} min", fetchOptions.Value.IntervalMinutes);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = scopeFactory.CreateScope();
                var fetchService = scope.ServiceProvider.GetRequiredService<IAqiFetchService>();
                var result = await fetchService.FetchAllCitiesAsync(stoppingToken);
                logger.LogInformation("Background fetch complete — {Count} cities updated", result.Value);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Background fetch iteration failed — will retry next interval");
            }

            try
            {
                await Task.Delay(TimeSpan.FromMinutes(fetchOptions.Value.IntervalMinutes), stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }
}
