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

var ownedGamesResponse = await steamService.GetOwnedGamesAsync();

if (ownedGamesResponse?.Response != null)
{
    Console.WriteLine(ownedGamesResponse.Response.GameCount);
    if (ownedGamesResponse?.Response?.Games != null)
    {
        foreach (var game in ownedGamesResponse.Response.Games)
        {
            Console.WriteLine($"Name: {game.Name}, PlaytimeForever: {game.PlaytimeForever}");
        }
    }
}

var achievementsResponse = await steamService.GetPlayerAchievementsAsync(2379780);

if (achievementsResponse?.PlayerStats?.Achievements != null)
{
    var stats = achievementsResponse.PlayerStats;

    Console.WriteLine($"\nGame Name: {stats.GameName}");
    Console.WriteLine($"\nTotal Achievements: {stats.Achievements.Count}");
    Console.WriteLine("--- Sample Achievements ---");

    foreach (var achievement in stats.Achievements.Take(5))
    {
        Console.WriteLine(
            $"- ApiName: {achievement.ApiName} | Achieved: {achievement.Achieved} | UnlockTime: {achievement.UnlockTime}"
        );
    }
}
else
{
    Console.WriteLine("No achievements found or stats are private for this game.");
}
