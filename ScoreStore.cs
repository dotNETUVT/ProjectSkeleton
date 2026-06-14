using System.Globalization;

namespace TheAdventure;

public sealed class ScoreStore
{
    private readonly string filePath;

    public ScoreStore(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("Score file path cannot be empty.", nameof(filePath));
        }

        this.filePath = filePath;
    }

    public async Task<int> LoadHighScoreAsync()
    {
        if (!File.Exists(filePath))
        {
            return 0;
        }

        var text = await File.ReadAllTextAsync(filePath);

        return int.TryParse(text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var score)
            ? score
            : 0;
    }

    public async Task SaveHighScoreAsync(int score)
    {
        var text = score.ToString(CultureInfo.InvariantCulture);
        await File.WriteAllTextAsync(filePath, text);
    }
}