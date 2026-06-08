using System.Text.Json;

namespace TheAdventure;

public sealed class HighScoreService
{
    private const string FileName = "highscore.json";
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true};
    public async Task<int> LoadAsync()
    {
        if(!File.Exists(FileName)){
            return 0;}

        var json=await File.ReadAllTextAsync(FileName);

        if (string.IsNullOrWhiteSpace(json)) {
            return 0;}

        var data=JsonSerializer.Deserialize<HighScoreData>(json, SerializerOptions);

        if(data is null)
        {
            throw new GameException("Could not read high score data.");
        }
        return Math.Max(0, data.HighScore);
    }

    public async Task SaveAsync(int highScore)
    {
        if (highScore<0)
        {
            throw new GameException("High score cannot be negative.");}

        var data=new HighScoreData(highScore);
        var json=JsonSerializer.Serialize(data, SerializerOptions);
        await File.WriteAllTextAsync(FileName, json);
    }
}