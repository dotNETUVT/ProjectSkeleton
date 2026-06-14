using System.IO;
using System.Text.Json;
using System.Threading.Tasks;

namespace TheAdventure;

public interface IScoreService
{
    Task<GameStats> LoadAsync();
    Task SaveAsync(GameStats stats);
}

public sealed class ScoreService : IScoreService
{
    private const string FileName = "wordquest_stats.json";

    public async Task<GameStats> LoadAsync()
    {
        if (!File.Exists(FileName))
        {
            return new GameStats();
        }

        string json = await File.ReadAllTextAsync(FileName);
        GameStats? stats = JsonSerializer.Deserialize<GameStats>(json);

        return stats ?? new GameStats();
    }

    public async Task SaveAsync(GameStats stats)
    {
        JsonSerializerOptions options = new()
        {
            WriteIndented = true
        };

        string json = JsonSerializer.Serialize(stats, options);
        await File.WriteAllTextAsync(FileName, json);
    }
}