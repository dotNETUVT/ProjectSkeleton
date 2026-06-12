using System.Text.Json;

namespace TheAdventure;

public sealed class HighScoreStore
{
    private readonly string _fileName;

    public HighScoreStore(string fileName)
    {
        _fileName = fileName;
    }

    public async Task<ScoreData> LoadAsync()
    {
        if (!File.Exists(_fileName))
        {
            return new ScoreData(0);
        }

        await using var stream = File.OpenRead(_fileName);
        var scoreData = await JsonSerializer.DeserializeAsync<ScoreData>(stream);
        return scoreData ?? new ScoreData(0);
    }

    public async Task SaveAsync(ScoreData scoreData)
    {
        await using var stream = File.Create(_fileName);
        await JsonSerializer.SerializeAsync(stream, scoreData, new JsonSerializerOptions
        {
            WriteIndented = true,
        });
    }
}

