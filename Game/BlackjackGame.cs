using System;
using System.Threading.Tasks;
using Blackjack.Models;

namespace Blackjack.Game;

public class BlackjackGame
{
    public Deck Deck { get; } = new();
    public Hand PlayerHand { get; } = new();
    public Hand DealerHand { get; } = new();
    
    public int InitialMoney { get; private set; } = GameSettings.InitialMoney;
    public int Money { get; private set; } = GameSettings.InitialMoney;
    public int DealerMoney { get; private set; } = 5000;
    public int CurrentBet { get; private set; } = GameSettings.MinBet;
    
    public string RoundMessage { get; private set; } = string.Empty;
    public List<string> History { get; private set; } = new List<string>();

    public BlackjackGame()
    {
        _ = LoadHistory();
    }

    private HistoryData? _savedData = null;

    public int SavedMoney => _savedData?.Money ?? 0;

    private async Task LoadHistory()
    {
        _savedData = await HistoryManager.LoadHistoryAsync();
    }

    public void IncreaseBet()
    {
        if (State != GameState.Betting) return;
        if (CurrentBet + GameSettings.MinBet <= GameSettings.MaxBet && CurrentBet + GameSettings.MinBet <= Money)
        {
            CurrentBet += GameSettings.MinBet;
        }
    }

    public void DecreaseBet()
    {
        if (State != GameState.Betting) return;
        if (CurrentBet - GameSettings.MinBet >= GameSettings.MinBet)
        {
            CurrentBet -= GameSettings.MinBet;
        }
    }

    public void Deal()
    {
        if (State != GameState.Betting) return;
        if (CurrentBet > Money) CurrentBet = Money;
        
        Money -= CurrentBet;
        State = GameState.Dealing;
        
        PlayerHand.Clear();
        DealerHand.Clear();
        RoundMessage = string.Empty;
        
        PlayerHand.AddCard(Deck.Draw());
        DealerHand.AddCard(Deck.Draw());
        PlayerHand.AddCard(Deck.Draw());
        DealerHand.AddCard(Deck.Draw());

        if (PlayerHand.IsBlackjack)
        {
            State = GameState.RoundOver;
            EvaluateWinner();
        }
        else
        {
            State = GameState.PlayerTurn;
        }
    }

    public void Hit()
    {
        if (State != GameState.PlayerTurn) return;
        
        PlayerHand.AddCard(Deck.Draw());
        
        if (PlayerHand.IsBust)
        {
            State = GameState.RoundOver;
            EvaluateWinner();
        }
    }

    public void Stand()
    {
        if (State != GameState.PlayerTurn) return;
        State = GameState.DealerTurn;
        PlayDealer();
    }

    public void DoubleDown()
    {
        if (State != GameState.PlayerTurn || PlayerHand.Cards.Count != 2) return;
        if (Money < CurrentBet) return; // not enough Money to double
        
        Money -= CurrentBet;
        CurrentBet *= 2;
        
        PlayerHand.AddCard(Deck.Draw());
        
        if (PlayerHand.IsBust)
        {
            State = GameState.RoundOver;
            EvaluateWinner();
        }
        else
        {
            State = GameState.DealerTurn;
            PlayDealer();
        }
    }

    private void PlayDealer()
    {
        while (DealerHand.Score < 17)
        {
            DealerHand.AddCard(Deck.Draw());
        }
        
        State = GameState.RoundOver;
        EvaluateWinner();
    }

    private void EvaluateWinner()
    {
        if (PlayerHand.IsBust)
        {
            RoundMessage = "BUST! Ai pierdut.";
            DealerMoney += CurrentBet;
        }
        else if (PlayerHand.IsBlackjack && !DealerHand.IsBlackjack)
        {
            RoundMessage = "BLACKJACK! Ai castigat.";
            int profit = (int)(CurrentBet * 1.5);
            Money += CurrentBet + profit;
            DealerMoney -= profit;
        }
        else if (DealerHand.IsBust)
        {
            RoundMessage = "Dealer BUST! Ai castigat.";
            Money += CurrentBet * 2;
            DealerMoney -= CurrentBet;
        }
        else if (PlayerHand.Score > DealerHand.Score)
        {
            RoundMessage = "Ai castigat.";
            Money += CurrentBet * 2;
            DealerMoney -= CurrentBet;
        }
        else if (PlayerHand.Score < DealerHand.Score)
        {
            RoundMessage = "Ai pierdut.";
            DealerMoney += CurrentBet;
        }
        else
        {
            RoundMessage = "Egalitate (Push).";
            Money += CurrentBet; // return pariu
        }

        string resultSymbol = RoundMessage.Contains("castigat") ? "+" : (RoundMessage.Contains("pierdut") || RoundMessage.Contains("BUST") ? "-" : "=");
        string historyEntry = $"{resultSymbol} ${CurrentBet}: {RoundMessage}";
        History.Add(historyEntry);
        if (History.Count > 10) History.RemoveAt(0);
        SaveCurrentState();

        if (Money <= 0)
        {
            State = GameState.GameOver;
            RoundMessage = "Ai ramas fara bani!";
        }
        else if (DealerMoney <= 0)
        {
            DealerMoney = 0;
            State = GameState.GameOver;
            RoundMessage = "Dealerul a ramas fara bani! AI CASTIGAT TOT!";
        }
    }

    public void NewRound()
    {
        if (State != GameState.RoundOver) return;
        if (CurrentBet > GameSettings.MaxBet) CurrentBet = GameSettings.MaxBet;
        if (CurrentBet > Money) CurrentBet = Money;
        PlayerHand.Clear();
        DealerHand.Clear();
        State = GameState.Betting;
        RoundMessage = string.Empty;
    }

    public GameState State { get; private set; } = GameState.Menu;

    public void SaveCurrentState()
    {
        var data = new HistoryData { History = this.History, Money = this.Money, DealerMoney = this.DealerMoney };
        _ = HistoryManager.SaveHistoryAsync(data);
    }

    public void ContinueGame()
    {
        if (_savedData != null)
        {
            History = new List<string>(_savedData.History);
            Money = _savedData.Money;
            DealerMoney = _savedData.DealerMoney;
            CurrentBet = GameSettings.MinBet;
            PlayerHand.Clear();
            DealerHand.Clear();
            RoundMessage = string.Empty;
            State = GameState.Betting;
        }
        else if (State == GameState.Menu)
        {
            State = GameState.Betting;
        }
    }

    public void ResetGame()
    {
        Money = GameSettings.InitialMoney;
        DealerMoney = 5000;
        CurrentBet = GameSettings.MinBet;
        PlayerHand.Clear();
        DealerHand.Clear();
        History.Add("--- JOC NOU ---");
        if (History.Count > 10) History.RemoveAt(0);
        SaveCurrentState();
        State = GameState.Betting;
        RoundMessage = string.Empty;
    }
}


