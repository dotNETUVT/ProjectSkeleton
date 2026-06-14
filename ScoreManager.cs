using System.Text.Json;

namespace TheAdventure;

/// <summary>
/// Persists the high score to a JSON file on disk.
/// </summary>
public sealed class ScoreManager
{
    private readonly string _filePath;

    public int HighScore { get; private set; }

    public ScoreManager(string filePath = "highscore.json")
    {
        _filePath = filePath;
        Load();
    }

    /// <summary>
    /// Updates the high score if <paramref name="score"/> beats the current record.
    /// Returns true if a new record was set.
    /// </summary>
    public bool TryUpdateHighScore(int score)
    {
        if (score <= HighScore)
        {
            return false;
        }

        HighScore = score;
        Save();
        return true;
    }

    private void Load()
    {
        try
        {
            if (!File.Exists(_filePath)) return;

            var json = File.ReadAllText(_filePath);
            var data = JsonSerializer.Deserialize<ScoreData>(json);
            HighScore = data?.HighScore ?? 0;
        }
        catch (JsonException)
        {
            HighScore = 0;
        }
    }

    private void Save()
    {
        var data = new ScoreData { HighScore = HighScore };
        var json = JsonSerializer.Serialize(data);
        File.WriteAllText(_filePath, json);
    }

    /// <summary>
    /// Internal data class used for JSON serialization.
    /// </summary>
    private sealed class ScoreData
    {
        public int HighScore { get; set; }
    }
}