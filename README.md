# AirWatch

ASP.NET Core MVC app that fetches real-time air-quality data from the [IQAir AirVisual API](https://www.iqair.com/air-pollution-data-api) and stores it locally in SQLite.

Built with .NET 10 and ASP.NET Core MVC. Data lives in SQLite via EF Core 10; the UI uses Bootstrap 5, Chart.js 4, and jQuery 3. Layered as Application / Infrastructure / Web.

## Features

- **Dashboard** — colour-coded AQI cards per tracked city; click a card for its history.
- **Cities** — cascading country → state → city dropdowns from IQAir. Adding a city fetches its first reading immediately.
- **History** — 30-day Chart.js line chart and table per city, loaded on demand.
- **Background fetch** — hosted service polls IQAir on a configurable interval (default 15 min) and persists snapshots.
- **AJAX** throughout for add/remove, refresh, dropdowns, and history loading.
- **In-memory cache** for country/state/city lookups (1 hour, bounded).

## Setup

Requires .NET SDK 10+ and a free [IQAir API key](https://dashboard.iqair.com/personal/api-keys).

1. Set your key in `AirWatch.Web/appsettings.json`:

   ```json
   "IQAir": { "ApiKey": "<your-key>", "BaseUrl": "https://api.airvisual.com/v2" }
   ```

2. Run:

   ```bash
   dotnet run --project AirWatch.Web
   ```

The SQLite database is created and migrated automatically on first run.

`Fetch.IntervalMinutes` (default 15, range 1–1440) controls the background polling interval. The free IQAir tier allows ~10 000 calls/month at 10/min.

## Project structure

```
AirWatch.sln
├── AirWatch.Application     # Entities, interfaces, services, DTOs
├── AirWatch.Infrastructure  # EF Core, SQLite, IQAir HTTP client, background service
└── AirWatch.Web             # MVC controllers, Razor views, view models
```

Application has no knowledge of Infrastructure or Web; both depend on Application only.

## Database

SQLite at `AirWatch.Web/bin/Debug/net10.0/airwatch.db`:

```sql
SELECT * FROM TrackedCities;
SELECT TrackedCityId, AqiUs, FetchedAt FROM AqiSnapshots ORDER BY FetchedAt DESC LIMIT 20;
```
