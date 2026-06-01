using System.Text.Json;

namespace TheAdventure;

// persists player progress to disk as JSON between runs
public sealed class ScoreRepository
{
    private readonly string _filePath;

    private sealed record SaveData(string PlayerName, int Chips, int HighScore);

    public ScoreRepository(string filePath = "save.json")
    {
        _filePath = filePath;
    }

    // AI generated
    public async Task SaveAsync(string playerName, int chips, int highScore)
    {
        SaveData data = new(playerName, chips, highScore);
        string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(_filePath, json);
    }

    // end AI generated

    public async Task<(string PlayerName, int Chips, int HighScore)> LoadAsync()
    {
        if (!File.Exists(_filePath))
            {
                return ("Player", 1000, 0);
            }

        try
        {
            string json = await File.ReadAllTextAsync(_filePath);
            SaveData? data = JsonSerializer.Deserialize<SaveData>(json);
            return data is null ? ("Player", 1000, 0) : (data.PlayerName, data.Chips, data.HighScore);
        }
        catch (JsonException)
        {
            return ("Player", 1000, 0);
        }
    }
}