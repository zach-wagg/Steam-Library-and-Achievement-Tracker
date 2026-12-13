using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using SteamTracker.Models;

namespace SteamTracker.Services;

public class SteamApiService
{
    private readonly HttpClient _httpClient;
    private readonly string? _apiKey;
    private readonly string? _steamId;

    public SteamApiService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _apiKey = configuration["SteamApi:ApiKey"];
        _steamId = configuration["SteamApi:SteamId"];
    }

    public async Task<SteamOwnedGamesResponse?> GetOwnedGamesAsync()
    {
        string url =
            $"https://api.steampowered.com/IPlayerService/GetOwnedGames/v0001/?key={_apiKey}&steamid={_steamId}&include_appinfo=true&include_played_free_games=true&format=json";
        return await _httpClient.GetFromJsonAsync<SteamOwnedGamesResponse>(url);
    }

    public async Task<SteamPlayerAchievementsResponse?> GetPlayerAchievementsAsync(int appId)
    {
        string url =
            $"https://api.steampowered.com/ISteamUserStats/GetPlayerAchievements/v0001/?key={_apiKey}&steamid={_steamId}&appid={appId}";
        try
        {
            return await _httpClient.GetFromJsonAsync<SteamPlayerAchievementsResponse>(url);
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }
}
