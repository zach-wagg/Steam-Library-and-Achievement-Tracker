using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace SteamTracker.Models;

// GetOwnedGames
public class SteamOwnedGamesResponse
{
    [JsonPropertyName("response")]
    public SteamOwnedGamesContainer? Response { get; set; }
}

public class SteamOwnedGamesContainer
{
    [JsonPropertyName("game_count")]
    public int GameCount { get; set; }

    [JsonPropertyName("games")]
    public List<SteamGameDto>? Games { get; set; }
}

public class SteamGameDto
{
    [JsonPropertyName("appid")]
    public int AppId { get; init; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("playtime_forever")]
    public int PlaytimeForever { get; set; }

    [JsonPropertyName("playtime_2weeks")]
    public int? Playtime2Weeks { get; set; }

    [JsonPropertyName("has_community_visible_stats")]
    public bool? HasCommunityVisibleStats { get; set; }
}

// GetPlayerAchievements
public class SteamPlayerAchievementsResponse
{
    [JsonPropertyName("playerstats")]
    public SteamPlayerStatsContainer? PlayerStats { get; set; }
}

public class SteamPlayerStatsContainer
{
    [JsonPropertyName("gameName")]
    public string? GameName { get; set; }

    [JsonPropertyName("achievements")]
    public List<SteamAchievementsDto>? Achievements { get; set; }

    [JsonPropertyName("success")]
    public bool? Success { get; set; }
}

public class SteamAchievementsDto
{
    [JsonPropertyName("apiname")]
    public string? ApiName { get; set; }

    [JsonPropertyName("achieved")]
    public int Achieved { get; set; } // This is a bool, SteamApi displays an int though

    [JsonPropertyName("unlocktime")]
    public long? UnlockTime { get; set; }
}
