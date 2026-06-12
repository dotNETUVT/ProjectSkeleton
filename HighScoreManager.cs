namespace TheAdventure;

public static class HighScoreManager
{
    private const string FilePath = "highscore.txt";

    public static int Load()
    {
        if (!File.Exists(FilePath)) return 0;
        return int.TryParse(File.ReadAllText(FilePath).Trim(), out var score) ? score : 0;
    }

    public static void Save(int score)
    {
        File.WriteAllText(FilePath, score.ToString());
    }
}
