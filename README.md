# Steam Library and Achievement Tracker

A .NET console application that syncs your Steam library and achievement data to a local SQLite database, then prints a few personal library statistics.

## Features

- Syncs owned games, playtime, and community-stats availability through the Steam Web API.
- Syncs achievement progress for games with community-visible stats.
- Stores synced data and ingestion history in a local SQLite database.
- Reports your unplayed-game backlog, achievement completion rate, and ten most-played games.

## Tech Stack 

- **Language & Runtime:** C# / .NET 10 
- **Database & ORM:** SQLite, Dapper 
- **APIs & Integration:** Steam Web API (REST, JSON) 
- **Tooling:** Harlequin / SQLite CLI

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- A Steam Web API key
- Your SteamID64

The Steam account and game stats must be accessible to the Steam Web API. Achievement data may not be available for every game.

You can aquire a Steam Web API Key at [https://steamcommunity.com/dev/apikey](https://steamcommunity.com/dev/apikey). The domain name does not matter, you can just use `localhost`.

## Configuration

From the repository root, create `SteamTracker/appsettings.Development.json`:

```json
{
  "SteamApi": {
    "ApiKey": "YOUR_STEAM_API_KEY",
    "SteamId": "YOUR_STEAM_ID_64"
  }
}
```

**Important: This development settings file is excluded from Git. Keep your API key private; do not put real credentials in the tracked `appsettings.json`.**

## Run

```bash
cd SteamTracker
dotnet run
```

The application creates or updates `steam_tracker.db` in the current working directory. Each run syncs data before printing the analytics summary.

To build without running:

```bash
cd SteamTracker
dotnet build
```

## Project layout

```text
.
├── README.md
└── SteamTracker/
    ├── Models/
    ├── Queries/
    ├── Services/
    ├── Program.cs
    ├── SteamTracker.csproj
    ├── appsettings.json
    ├── appsettings.Development.json (Not Tracked)
    └── steam_tracker.db (Not Tracked)
```

The SQL files under `Queries/` are standalone examples; the console app currently performs its these general analytics through queries in `Services/DatabaseService`.
