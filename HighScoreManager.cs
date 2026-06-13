using System.Text.Json;

namespace TheAdventure;

// AI-generated
/// <summary>
/// Reads and writes the high score to/from a JSON file on disk.
/// Uses async/await for non-blocking I/O and implements IDisposable
/// so callers can track its lifetime with a using statement.
/// </summary>
public sealed class HighScoreManager : IDisposable
{
    private readonly string _filePath;
    private bool _disposed;

    public HighScoreManager(string filePath)
    {
        _filePath = filePath;
    }

    /// <summary>
    /// Asynchronously loads the high score from disk.
    /// Returns 0 when no save file exists or the file is unreadable.
    /// </summary>
    public async Task<int> LoadHighScoreAsync()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        if (!File.Exists(_filePath))
            return 0;

        try
        {
            string json = await File.ReadAllTextAsync(_filePath).ConfigureAwait(false);
            HighScoreEntry? entry = JsonSerializer.Deserialize<HighScoreEntry>(json);
            return entry?.Score ?? 0;
        }
        catch (Exception)
        {
            // Corrupt or unreadable file — start fresh.
            return 0;
        }
    }

    /// <summary>Asynchronously persists <paramref name="score"/> to disk.</summary>
    public async Task SaveHighScoreAsync(int score)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        var entry = new HighScoreEntry(score, DateTime.UtcNow);
        string json = JsonSerializer.Serialize(entry, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(_filePath, json).ConfigureAwait(false);
    }

    public void Dispose()
    {
        _disposed = true;
        GC.SuppressFinalize(this);
    }
}

/// <summary>Immutable record that is serialised as the high-score JSON document.</summary>
public sealed record HighScoreEntry(int Score, DateTime AchievedAt);
// end AI-generated
