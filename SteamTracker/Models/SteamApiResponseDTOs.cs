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

// Example JSON
// {
//   "response": {
//        "game_count": 42,
//        "games": [
//           {
//              "appid": 440,
//              "name": "Team Fortress 2",
//              "playtime_forever": 1250,
//              "playtime_2weeks": 15,
//              "has_community_visible_stats": true
//           }
//         ]
//    }
// }

public class SteamAchievementsDto
{
    [JsonPropertyName("apiname")]
    public string? ApiName { get; set; }

    [JsonPropertyName("achieved")]
    public int Achieved { get; set; } // This is a bool, SteamApi displays an int though

    [JsonPropertyName("unlocktime")]
    public long? UnlockTime { get; set; }
}

// Example JSON
// {
//   "playerstats": {
//      "gameName": "Team Fortress 2",
//      "achievements": [
//          {
//              "apiname": "TF_PLAY_GAME_EVERY_CLASS",
//              "achieved": 1,
//              "unlocktime": 1609459200
//          }
//       ],
//      "success": true
//    }
// }
