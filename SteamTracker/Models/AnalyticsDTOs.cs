namespace SteamTracker.Models
{
    public class BacklogStatsDto
    {
        public int TotalGames { get; set; }
        public int UnplayedGames { get; set; }
        public double BacklogPercentage { get; set; }
    }

    public class TopPlayedGameDto
    {
        public int AppId { get; set; }
        public string Title { get; set; } = string.Empty;
        public int PlaytimeMinutes { get; set; }
        public double PlaytimeHours { get; set; }
    }

    public class AchievementCompletionDto
    {
        public int TotalAchievements { get; set; }
        public int UnlockedAchievements { get; set; }
        public double CompletionPercentage { get; set; }
    }
}
