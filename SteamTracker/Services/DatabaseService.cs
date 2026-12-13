using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using Dapper;

namespace Database.Services;

public class DatabaseService {
  private readonly string connectionString="Data Source=steam_tracker.db";

  private async Task<SqliteConnection> GetOpenConnectionAsync() {
    SqliteConnection connection = new SqliteConnection(connectionString);
    await connection.OpenAsync();
    await connection.ExecuteAsync("PRAGMA foreign_keys = ON;");
    return connection;
  }

  public async Task InitializeDatabaseAsync() {
    using var connection = await GetOpenConnectionAsync();
    string sqlInitTables =
      """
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
}
