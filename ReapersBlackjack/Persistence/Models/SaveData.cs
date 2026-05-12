namespace ReapersBlackjack.Persistence.Models;

public sealed class HighScoreEntry
{
    public string Name { get; set; } = "???";
    public int HandsWon { get; set; }
    public int HandsPlayed { get; set; }
    public int YearsRemaining { get; set; }
    public DateTime Date { get; set; }
}

public sealed class SaveFile
{
    public List<HighScoreEntry> HighScores { get; set; } = [];
}
