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
    string 
  }
}
