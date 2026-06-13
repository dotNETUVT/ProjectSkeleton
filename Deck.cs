namespace TheAdventure;

public class Deck
{
    private readonly List<Card> _cards;
    private readonly int _numberOfDecks;
    private Random _random = new();

    public Deck(int numberOfDecks = 6)
    {
        _numberOfDecks = Math.Clamp(numberOfDecks, 6, 8);
        _cards = [];
        InitializeDeck(_numberOfDecks);
    }

    private void InitializeDeck(int numberOfDecks)
    {
        _cards.Clear();
        for (int deck = 0; deck < numberOfDecks; deck++)
        {
            foreach (Suit suit in Enum.GetValues(typeof(Suit)))
            {
                foreach (Rank rank in Enum.GetValues(typeof(Rank)))
                {
                    _cards.Add(new Card(rank, suit));
                }
            }
        }
        Shuffle();
    }

    public void Shuffle()
    {
        for (int i = _cards.Count - 1; i > 0; i--)
        {
            int randomIndex = _random.Next(i + 1);
            (_cards[i], _cards[randomIndex]) = (_cards[randomIndex], _cards[i]);
        }
    }

    public Card DrawCard()
    {
        if (_cards.Count < 10)
        {
            InitializeDeck(_numberOfDecks);
        }

        Card card = _cards[^1];
        _cards.RemoveAt(_cards.Count - 1);
        return card;
    }

    public Card? PeekCard()
    {
        if (_cards.Count == 0)
            return null;
        return _cards[^1];
    }

    public int CardsRemaining => _cards.Count;
    public int RemainingCards => _cards.Count;
}
