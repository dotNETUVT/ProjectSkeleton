namespace ReapersBlackjack.Domain;

public sealed class Deck
{
    private readonly List<Card> _cards = [];

    public int Remaining => _cards.Count;

    public Deck()
    {
        Rebuild();
    }

    public void Rebuild()
    {
        _cards.Clear();
        foreach (Suit suit in Enum.GetValues<Suit>())
        {
            foreach (Rank rank in new[]
            {
                Rank.Two, Rank.Three, Rank.Four, Rank.Five, Rank.Six,
                Rank.Seven, Rank.Eight, Rank.Nine, Rank.Ten,
                Rank.Jack, Rank.Queen, Rank.King, Rank.Ace
            })
            {
                _cards.Add(new Card(suit, rank));
            }
        }
        Shuffle();
    }

    public void Shuffle()
    {
        var rng = Random.Shared;
        for (int i = _cards.Count - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            (_cards[i], _cards[j]) = (_cards[j], _cards[i]);
        }
    }

    public Card Draw()
    {
        if (_cards.Count == 0)
            Rebuild();
        var card = _cards[^1];
        _cards.RemoveAt(_cards.Count - 1);
        return card;
    }

    public Card DrawFaceDown()
    {
        var card = Draw();
        return card with { FaceDown = true };
    }
}
