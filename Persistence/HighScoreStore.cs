namespace TheAdventure.Persistence;

public sealed class HighScoreStore
{
    private readonly string _filePath;

    public HighScoreStore(string filePath)
    {
        _filePath = filePath;
    }

    public int Load()
    {
        if (!File.Exists(_filePath))
        {
            return 0;
        }

        var content = File.ReadAllText(_filePath);

        if (!int.TryParse(content, out var highScore))
        {
            return 0;
        }

        return highScore;
    }

    public void Save(int score)
    {
        var directory = Path.GetDirectoryName(_filePath);

        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        File.WriteAllText(_filePath, score.ToString());
    }
}