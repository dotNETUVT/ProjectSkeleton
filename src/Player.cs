namespace TheAdventure;

public sealed class Player
{
    public string Name {get;}
    public int Chips {get; private set;}
    public int CurrentBet{get; private set;}
    private readonly List<Hand> _hands = new();
    public IReadOnlyList<Hand> Hands => _hands;
    public int PlayingHandIndex {get; private set;}
    public Hand PlayingHand => _hands[PlayingHandIndex];
    public bool NoBalance => Chips == 0;
    public bool HasSplitHands => _hands.Count > 1;

    public Player(string name, int startBalance = 1000)
    {
        Name = name;
        Chips = startBalance;
    }

    public void PlaceBet(int amount)
    {
        if(amount <= 0 || amount > Chips) throw new InvalidBetException(amount, Chips);
        CurrentBet = amount;
        Chips -= amount;
    }

    public void DoubleBet()
    {
        if(CurrentBet > Chips) throw new InvalidBetException(CurrentBet, Chips);
        Chips -= CurrentBet;
        CurrentBet *= 2;
    }

    public void CollectWinnings(int amount) => Chips += amount;

    public void NewRound()
    {
        _hands.Clear();
        _hands.Add(new Hand());
        PlayingHandIndex = 0;
    }

    public void SplitHand(Card secondCard)
    {
        Card splitCard = PlayingHand.RemoveLastCard();
        Hand newHand = new();
        newHand.AddCard(splitCard);
        newHand.AddCard(secondCard);
        _hands.Insert(PlayingHandIndex + 1, newHand);
    }

    // moves to the next hand after standing or busting on the current hand
    // return true if is a next hand, false if all hands are done
    public bool NextHand()
    {
        if(PlayingHandIndex < _hands.Count - 1)
        {
            PlayingHandIndex++;
            return true;
        }
        return false;
    }

    public void PlaceSplitBet()
    {
    if (CurrentBet > Chips)
        throw new InvalidBetException(CurrentBet, Chips);

    Chips -= CurrentBet;
    }
}