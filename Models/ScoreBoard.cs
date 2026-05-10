using System.Text.Json;

namespace TheAdventure.Models;

public record HighScoreEntry(Difficulty Difficulty, int BestTimeSeconds, DateTime Date)
{
    public string DifficultyLabel => Difficulty.ToString();
    public string DateLabel => Date.ToString("yyyy-MM-dd");
}

public sealed class ScoreBoard
{
    private static readonly string SavePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "TheAdventure",
        "scores.json"
    );

    private List<HighScoreEntry> Entries { get; set; } = [];

    internal ScoreBoard() { }

    public static ScoreBoard Load()
    {
        var board = new ScoreBoard();
        try
        {
            if (File.Exists(SavePath))
            {
                var json = File.ReadAllText(SavePath);
                board.Entries = JsonSerializer.Deserialize<List<HighScoreEntry>>(json) ?? [];
            }
        }
        catch (Exception ex)
        {
            throw new SaveDataException("Failed to load high scores.", ex);
        }

        return board;
    }

    public void TrySubmit(Difficulty difficulty, int elapsedSeconds)
    {
        var existing = Entries.FirstOrDefault(e => e.Difficulty == difficulty);
        if (existing is not null && elapsedSeconds >= existing.BestTimeSeconds)
            return;
        {
            Entries.RemoveAll(e => e.Difficulty == difficulty);
            Entries.Add(new HighScoreEntry(difficulty, elapsedSeconds, DateTime.Now));
            Save();
        }
    }

    public int? BestTime(Difficulty difficulty) =>
        Entries.FirstOrDefault(e => e.Difficulty == difficulty)?.BestTimeSeconds;

    private void Save()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(SavePath)!);
            File.WriteAllText(SavePath, JsonSerializer.Serialize(Entries));
        }
        catch (Exception ex)
        {
            throw new SaveDataException("Failed to save high scores.", ex);
        }
    }
}
