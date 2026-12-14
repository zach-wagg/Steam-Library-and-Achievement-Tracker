SELECT
  COUNT(*) AS total_achievements,
  SUM(CASE WHEN achieved = 1 THEN 1 ELSE 0 END) AS unlocked_achievements,
  ROUND(SUM(CASE WHEN achieved = 1 THEN 1 ELSE 0 END) * 100.0 / COUNT(*), 2) AS completion_percentage
FROM player_achievements;
