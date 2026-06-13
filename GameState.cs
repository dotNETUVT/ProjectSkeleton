using System.Text.Json;

namespace TheAdventure;

public class GameState
{
    private const string SaveFilePath = "blackjack_save.json";

    public const decimal StartingBalance = 1000m;

    public decimal Balance { get; set; } = StartingBalance;
    public decimal TotalWinnings { get; set; } = 0;
    public int GamesPlayed { get; set; } = 0;
    public int GamesWon { get; set; } = 0;

    public int HandsPlayed { get; set; } = 0;
    public int HandsWon { get; set; } = 0;
    public int HandsLost { get; set; } = 0;
    public int HandsPush { get; set; } = 0;

    public int PowerupsUsed { get; set; } = 0;

    public int CurrentLevel { get; set; } = 0;
    public decimal OpponentBalance { get; set; } = 0m;
    public bool IsCampaignMode { get; set; } = false;
    public decimal MaxBalanceDuringSession { get; set; } = StartingBalance;
    public int CampaignLevelsCompleted { get; set; } = 0;

    public DateTime? CampaignStartTime { get; set; } = null;
    public DateTime? CampaignEndTime { get; set; } = null;
    public bool IsMuted { get; set; } = false;

    public void Reset(bool resetStats = true)
    {
        Balance = StartingBalance;
        TotalWinnings = 0;
        OpponentBalance = 0m;
        CurrentLevel = 0;
        IsCampaignMode = false;
        MaxBalanceDuringSession = StartingBalance;
        CampaignStartTime = null;
        CampaignEndTime = null;
        if (resetStats)
        {
            GamesPlayed = 0;
            GamesWon = 0;
            HandsPlayed = 0;
            HandsWon = 0;
            HandsLost = 0;
            HandsPush = 0;
            CampaignLevelsCompleted = 0;
            PowerupsUsed = 0;
        }
        Save();
    }

    public void Save()
    {
        var json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(SaveFilePath, json);
    }

    public decimal GetHandWinRate() => HandsPlayed > 0 ? (decimal)HandsWon / HandsPlayed : 0;
}
