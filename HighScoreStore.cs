namespace TheAdventure;

public class HighScoreException : Exception
{
    public HighScoreException(string message, Exception inner)
        : base(message, inner)
    {
    }
}

public static class HighScoreStore
{
    private static readonly string FilePath =
        Path.Combine(AppContext.BaseDirectory, "highscore.txt");

    // AI-generated
    public static int Load()
    {
        try
        {
            if (!File.Exists(FilePath))
            {
                return 0;
            }

            string text = File.ReadAllText(FilePath).Trim();
            return int.TryParse(text, out int value) ? value : 0;
        }
        catch (IOException ex)
        {
            throw new HighScoreException("Could not read the high score file.", ex);
        }
    }

    public static void Save(int score)
    {
        try
        {
            File.WriteAllText(FilePath, score.ToString());
        }
        catch (IOException ex)
        {
            throw new HighScoreException("Could not write the high score file.", ex);
        }
    }
    // end AI-generated
}
