using System.Text.Json;
using TheAdventure.Exceptions;
using TheAdventure.GameState;

namespace TheAdventure.Services;

public class ScoreService
{
    private const int MaxScores = 10;

    private static readonly JsonSerializerOptions jsonOptions = new JsonSerializerOptions
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    };

    private string filePath;

    public ScoreService(string? filePath = null)
    {
        if (filePath != null)
        {
            this.filePath = filePath;
        }
        else
        {
            string folder = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            this.filePath = Path.Combine(folder, "DungeonEscape", "highscores.json");
        }

        string? directory = Path.GetDirectoryName(this.filePath);
        if (directory != null)
        {
            Directory.CreateDirectory(directory);
        }
    }

    // AI-generated
    public async Task<IReadOnlyList<ScoreEntry>> LoadAsync()
    {
        if (!File.Exists(filePath))
        {
            // first time running the game, no scores yet
            return new List<ScoreEntry>();
        }

        try
        {
            using var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, true);

            var scores = await JsonSerializer.DeserializeAsync<List<ScoreEntry>>(stream, jsonOptions);

            if (scores == null)
            {
                scores = new List<ScoreEntry>();
            }

            // sort highest score first
            return scores.OrderByDescending(s => s.Score).ToList();
        }
        catch (JsonException ex)
        {
            throw new ScorePersistenceException("the high score file looks corrupted", ex);
        }
        catch (IOException ex)
        {
            throw new ScorePersistenceException("could not read the high score file", ex);
        }
    }

    public async Task SaveAsync(ScoreEntry entry)
    {
        List<ScoreEntry> scores;

        try
        {
            var existing = await LoadAsync();
            scores = existing.ToList();
        }
        catch (ScorePersistenceException)
        {

            scores = new List<ScoreEntry>();
        }

        scores.Add(entry);

        // only keep the top N scores
        var topScores = scores.OrderByDescending(s => s.Score).Take(MaxScores).ToList();

        try
        {
            using var stream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None, 4096, true);
            await JsonSerializer.SerializeAsync(stream, topScores, jsonOptions);
        }
        catch (IOException ex)
        {
            throw new ScorePersistenceException("could not write the high score file", ex);
        }
    }
    // end AI-generated
}
