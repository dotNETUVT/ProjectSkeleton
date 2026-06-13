namespace TheAdventure;

public class Hand
{
    private readonly List<Card> _cards = [];

    public IReadOnlyList<Card> Cards => _cards.AsReadOnly();

    public void AddCard(Card card)
    {
        _cards.Add(card);
    }

    public void Clear()
    {
        _cards.Clear();
    }

    public Card RemoveAt(int index)
    {
        if (index < 0 || index >= _cards.Count)
            throw new ArgumentOutOfRangeException(nameof(index));

        var card = _cards[index];
        _cards.RemoveAt(index);
        return card;
    }

    public int GetValue()
    {
        int value = _cards.Sum(c => c.GetValue());
        int aces = _cards.Count(c => c.Rank == Rank.Ace);

        while (value > 21 && aces > 0)
        {
            value -= 10;
            aces--;
        }

        return value;
    }

    public bool IsBusted => GetValue() > 21;

    public bool IsBlackjack => _cards.Count == 2 && GetValue() == 21;

    public override string ToString()
    {
        return $"[{string.Join(", ", _cards)}] = {GetValue()}";
    }
}
