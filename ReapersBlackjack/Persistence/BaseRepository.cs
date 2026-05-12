using System.Text.Json;
using ReapersBlackjack.Exceptions;

namespace ReapersBlackjack.Persistence;

public abstract class BaseRepository<T>(string filePath) : IRepository<T>
    where T : new()
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    public async Task<T> LoadAsync()
    {
        if (!File.Exists(filePath))
            return new T();

        try
        {
            string json = await File.ReadAllTextAsync(filePath);
            return JsonSerializer.Deserialize<T>(json, JsonOptions) ?? new T();
        }
        catch (Exception ex)
        {
            throw new PersistenceException($"Failed to load from {filePath}", ex);
        }
    }

    public async Task SaveAsync(T data)
    {
        try
        {
            string dir = Path.GetDirectoryName(filePath) ?? ".";
            Directory.CreateDirectory(dir);
            string json = JsonSerializer.Serialize(data, JsonOptions);
            await File.WriteAllTextAsync(filePath, json);
        }
        catch (Exception ex)
        {
            throw new PersistenceException($"Failed to save to {filePath}", ex);
        }
    }
}
