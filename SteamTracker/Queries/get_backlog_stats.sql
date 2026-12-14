SELECT
  COUNT(*) as TotalGames,
  SUM(CASE WHEN playtime_forever = 0 THEN 1 ELSE 0 END) as UnplayedGames,
  ROUND(SUM(CASE WHEN playtime_forever = 0 THEN 1 ELSE 0 END) * 100.0 / COUNT(*), 2) AS BacklogPercentage
FROM games;
