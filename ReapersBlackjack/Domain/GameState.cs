namespace ReapersBlackjack.Domain;

public enum RoundResult { PlayerWon, DealerWon, Push }

public enum PlayerAction { Hit, Stand, Double, Quit }

public sealed class GameState
{
    public Hand PlayerHand { get; } = new();
    public Hand DealerHand { get; } = new();
    public Deck Deck { get; } = new();

    public int YearsRemaining { get; private set; } = 30;
    public int HandsWon { get; private set; }
    public int HandsPlayed { get; private set; }

    public List<CurseCard> ActiveCurses { get; } = [];

    public bool IsGameOver => YearsRemaining <= 0;

    public bool HasCurse(CurseType type) =>
        ActiveCurses.Any(c => c.Type == type);

    public void AddCurse(CurseCard curse)
    {
        if (!HasCurse(curse.Type))
            ActiveCurses.Add(curse);
    }

    public void ApplyLoss()
    {
        int toll = HasCurse(CurseType.ExtraToll) ? 2 : 1;
        YearsRemaining -= toll;
        HandsPlayed++;
    }

    public void ApplyWin()
    {
        HandsWon++;
        HandsPlayed++;
    }

    public void ApplyPush()
    {
        if (HasCurse(CurseType.DeathsTax))
            ApplyLoss();
        else
            HandsPlayed++;
    }

    public void KillPlayer() => YearsRemaining = 0;

    public void NewHand()
    {
        PlayerHand.Clear();
        DealerHand.Clear();

        if (Deck.Remaining < 10)
            Deck.Rebuild();
    }
}
