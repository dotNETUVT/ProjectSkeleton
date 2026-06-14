using System.Text.Json.Serialization;

namespace TheAdventure.Game.Persistence;


public sealed record HighScoreData(int BestScore, int TotalRuns, DateTimeOffset LastPlayed);

[JsonSerializable(typeof(HighScoreData))]
[JsonSourceGenerationOptions(WriteIndented = true)]
internal sealed partial class HighScoreJsonContext : JsonSerializerContext
{
}
