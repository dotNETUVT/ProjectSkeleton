// AI-generated
using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Blackjack.Game;

public class HistoryData
{
    public List<string> History { get; set; } = new List<string>();
    public int Money { get; set; } = 1000;
    public int DealerMoney { get; set; } = 5000;
}

public static class HistoryManager
{
    private const string FileName = "history.json";

    public static async Task<HistoryData> LoadHistoryAsync()
    {
        if (!File.Exists(FileName))
            return new HistoryData();

        try
        {
            string json = await File.ReadAllTextAsync(FileName);
            var data = JsonSerializer.Deserialize<HistoryData>(json);
            return data ?? new HistoryData();
        }
        catch (Exception)
        {
            return new HistoryData();
        }
    }

    public static async Task SaveHistoryAsync(HistoryData data)
    {
        var json = JsonSerializer.Serialize(data);
        await File.WriteAllTextAsync(FileName, json);
    }
}
// end AI-generated

