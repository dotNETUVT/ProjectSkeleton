namespace ReapersBlackjack.Domain;

public sealed class Hand
{
    private readonly List<Card> _cards = [];

    public IReadOnlyList<Card> Cards => _cards;

    public void Add(Card card) => _cards.Add(card);

    public void Clear() => _cards.Clear();

    public bool IsBust => BestValue > 21;

    public bool IsBlackjack => _cards.Count == 2 && BestValue == 21;

    // LINQ: aggregate with Ace adjustment
    public int BestValue => GetValue(cursedAces: false);

    public int GetValue(bool cursedAces)
    {
        int total = _cards
            .Where(c => !c.FaceDown)
            .Sum(c => c.BaseValue);

        // CursedAces: treat every ace as 1 (BaseValue is 11, subtract 10 immediately)
        int aces = _cards.Count(c => !c.FaceDown && c.Rank == Rank.Ace);

        if (cursedAces)
        {
            total -= aces * 10;
        }
        else
        {
            while (total > 21 && aces > 0)
            {
                total -= 10;
                aces--;
            }
        }
        return total;
    }

    public int VisibleValue => BestValue;

    public bool HasPair =>
        _cards.Count == 2 && _cards[0].Rank == _cards[1].Rank;

    public void RevealAll()
    {
        for (int i = 0; i < _cards.Count; i++)
            _cards[i] = _cards[i] with { FaceDown = false };
    }
}
