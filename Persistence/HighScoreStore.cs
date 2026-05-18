using System.Text.Json;

namespace TheAdventure.Persistence;

public class HighScoreStore
{
    private readonly string _filePath;

    public HighScoreStore(string filePath)
    {
        _filePath = filePath;
    }

    public async Task<int> LoadAsync()
    {
        if (!File.Exists(_filePath))
        {
            return 0;
        }

        FileStream? stream = null;
        try
        {
            stream = File.OpenRead(_filePath);
            HighScore? data = await JsonSerializer.DeserializeAsync<HighScore>(stream);
            if (data == null)
            {
                return 0;
            }
            return data.Value;
        }
        catch (JsonException jsonError)
        {
            throw new SaveDataException("High score file is not valid JSON: " + _filePath, jsonError);
        }
        catch (IOException ioError)
        {
            throw new SaveDataException("Could not read high score file: " + _filePath, ioError);
        }
        finally
        {
            if (stream != null)
            {
                await stream.DisposeAsync();
            }
        }
    }

    public async Task SaveAsync(int value)
    {
        try
        {
            string? directory = Path.GetDirectoryName(_filePath);
            if (directory != null && directory.Length > 0 && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            HighScore data = new HighScore();
            data.Value = value;

            FileStream stream = File.Create(_filePath);
            try
            {
                await JsonSerializer.SerializeAsync(stream, data);
            }
            finally
            {
                await stream.DisposeAsync();
            }
        }
        catch (IOException ioError)
        {
            throw new SaveDataException("Could not write high score file: " + _filePath, ioError);
        }
    }
}