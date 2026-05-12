using ReapersBlackjack.Persistence.Models;

namespace ReapersBlackjack.Persistence;

public sealed class HighScoreRepository : BaseRepository<SaveFile>
{
    private static readonly string DefaultPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "ReapersBlackjack",
        "highscores.json"
    );

    public HighScoreRepository(string? path = null) : base(path ?? DefaultPath) { }

    public async Task AddEntryAsync(HighScoreEntry entry)
    {
        var save = await LoadAsync();
        save.HighScores.Add(entry);

        // LINQ: keep top 10 by hands won, then by years remaining
        save.HighScores = save.HighScores
            .OrderByDescending(e => e.HandsWon)
            .ThenByDescending(e => e.YearsRemaining)
            .Take(10)
            .ToList();

        await SaveAsync(save);
    }

    public async Task<List<HighScoreEntry>> GetTopScoresAsync()
    {
        var save = await LoadAsync();
        return save.HighScores
            .OrderByDescending(e => e.HandsWon)
            .ThenByDescending(e => e.YearsRemaining)
            .ToList();
    }
}
