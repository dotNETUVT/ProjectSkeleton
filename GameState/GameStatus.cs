namespace TheAdventure.GameState;

public enum GameStatus
{
    MainMenu,
    Playing,
    LevelComplete,
    Won,
    Lost,
}

public record ScoreEntry(string PlayerName, int Score, int LevelsCompleted, DateTime AchievedAt)
{
    // formats one line for the high score screen, e.g. "2026-06-12  Player        9450  3 level(s)"
    public string DisplayLine => $"{AchievedAt:yyyy-MM-dd}  {PlayerName,-12}  {Score,7}  {LevelsCompleted} level(s)";
}
