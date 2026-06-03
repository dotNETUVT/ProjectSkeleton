using System.Text.Json;
using TheAdventure.Game.Exceptions;

namespace TheAdventure.Game;

/// <summary>Persists the high score to disk between runs. Implements IDisposable.</summary>
// AI-assisted: the async/await pattern with JsonSerializer.SerializeAsync and
// the 'await using' stream disposal were written with gpts help.
public sealed class ScoreRepository : IDisposable
{
    private record HighScoreData(int Score, string Date);

    private readonly string _filePath;
    private bool _disposed;

    public int HighScore { get; private set; }

    public ScoreRepository(string filePath)
    {
        _filePath = filePath;
    }

    public async Task LoadAsync()
    {
        if (!File.Exists(_filePath)) return;
        try
        {
            await using var stream = File.OpenRead(_filePath);
            var data = await JsonSerializer.DeserializeAsync<HighScoreData>(stream);
            HighScore = data?.Score ?? 0;
        }
        catch (Exception ex)
        {
            throw new GameException("Failed to load high score.", ex);
        }
    }

    public async Task SaveAsync(int score)
    {
        if (score <= HighScore) return;
        HighScore = score;
        try
        {
            var data = new HighScoreData(score, DateTime.Now.ToString("yyyy-MM-dd"));
            await using var stream = File.Create(_filePath);
            await JsonSerializer.SerializeAsync(stream, data);
        }
        catch (Exception ex)
        {
            throw new GameException("Failed to save high score.", ex);
        }
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
    }
}
