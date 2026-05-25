using AirWatch.Application.Interfaces.Services;
using AirWatch.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace AirWatch.Web.Controllers;

public class HistoryController(IAqiService aqiService, ITrackedCityService cityService) : Controller
{
    private const int HistoryDays = 30;

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var citiesResult = await cityService.GetTrackedCitiesAsync(ct);

        if (!citiesResult.IsSuccess)
            TempData["Error"] = citiesResult.ErrorMessage;

        return View(new HistoryViewModel { TrackedCities = citiesResult.Value ?? [] });
    }

    [HttpGet]
    public async Task<IActionResult> Data(int trackedCityId, CancellationToken ct)
    {
        var result = await aqiService.GetCityHistoryAsync(trackedCityId, HistoryDays, ct);
        if (!result.IsSuccess)
            return Json(new { success = false, message = result.ErrorMessage });
        return Json(new { success = true, data = result.Value });
    }
}
