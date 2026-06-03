using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace TheAdventure;

internal interface IRepository<T> where T : class, new()
{
    Task<T> LoadAsync();
    Task SaveAsync(T item);
}

internal sealed class JsonFileRepository<T> : IRepository<T> where T : class, new()
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _options = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    public JsonFileRepository(string filePath)
    {
        _filePath = filePath;
    }

    public async Task<T> LoadAsync()
    {
        if (!File.Exists(_filePath))
        {
            return new T();
        }

        try
        {
            await using var fileStream = File.OpenRead(_filePath);
            return await JsonSerializer.DeserializeAsync<T>(fileStream, _options) ?? new T();
        }
        catch (JsonException jsonException)
        {
            var corruptPath = Path.ChangeExtension(_filePath, ".corrupt.json");
            File.Move(_filePath, corruptPath, overwrite: true);
            throw new SaveDataException("Save file is corrupted and was archived.", jsonException);
        }
    }

    public async Task SaveAsync(T item)
    {
        await using var fileStream = File.Open(_filePath, FileMode.Create, FileAccess.Write, FileShare.None);
        await JsonSerializer.SerializeAsync(fileStream, item, _options);
    }
}

internal sealed class SaveManager
{
    private readonly IRepository<GameData> _repository;

    public SaveManager(IRepository<GameData> repository)
    {
        _repository = repository;
    }

    public async Task<GameData> LoadAsync()
    {
        try
        {
            return await _repository.LoadAsync();
        }
        catch (SaveDataException)
        {
            return new GameData();
        }
    }

    public async Task SaveAsync(GameData gameData)
    {
        await _repository.SaveAsync(gameData);
    }
}

internal sealed class SaveDataException : Exception
{
    public SaveDataException(string message, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}

internal sealed class GameData
{
    public List<MatchRecord> MatchHistory { get; set; } = new();
    public int PersonalBest { get; set; }
    public int TotalRallies { get; set; }
    public int MatchesWon => MatchHistory.Count(r => r.PlayerWon);
    public int MatchesPlayed => MatchHistory.Count;
    public double AverageRallyLength => MatchHistory.Any() ? MatchHistory.Average(r => r.RallyCount) : 0;
    public MatchRecord? BestWin => MatchHistory.Where(r => r.PlayerWon).OrderByDescending(r => r.PlayerScore).ThenByDescending(r => r.RallyCount).FirstOrDefault();

    public void RecordMatch(MatchRecord record)
    {
        MatchHistory.Add(record);
        TotalRallies += record.RallyCount;
        if (record.PlayerScore > PersonalBest)
        {
            PersonalBest = record.PlayerScore;
        }
    }
}

internal sealed record MatchRecord(
    DateTime Date,
    bool PlayerWon,
    int PlayerScore,
    int OpponentScore,
    int RallyCount,
    double DurationSeconds)
{
    public string Summary => PlayerWon ? "Win" : "Loss";
}
