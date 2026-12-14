using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Data.Sqlite;
using SteamTracker.Models;

namespace Database.Services;

public class DatabaseService
{
    private readonly string connectionString = "Data Source=steam_tracker.db";

    private async Task<SqliteConnection> GetOpenConnectionAsync()
    {
        SqliteConnection connection = new SqliteConnection(connectionString);
        await connection.OpenAsync();
        await connection.ExecuteAsync("PRAGMA foreign_keys = ON;");
        return connection;
    }

    public async Task InitializeDatabaseAsync()
    {
        using var connection = await GetOpenConnectionAsync();
        string sqlInitTables = """
            CREATE TABLE IF NOT EXISTS games (
                app_id INT PRIMARY KEY,
                title TEXT NOT NULL,
                playtime_forever INT NOT NULL DEFAULT 0,
                playtime_2weeks INT,
                has_community_visible_stats INT NOT NULL DEFAULT 0,
                last_synced_at TEXT
            );
            CREATE TABLE IF NOT EXISTS player_achievements (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                app_id INT NOT NULL,
                api_name TEXT NOT NULL,
                achieved INT NOT NULL DEFAULT 0,
                unlock_time INT,
                FOREIGN KEY (app_id) REFERENCES games(app_id) ON DELETE CASCADE,
                UNIQUE(app_id, api_name)
            );
            CREATE TABLE IF NOT EXISTS ingestion_runs (
                run_id INTEGER PRIMARY KEY AUTOINCREMENT,
                started_at TEXT NOT NULL,
                completed_at TEXT,
                games_synced_count INT DEFAULT 0,
                achievements_synced_count INT DEFAULT 0,
                status TEXT NOT NULL
            );
            CREATE INDEX IF NOT EXISTS idx_achievements_app_id ON player_achievements(app_id);
            CREATE INDEX IF NOT EXISTS idx_achievements_achieved ON player_achievements(achieved);
            """;
        await connection.ExecuteAsync(sqlInitTables);
    }

    public async Task UpsertGamesAsync(List<SteamGameDto> games)
    {
        using var connection = await GetOpenConnectionAsync();
        string upsert = """
              INSERT INTO games (app_id, title, playtime_forever, playtime_2weeks, has_community_visible_stats, last_synced_at)
              VALUES (@AppId, @Name, @PlaytimeForever, @Playtime2Weeks, COALESCE(@HasCommunityVisibleStats, 0), CURRENT_TIMESTAMP)
              ON CONFLICT (app_id) DO UPDATE SET
                title = excluded.title,
                playtime_forever = excluded.playtime_forever,
                playtime_2weeks = excluded.playtime_2weeks,
                has_community_visible_stats = COALESCE(excluded.has_community_visible_stats, 0),
                last_synced_at = CURRENT_TIMESTAMP;
            """;
        await connection.ExecuteAsync(upsert, games);
    }

    public async Task UpsertAchievementsAsync(
        int appId,
        List<SteamAchievementsDto> player_achievements
    )
    {
        using var connection = await GetOpenConnectionAsync();
        string upsert = """
              INSERT INTO player_achievements (app_id, api_name, achieved, unlock_time)
              VALUES (@AppId, @ApiName, @Achieved, @UnlockTime)
              ON CONFLICT (app_id, api_name) DO UPDATE SET
                achieved = excluded.achieved,
                unlock_time = excluded.unlock_time;
            """;

        var achievementParams = player_achievements.Select(a => new
        {
            AppId = appId,
            ApiName = a.ApiName,
            Achieved = a.Achieved,
            UnlockTime = a.UnlockTime,
        });
        await connection.ExecuteAsync(upsert, achievementParams);
    }

    public async Task InsertIngestionRunAsync(
        DateTime startedAt,
        DateTime completedAt,
        int gamesSyncedCount,
        int achievementsSyncedCount,
        string status
    )
    {
        using var connection = await GetOpenConnectionAsync();
        string insert = """
              INSERT INTO ingestion_runs (started_at, completed_at, games_synced_count, achievements_synced_count, status)
              VALUES (@StartedAt, @CompletedAt, @GamesSyncedCount, @AchievementsSyncedCount, @Status);
            """;
        await connection.ExecuteAsync(
            insert,
            new
            {
                StartedAt = startedAt.ToString("yyyy-MM-dd HH:mm:ss"),
                CompletedAt = completedAt.ToString("yyyy-MM-dd HH:mm:ss"),
                GamesSyncedCount = gamesSyncedCount,
                AchievementsSyncedCount = achievementsSyncedCount,
                Status = status,
            }
        );
    }

    public async Task<BacklogStatsDto> GetBacklogStatsAsync()
    {
        using var connection = await GetOpenConnectionAsync();
        string sql = """
              SELECT
                COUNT(*) as TotalGames,
                SUM(CASE WHEN playtime_forever = 0 THEN 1 ELSE 0 END) as UnplayedGames,
                ROUND(SUM(CASE WHEN playtime_forever = 0 THEN 1 ELSE 0 END) * 100.0 / COUNT(*), 2) AS BacklogPercentage
              FROM games;
            """;
        return await connection.QuerySingleAsync<BacklogStatsDto>(sql);
    }

    public async Task<IEnumerable<TopPlayedGameDto>> GetTopPlayedGamesAsync(int limit = 10)
    {
        using var connection = await GetOpenConnectionAsync();
        string sql = """
              SELECT
                app_id AS AppId,
                title AS Title,
                playtime_forever AS PlaytimeMinutes,
                ROUND(playtime_forever / 60.0, 1) AS PlaytimeHours
              FROM games
              ORDER BY playtime_forever DESC
              LIMIT @Limit;
            """;
        return await connection.QueryAsync<TopPlayedGameDto>(sql, new { Limit = limit });
    }

    public async Task<AchievementCompletionDto> GetAchievementCompletionAsync()
    {
        using var connection = await GetOpenConnectionAsync();
        string sql = """
              SELECT
                COUNT(*) AS TotalAchievements,
                SUM(CASE WHEN achieved = 1 THEN 1 ELSE 0 END) AS UnlockedAchievements,
                ROUND(SUM(CASE WHEN achieved = 1 THEN 1 ELSE 0 END) * 100.0 / COUNT(*), 2) AS CompletionPercentage
              FROM player_achievements;
            """;
        return await connection.QuerySingleAsync<AchievementCompletionDto>(sql);
    }
}
