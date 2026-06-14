using System.Text.Json;

namespace TheAdventure.Game.Persistence;


public sealed class ScoreStore
{
    private readonly string _filePath;

    public ScoreStore(string filePath)
    {
        _filePath = filePath;
    }

    public string FilePath => _filePath;

    public async Task<HighScoreData> LoadAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            if (!File.Exists(_filePath))
            {
                return new HighScoreData(0, 0, DateTimeOffset.MinValue);
            }

            await using var stream = File.OpenRead(_filePath);
            var data = await JsonSerializer
                .DeserializeAsync(stream, HighScoreJsonContext.Default.HighScoreData, cancellationToken)
                .ConfigureAwait(false);

            return data ?? new HighScoreData(0, 0, DateTimeOffset.MinValue);
        }
        catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
        {
            Console.Error.WriteLine($"[ScoreStore] Could not load high score: {ex.Message}");
            return new HighScoreData(0, 0, DateTimeOffset.MinValue);
        }
    }

    public async Task SaveAsync(HighScoreData data, CancellationToken cancellationToken = default)
    {
        try
        {
            var directory = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            await using var stream = File.Create(_filePath);
            await JsonSerializer
                .SerializeAsync(stream, data, HighScoreJsonContext.Default.HighScoreData, cancellationToken)
                .ConfigureAwait(false);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Console.Error.WriteLine($"[ScoreStore] Could not save high score: {ex.Message}");
        }
    }
}
