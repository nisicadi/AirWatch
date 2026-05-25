using AirWatch.Application.Common;
using AirWatch.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace AirWatch.Web.Controllers;

public class LocationsController(ILocationService locations) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Countries(CancellationToken ct) =>
        ToJson(await locations.GetCountriesAsync(ct), c => c.Name);

    [HttpGet]
    public async Task<IActionResult> States(string country, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(country))
            return BadRequest("country is required.");
        return ToJson(await locations.GetStatesAsync(country, ct), s => s.Name);
    }

    [HttpGet]
    public async Task<IActionResult> Cities(string state, string country, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(state) || string.IsNullOrWhiteSpace(country))
            return BadRequest("state and country are required.");
        return ToJson(await locations.GetCitiesAsync(state, country, ct), c => c.Name);
    }

    private IActionResult ToJson<T>(Result<IReadOnlyList<T>> result, Func<T, string> name) =>
        result.IsSuccess
            ? Json(result.Value!.Select(x => new { value = name(x), text = name(x) }))
            : BadRequest(result.ErrorMessage);
}
