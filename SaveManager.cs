using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;

namespace TheAdventure;

public record GameStats(int HighScore, int LifetimeKills, double TotalPlayTime);

public static class SaveManager
{
    private const string SaveFileName = "savegame.json";

    public static async Task SaveStatsAsync(GameStats stats)
    {
        try
        {
            var json = JsonSerializer.Serialize(stats);
            await File.WriteAllTextAsync(SaveFileName, json);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Console.Error.WriteLine($"[Save Error] Could not save game statistics: {ex.Message}");
        }
    }

    public static async Task<GameStats> LoadStatsAsync()
    {
        try
        {
            if (File.Exists(SaveFileName))
            {
                var json = await File.ReadAllTextAsync(SaveFileName);
                var stats = JsonSerializer.Deserialize<GameStats>(json);
                if (stats != null)
                {
                    return stats;
                }
            }
        }
        catch (JsonException jsonEx)
        {
            Console.Error.WriteLine($"[Load Error] Save file is corrupted or has an invalid format: {jsonEx.Message}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Console.Error.WriteLine($"[Load Error] Could not access the save file: {ex.Message}");
        }

        // Return default stats if loading fails
        return new GameStats(0, 0, 0.0);
    }
}