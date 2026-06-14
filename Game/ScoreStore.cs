using System.Text.Json;

namespace TheAdventure.Game;
//wrap it so its easier to debug 
public sealed class ScoreStoreException : Exception
{
    public ScoreStoreException(string message, Exception inner) : base(message, inner)
    {
    }
}

public sealed class ScoreStore
{
    private readonly string _fisierscror;

    public ScoreStore(string? path = null)
        => _fisierscror = path ?? Path.Combine(AppContext.BaseDirectory, "scorMax.json");

    public int Load()
    {
        try
        {
            if (!File.Exists(_fisierscror))
            {
                return 0;
            }

            var json = File.ReadAllText(_fisierscror);
            var data = JsonSerializer.Deserialize<ScoreData>(json);
            return data?. scorMax ?? 0;
        }
        catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
        {
            throw new ScoreStoreException($"unable to load high score '{_fisierscror}'.", ex);
        }
    }

    public void Save(int  scorMax)
    {
        try
        {
            var json = JsonSerializer.Serialize(new ScoreData( scorMax));
            File.WriteAllText(_fisierscror, json);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new ScoreStoreException($"unabld to save score to to '{_fisierscror}'.", ex);
        }
    }

    private sealed record ScoreData(int  scorMax);
}
