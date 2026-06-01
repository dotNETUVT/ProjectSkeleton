namespace TheAdventure;

public sealed class Deck
{
    private readonly List<Card> _cards;

    public int RemainingCards => _cards.Count;

    private void Shuffle()
    {
        for(int i = _cards.Count - 1; i > 0; i--)
        {
            int j = Random.Shared.Next(i + 1);
            (_cards[i], _cards[j]) = (_cards[j], _cards[i]);
        }
    }

    public Deck(int deckCount = 6)
    {
        _cards = Enum.GetValues<Suit>().SelectMany(suit => Enum.GetValues<Rank>().Select(rank => new Card(suit, rank))).SelectMany(card => Enumerable.Repeat(card, deckCount)).ToList();
        Shuffle();
    }

    public Card Draw(bool faceUp = true)
    {
        if (_cards.Count == 0)
            throw new InvalidOperationException("Deck is empty.");

        Card card = _cards[^1];
        _cards.RemoveAt(_cards.Count - 1);
        return card with { FaceUp = faceUp };
    }
}