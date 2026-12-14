using System;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Database.Services;
using Microsoft.Extensions.Configuration;
using SteamTracker.Models;
using SteamTracker.Services;

DatabaseService dbService = new DatabaseService();

await dbService.InitializeDatabaseAsync();
Console.WriteLine("Database schema initialized successfully!");

IConfiguration config = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile("appsettings.Development.json", optional: true, reloadOnChange: true)
    .Build();

using var httpClient = new HttpClient();

var steamService = new SteamApiService(httpClient, config);

DateTime startedAt = DateTime.UtcNow;

int achievementsSyncedCount = 0; // Ingestion Running count

var ownedGamesResponse = await steamService.GetOwnedGamesAsync();

if (ownedGamesResponse?.Response != null)
{
    Console.WriteLine($"GameCount: {ownedGamesResponse.Response.GameCount}");
    if (ownedGamesResponse?.Response?.Games != null)
    {
        await dbService.UpsertGamesAsync(ownedGamesResponse.Response.Games);
        Console.WriteLine("\nSuccessfully upserted games into SQLite!\n");
        foreach (var game in ownedGamesResponse.Response.Games)
        {
            Console.WriteLine($"Name: {game.Name}, PlaytimeForever: {game.PlaytimeForever}");
        }
        foreach (
            var game in ownedGamesResponse.Response.Games.Where(g =>
                g.HasCommunityVisibleStats == true
            )
        )
        {
            var achievementsResponse = await steamService.GetPlayerAchievementsAsync(game.AppId);

            if (achievementsResponse?.PlayerStats?.Achievements != null)
            {
                await dbService.UpsertAchievementsAsync(
                    game.AppId,
                    achievementsResponse.PlayerStats.Achievements
                );
                Console.WriteLine("\nSuccessfully upserted achievements into SQLite!\n");

                var stats = achievementsResponse.PlayerStats;

                achievementsSyncedCount += achievementsResponse.PlayerStats.Achievements.Count; // Increment Running Count for Ingestion Run
                Console.WriteLine($"\nGame Name: {stats.GameName}");
                Console.WriteLine($"\nTotal Achievements: {stats.Achievements.Count}");
                Console.WriteLine("--- Achievements ---");
                Console.WriteLine(
                    $"Saved {stats.Achievements.Count} achievements for {stats.GameName}"
                );
            }
            else
            {
                Console.WriteLine("No achievements found or stats are private for this game.");
            }
            await Task.Delay(100); // Rate-Limiter to prevent trigger from Steam's HTTP 429 rate limit
        }
    }
}

DateTime completedAt = DateTime.UtcNow;

await dbService.InsertIngestionRunAsync(
    startedAt,
    completedAt,
    ownedGamesResponse?.Response?.GameCount ?? 0,
    achievementsSyncedCount,
    "SUCCESS"
);
