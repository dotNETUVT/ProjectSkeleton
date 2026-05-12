namespace ReapersBlackjack.Domain;

public enum CurseType
{
    BlindHit,       // you get one extra card face-down at deal
    DeathsTax,      // ties count as losses
    ForcedDouble,   // must double-down when hand is 10 or 11
    CursedAces,     // aces count as 1, never 11
    ExtraToll,      // each loss costs 2 years instead of 1
    DealerPeeks     // dealer sees your cards and hits until it beats you
}

public sealed record CurseCard(CurseType Type)
{
    public string Name => Type switch
    {
        CurseType.BlindHit     => "Blind Hit",
        CurseType.DeathsTax    => "Death's Tax",
        CurseType.ForcedDouble => "Forced Double",
        CurseType.CursedAces   => "Cursed Aces",
        CurseType.ExtraToll    => "Extra Toll",
        CurseType.DealerPeeks  => "Dealer Peeks",
        _                      => "Unknown Curse"
    };

    public string Description => Type switch
    {
        CurseType.BlindHit     => "You receive one extra card face-down. You cannot see it.",
        CurseType.DeathsTax    => "Ties are no longer a draw. Death takes them.",
        CurseType.ForcedDouble => "When your hand totals 10 or 11, you must double down.",
        CurseType.CursedAces   => "Your aces are worthless — they count as 1, never 11.",
        CurseType.ExtraToll    => "Each loss costs 2 years of your life instead of 1.",
        CurseType.DealerPeeks  => "Death can see your cards. The dealer hits until it beats you.",
        _                      => ""
    };
}
