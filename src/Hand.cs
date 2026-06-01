namespace TheAdventure;

// here we'll handle the soft/hard ace logic automatically inside Value

public class Hand
{
    private readonly List<Card> _cards = new();
    public IReadOnlyList<Card> Cards => _cards;
    public bool IsEmpty => _cards.Count == 0;
    public bool IsBust => Value > 21;
    public bool IsBlackJack => Value == 21 && _cards.Count == 2;
    public bool IsSoft => _cards.Any(c => c.Rank == Rank.Ace) && RawValue() <= 21;
    public bool AllowSplit => _cards.Count == 2 && _cards[0].Rank == _cards[1].Rank;
    private int RawValue() => _cards.Where(c => c.FaceUp).Sum(c => c.BaseValue);
    public void AddCard(Card card) => _cards.Add(card);
    public void Clear() => _cards.Clear();

    public int Value
    {
        get
        {
            int total = RawValue();
            int aces = _cards.Count(c => c.Rank == Rank.Ace);
            while(total > 21 && aces > 0)
            {
                total -= 10;
                aces--;
            }
            return total;
        }
    }

    public Card RemoveLastCard()
    {
        if(_cards.Count == 0) throw new InvalidOperationException("Hand already empty, can't remove card.");
        Card card = _cards[_cards.Count - 1];
        _cards.RemoveAt(_cards.Count - 1);
        return card;
    }

    public void RevealAllCards()
    {
        for(int i = 0; i < _cards.Count; i++)
        {
            _cards[i] = _cards[i].RevealCard();
        }
    }
}