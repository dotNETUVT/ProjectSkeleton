namespace TheAdventure;

public sealed class HighScoreStore
{
    private readonly string _path;

    public HighScoreStore(string fileName)
    {
        _path = Path.Combine(AppContext.BaseDirectory, fileName);
    }

    public async Task<int> LoadAsync()
    {
        try
        {
            if (!File.Exists(_path))
            {
                return 0;
            }

            var text = await File.ReadAllTextAsync(_path);
            return int.TryParse(text.Trim(), out var score) ? Math.Max(0, score) : 0;
        }
        catch (IOException ex)
        {
            throw new HighScoreException("Could not read the high-score file.", ex);
        }
    }

    public async Task SaveAsync(int score)
    {
        try
        {
            await File.WriteAllTextAsync(_path, score.ToString());
        }
        catch (IOException ex)
        {
            throw new HighScoreException("Could not write the high-score file.", ex);
        }
    }
}

public sealed class HighScoreException : Exception
{
    public HighScoreException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
