using System.Text.Json;

namespace TheAdventure;

public record LeaderboardEntry(string Name, string Difficulty, int Score, string Date);

public class ScoreManager
{
    private static readonly string FilePath = Path.Combine(
        AppContext.BaseDirectory, "leaderboard.json");

    public List<LeaderboardEntry> Entries { get; private set; } = [];

    public void AddEntry(string name, string difficulty, int score)
    {
        Entries.Add(new LeaderboardEntry(name, difficulty, score,
            DateTime.Now.ToString("dd/MM/yy")));
    }

    public IReadOnlyList<LeaderboardEntry> GetTop(int count = 8) =>
        Entries.OrderByDescending(e => e.Score).Take(count).ToList();

    // [AI-generated start] — async JSON persistence boilerplate suggested by Claude
    public async Task LoadAsync()
    {
        try
        {
            if (File.Exists(FilePath))
            {
                var json = await File.ReadAllTextAsync(FilePath);
                Entries = JsonSerializer.Deserialize<List<LeaderboardEntry>>(json) ?? [];
            }
        }
        catch { Entries = []; }
    }

    public async Task SaveAsync()
    {
        try
        {
            var json = JsonSerializer.Serialize(Entries);
            await File.WriteAllTextAsync(FilePath, json);
        }
        catch { }
    }
    // [AI-generated end]
}
