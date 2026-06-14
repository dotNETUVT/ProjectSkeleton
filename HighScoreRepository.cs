using System.Text.Json;

namespace TheAdventure;

public interface IHighScoreRepository
{
    Task<int> LoadHighScoreAsync();
    Task SaveHighScoreAsync(int score);
}

public class FileHighScoreRepository : IHighScoreRepository, IDisposable
{
    private readonly string _filePath;
    private bool _disposed;

    public FileHighScoreRepository(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new GameException("High score file path cannot be empty.");
        _filePath = filePath;
    }

    // AI-generated
    public async Task<int> LoadHighScoreAsync()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        try
        {
            if (!File.Exists(_filePath))
                return 0;

            var json = await File.ReadAllTextAsync(_filePath);
            var result = TryDeserialize(json);
            return result.Success ? result.Value : 0;
        }
        catch (GameException)
        {
            throw;
        }
        catch
        {
            return 0;
        }
    }

    public async Task SaveHighScoreAsync(int score)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        try
        {
            var data = new HighScoreData { HighScore = score };
            var json = JsonSerializer.Serialize(data);
            await File.WriteAllTextAsync(_filePath, json);
        }
        catch
        {
            // fail silently — non-critical persistence
        }
    }

    private static GameResult<int> TryDeserialize(string json)
    {
        try
        {
            var data = JsonSerializer.Deserialize<HighScoreData>(json);
            return GameResult<int>.Ok(data?.HighScore ?? 0);
        }
        catch
        {
            return GameResult<int>.Fail("Corrupted high score file.");
        }
    }
    // end AI-generated

    public void Dispose()
    {
        _disposed = true;
        GC.SuppressFinalize(this);
    }

    private class HighScoreData
    {
        public int HighScore { get; set; }
    }
}
