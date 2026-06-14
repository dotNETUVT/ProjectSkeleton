namespace TheAdventure;

public sealed record GameStats
{
    public int GamesPlayed { get; init; }
    public int GamesWon { get; init; }
    public int BestScore { get; init; }

    public double WinRate => GamesPlayed == 0 ? 0 : (double)GamesWon / GamesPlayed * 100;
}