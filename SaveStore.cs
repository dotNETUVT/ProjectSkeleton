using System.Text.Json;

namespace TheAdventure;

public sealed class SaveStore<T> where T : new()
{
    private readonly string file;

    public SaveStore(string file)
    {
        this.file = file;
    }

    public T Load()
    {
        try
        {
            if (!File.Exists(file))
            {
                return new T();
            }

            var text = File.ReadAllText(file);
            return JsonSerializer.Deserialize<T>(text) ?? new T();
        }
        catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
        {
            return new T();
        }
    }

    public void Save(T data)
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        var text = JsonSerializer.Serialize(data, options);
        File.WriteAllText(file, text);
    }
}
