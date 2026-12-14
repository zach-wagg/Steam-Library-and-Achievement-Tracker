SELECT
  app_id,
  name,
  playtime_forever AS playtime_minutes,
  ROUND(playtime_forever / 60.0, 1) AS playtime_hours
FROM games
ORDER BY playtime_forever DESC
LIMIT 10;
