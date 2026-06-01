namespace TheAdventure;

public enum GameState
{
    Betting,
    Dealing,
    DealerTurn,
    PlayerTurn,
    Payout,
    GameOver,
}

public enum HandResult
{
    Win,
    Lose,
    Blackjack,
    Bust,
    Push,
}

public sealed class Blackjack
{
    public Player Player {get;}
    private readonly Deck _deck;
    private readonly Dealer _dealer;
    public GameState State {get; private set;} = GameState.Betting;
    private readonly List<HandResult> _lastResults = new();
    public IReadOnlyList<HandResult> LastResults => _lastResults;
    public string Message {get; private set;} = "PLACE BET";
    public int HighScore {get; set;}

    public Blackjack(string name, int startBalance = 1000)
    {
        Player = new Player(name, startBalance);
        _deck = new Deck();
        _dealer = new Dealer();
    }

    public void IncreaseBet(int amount)
    {
        if (State != GameState.Betting) return;
        _pendingBet = Math.Clamp(_pendingBet + amount, 1, Player.Chips);
    }

    public void DecreaseBet(int amount)
    {
        if (State != GameState.Betting) return;
        _pendingBet = Math.Clamp(_pendingBet - amount, 1, Player.Chips);
    }

    public int PendingBet => _pendingBet;
    private int _pendingBet = 10;

    public void ConfirmBet()
    {
        if (State != GameState.Betting) return;

        try
        {
            Player.PlaceBet(_pendingBet);
            State = GameState.Dealing;
            Deal();
        }
        catch (InvalidBetException e)
        {
            Message = e.Message;
        }
    }

    private void Deal()
    {
        Player.NewRound();
        _dealer.NewRound();
        _lastResults.Clear();

        Player.PlayingHand.AddCard(_deck.Draw());
        _dealer.Hand.AddCard(_deck.Draw());
        Player.PlayingHand.AddCard(_deck.Draw());
        _dealer.Hand.AddCard(_deck.Draw(faceUp: false));

        State = GameState.PlayerTurn;
        Message = "HIT STAND DOUBLE OR SPLIT";

        if (Player.PlayingHand.IsBlackJack)
        {
            Message = "BLACKJACK";
            StartDealerTurn();
        }
    }

    public void Hit()
    {
        if (State != GameState.PlayerTurn) return;

        Player.PlayingHand.AddCard(_deck.Draw());

        if (Player.PlayingHand.IsBust)
        {
            Message = "BUST";
            if (!Player.NextHand())
                StartDealerTurn();
        }
    }

    public void Stand()
    {
        if (State != GameState.PlayerTurn) return;

        if (!Player.NextHand())
            StartDealerTurn();
    }

    public void DoubleDown()
    {
        if (State != GameState.PlayerTurn) return;
        if (Player.PlayingHand.Cards.Count != 2) return;

        try
        {
            Player.DoubleBet();
            Player.PlayingHand.AddCard(_deck.Draw());

            if (Player.PlayingHand.IsBust)
                Message = "BUST";

            if (!Player.NextHand())
                StartDealerTurn();
        }
        catch (InvalidBetException)
        {
            Message = "BET TOO HIGH";
        }
    }

    public void Split()
    {
        if (State != GameState.PlayerTurn) return;
        if (!Player.PlayingHand.AllowSplit) return;
        if (Player.Chips < Player.CurrentBet) return;
        Player.PlaceSplitBet();
        Player.SplitHand(_deck.Draw());
        Player.PlayingHand.AddCard(_deck.Draw());
        Message = "SPLIT HAND ONE";
    }

    private void StartDealerTurn()
    {
        State = GameState.DealerTurn;
        _dealer.PlayTurn(_deck);
        Payout();
    }

    private void Payout()
    {
        State = GameState.Payout;
        _lastResults.Clear();

        foreach (Hand hand in Player.Hands)
        {
            HandResult result = EvaluateHand(hand);
            _lastResults.Add(result);

            Player.CollectWinnings(result switch
            {
                HandResult.Blackjack => (int)(Player.CurrentBet * 2.5),
                HandResult.Win => Player.CurrentBet * 2,
                HandResult.Push => Player.CurrentBet,
                _ => 0
            });
        }

        Message = BuildResultMessage();

        if(Player.Chips > HighScore)
            HighScore = Player.Chips;

        if (Player.NoBalance)
            State = GameState.GameOver;
    }

    private HandResult EvaluateHand(Hand hand)
    {
        if (hand.IsBust) return HandResult.Bust;
        if (hand.IsBlackJack && !_dealer.Hand.IsBlackJack) return HandResult.Blackjack;
        if (_dealer.Hand.IsBust) return HandResult.Win;
        if (hand.Value > _dealer.Hand.Value) return HandResult.Win;
        if (hand.Value == _dealer.Hand.Value) return HandResult.Push;
        return HandResult.Lose;
    }

    private string BuildResultMessage() =>
        _lastResults.Aggregate("", (msg, r) => msg + r switch
        {
            HandResult.Blackjack => "BLACKJACK WIN",
            HandResult.Win => "WIN",
            HandResult.Push => "PUSH BET RETURNED",
            HandResult.Bust => "BUST",
            HandResult.Lose => "LOSE",
            _ => ""
        }).Trim();

    public void NextRound()
    {
        if (State != GameState.Payout) return;
        _pendingBet = Math.Min(_pendingBet, Player.Chips);
        State = GameState.Betting;
        Message = "PLACE BET";
    }

    public Dealer Dealer => _dealer;
}