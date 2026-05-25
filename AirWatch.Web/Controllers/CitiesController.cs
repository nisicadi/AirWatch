using AirWatch.Application.DTOs;
using AirWatch.Application.Interfaces.Services;
using AirWatch.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace AirWatch.Web.Controllers;

public class CitiesController(
    ITrackedCityService cityService,
    IAqiFetchService fetchService,
    ILogger<CitiesController> logger)
    : Controller
{
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var citiesResult = await cityService.GetTrackedCitiesAsync(ct);

        if (!citiesResult.IsSuccess)
            TempData["Error"] = citiesResult.ErrorMessage;

        return View(new CitiesIndexViewModel
        {
            TrackedCities = citiesResult.Value ?? [],
            NewCity       = new AddCityDto(string.Empty, string.Empty, string.Empty)
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(AddCityDto newCity, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Please fill in all location fields.";
            return RedirectToAction(nameof(Index));
        }

        var result = await cityService.AddCityAsync(newCity, ct);

        if (result.IsSuccess)
        {
            logger.LogInformation("Added city {City}, {State}", newCity.City, newCity.State);

            var fetchResult = await fetchService.FetchCityAsync(result.Value!.Id, ct);
            TempData["Success"] = fetchResult.IsSuccess
                ? $"{newCity.City}, {newCity.State} added and first reading fetched."
                : $"{newCity.City}, {newCity.State} added — initial fetch failed, will retry on next cycle.";
        }
        else
        {
            TempData["Error"] = result.ErrorMessage;
            logger.LogWarning("Failed to add city {City}: {Error}", newCity.City, result.ErrorMessage);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(int id, CancellationToken ct)
    {
        var result = await cityService.RemoveCityAsync(id, ct);
        var message = result.IsSuccess ? "City removed." : (result.ErrorMessage ?? "Remove failed.");

        if (result.IsSuccess) logger.LogInformation("Removed tracked city {Id}", id);
        else                  logger.LogWarning("Failed to remove city {Id}: {Error}", id, result.ErrorMessage);

        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return Json(new { success = result.IsSuccess, message });

        if (result.IsSuccess) TempData["Success"] = message;
        else                  TempData["Error"]   = message;

        return RedirectToAction(nameof(Index));
    }
}
