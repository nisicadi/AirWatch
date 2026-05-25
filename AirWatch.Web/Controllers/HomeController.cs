using System.Diagnostics;
using AirWatch.Application.Common;
using AirWatch.Application.Interfaces.Services;
using AirWatch.Web.Models;
using AirWatch.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace AirWatch.Web.Controllers;

public class HomeController(
    IAqiService aqiService,
    ITrackedCityService cityService,
    IAqiFetchService fetchService,
    ILogger<HomeController> logger)
    : Controller
{
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var snapshotsTask = aqiService.GetDashboardDataAsync(ct);
        var citiesTask    = cityService.GetTrackedCitiesAsync(ct);
        await Task.WhenAll(snapshotsTask, citiesTask);

        var snapshots = snapshotsTask.Result;
        var cities    = citiesTask.Result;

        if (!snapshots.IsSuccess)
        {
            logger.LogWarning("Dashboard data unavailable: {Error}", snapshots.ErrorMessage);
            TempData["Error"] = snapshots.ErrorMessage;
        }

        var cards = (snapshots.Value ?? [])
            .Select(s => new CityCardViewModel(
                s.City, s.State, s.Country,
                s.AqiUs,
                AqiClassifier.GetLabel(s.AqiUs),
                AqiClassifier.GetBadgeClass(s.AqiUs),
                AqiClassifier.GetBadgeStyle(s.AqiUs),
                s.MainPollutant,
                s.Temperature, s.Humidity, s.WindSpeed,
                s.WeatherIcon, s.FetchedAt))
            .ToList();

        return View(new DashboardViewModel
        {
            Cards            = cards,
            HasTrackedCities = cities.IsSuccess && cities.Value?.Count > 0
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> FetchNow(CancellationToken ct)
    {
        logger.LogInformation("Manual fetch triggered");
        var result = await fetchService.FetchAllCitiesAsync(ct);

        var message = result.IsSuccess
            ? result.Value == 0 ? "No cities to fetch — add a city first." : $"Fetched fresh data for {result.Value} city/cities."
            : result.ErrorMessage ?? "Fetch failed.";

        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return Json(new { success = result.IsSuccess, message });

        if (result.IsSuccess) TempData["Success"] = message;
        else                  TempData["Error"]   = message;

        return RedirectToAction(nameof(Index));
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
