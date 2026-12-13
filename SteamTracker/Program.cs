using Database.Services;

DatabaseService dbService = new DatabaseService();

await dbService.InitializeDatabaseAsync();
Console.WriteLine("Database schema initialized successfully!");
