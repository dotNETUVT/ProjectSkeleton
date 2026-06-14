using System.Text.Json;
using HarvestRush.Interfaces;

namespace HarvestRush.Data;

public sealed class SaveManager : ISaveable, IDisposable
{
    private readonly string _path;
    private readonly SemaphoreSlim _gate = new(1, 1);
    private bool _disposed;

    public SaveManager(string path)
    {
        _path = path;
    }

    public async Task<int> LoadAsync()
    {
        if (!File.Exists(_path))
        {
            return 0;
        }

        try
        {
            string json = await File.ReadAllTextAsync(_path);
            SaveData? data = JsonSerializer.Deserialize<SaveData>(json);
            if (data == null)
            {
                return 0;
            }

            return data.HighScore;
        }
        catch (JsonException)
        {
            return 0;
        }
        catch (IOException)
        {
            return 0;
        }
    }

    public async Task SaveAsync(int highScore)
    {
        await _gate.WaitAsync();
        try
        {
            string json = JsonSerializer.Serialize(new SaveData { HighScore = highScore });
            await File.WriteAllTextAsync(_path, json);
        }
        catch (IOException)
        {
        }
        finally
        {
            _gate.Release();
        }
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _gate.Dispose();
        _disposed = true;
    }

    private sealed class SaveData
    {
        public int HighScore { get; set; }
    }
}
