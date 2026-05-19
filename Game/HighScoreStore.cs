using System.Text.Json;

namespace DungeonSnake.Game;

public sealed class HighScoreStore : IHighScoreStore
{
    private readonly string _path;

    public HighScoreStore(string appName)
    {
        var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        // Store the score in the user's app data folder.
        _path = Path.Combine(appData, appName, "highscore.json");
    }

    public async Task<int> LoadAsync(CancellationToken cancellationToken = default)
    {
        if (!File.Exists(_path))
        {
            return 0;
        }

        await using var stream = File.OpenRead(_path);
        var save = await JsonSerializer.DeserializeAsync<HighScoreSave>(stream, cancellationToken: cancellationToken);
        return Math.Max(0, save?.HighScore ?? 0);
    }

    public async Task SaveAsync(int highScore, CancellationToken cancellationToken = default)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
        await using var stream = File.Create(_path);
        var save = new HighScoreSave(Math.Max(0, highScore));
        await JsonSerializer.SerializeAsync(stream, save, cancellationToken: cancellationToken);
    }

    private sealed record HighScoreSave(int HighScore);
}
