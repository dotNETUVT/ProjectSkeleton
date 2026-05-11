namespace TheAdventure;

public class GameStats
{
    public int LevelAtDeath { get; set; }
    public int WavesCompleted { get; set; }
    public int EnemiesDefeated { get; set; }
    public int TotalDamageDealt { get; set; }
    public int TotalXPCollected { get; set; }
    public float TimeElapsedSeconds { get; set; }
    public int FinalScore { get; set; }
    public string Rank { get; set; } = "D";
    public int HighScore { get; set; }
    public bool IsNewHighScore { get; set; }
    public void ComputeRank()
    {
        if (FinalScore >= 10000) Rank = "S";
        else if (FinalScore >= 5000) Rank = "A";
        else if (FinalScore >= 2000) Rank = "B";
        else if (FinalScore >= 1000) Rank = "C";
        else Rank = "D";
    }
}