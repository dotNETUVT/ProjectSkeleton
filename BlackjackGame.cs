using System.Text.Json;
namespace TheAdventure;

public class BlackjackGame
{
    // the current state of the game, set to private to prevent modications
    public Deck Deck { get; private set; } = new();
    public List<Card> PlayerHand { get; private set; } = new();
    public List<Card> DealerHand { get; private set; } = new();
    public GameState State { get; private set; } = GameState.GameOver; //start with game over to allow betting befor the game
    
    public int PlayerChips { get; set; }
    public int HighScore { get; private set; }
    public int CurrentBet { get; private set; } = 100; //initially set to 100, can be changed before a new hand is drawn
    public string Message { get; private set; } = "Press SPACE to start!";
    
    // the place where the game is saved so the data isn't lost between games
    private const string SaveFile = "savegame.json";

    public BlackjackGame()
    {
        LoadState();
    }

// increases or decreases the bet only if the game isn't currently going and the bet isn't higher than the player's chips or lower then the minimum bet
    public void IncreaseBet()
    {
        if (State == GameState.GameOver && CurrentBet + 100 <= PlayerChips) CurrentBet += 100;
    }

    public void DecreaseBet()
    {
        if (State == GameState.GameOver && CurrentBet - 100 >= 100) CurrentBet -= 100;
    }


    public void StartNewHand()
    {
        if (PlayerChips == 0) { PlayerChips = 1000; CurrentBet = 100; }  // resets the chips and bet if the plaer doesn't have anymore
        if (PlayerChips < CurrentBet) CurrentBet = PlayerChips; //sets the bet to be equal to the chips if the chips are lower than the bet

        Deck.Shuffle();
        PlayerHand.Clear();
        DealerHand.Clear();
        
        //draws the first 2 cards
        PlayerHand.Add(Deck.Draw());
        DealerHand.Add(Deck.Draw());
        PlayerHand.Add(Deck.Draw());
        DealerHand.Add(Deck.Draw());

        State = GameState.PlayerTurn;
        Message = "Your turn! Press H to Hit or S to Stand.";
    }

    // calculates the score of a hand, taking into account the fact that aces can be either 1 or 11
    public void Hit()
    {
        if (State != GameState.PlayerTurn) return;
        
        PlayerHand.Add(Deck.Draw());
        int score = CalculateScore(PlayerHand);
        
        //ensures that the game has a losing condition
        if (score > 21)
        {
            PlayerChips -= CurrentBet;
            State = GameState.GameOver;
            Message = "Bust! You went over 21. Press SPACE to play again.";
            CheckHighScore();
        }
        else
        {
            Message = $"You hit! Hand value is now {score}.";
        }
    }

    public void Stand()
    {
        if (State != GameState.PlayerTurn) return;
        State = GameState.DealerTurn;
        PlayDealerHand();
    }

    private void PlayDealerHand()
    {
        while (CalculateScore(DealerHand) < 17)
        {
            DealerHand.Add(Deck.Draw());
        }

        DetermineWinner();
    }

    private void DetermineWinner()
    {
        State = GameState.GameOver;
        int playerScore = CalculateScore(PlayerHand);
        int dealerScore = CalculateScore(DealerHand);

        if (dealerScore > 21 || playerScore > dealerScore)
        {
            PlayerChips += CurrentBet;
            Message = $"You win! Dealer had {dealerScore}. Press SPACE to play again.";
        }
        else if (dealerScore > playerScore)
        {
            PlayerChips -= CurrentBet;
            Message = $"Dealer wins with {dealerScore}. Press SPACE to play again.";
        }
        else
        {
            Message = $"Push (Tie). Both had {playerScore}. Press SPACE to play again.";
        }
        CheckHighScore();
    }

    private void CheckHighScore()
    {
        if (PlayerChips > HighScore) HighScore = PlayerChips;
        SaveState();
    }

    
    public int CalculateScore(List<Card> hand)
    {
        int score = 0;
        int aces = 0;

        foreach (var card in hand)
        {
            // aces are counted as 11, but if the score is higher than 21, they are counted as 1
            if (card.Rank == Rank.Ace)
            {
                score += 11;
                aces++;
            }
            else if (card.Rank == Rank.Jack || card.Rank == Rank.Queen || card.Rank == Rank.King)
            {
                score += 10;
            }
            else
            {
                score += (int)card.Rank + 1;
            }
        }

        // adjusts the value fore aces if the hand is higher than 21
        while (score > 21 && aces > 0)
        {
            score -= 10;
            aces--;
        }
        return score;
    }

    // saves the current state of the game
    private void SaveState()
    {
        var data = new { Chips = PlayerChips, HighScore = HighScore };
        File.WriteAllText(SaveFile, JsonSerializer.Serialize(data));
    }

    // loads the state of the game if it exists
    private void LoadState()
    {
        if (File.Exists(SaveFile))
        {
            try
            {
                var json = File.ReadAllText(SaveFile);
                using var doc = JsonDocument.Parse(json);
                PlayerChips = doc.RootElement.GetProperty("Chips").GetInt32();
                if (doc.RootElement.TryGetProperty("HighScore", out var hsProp)) HighScore = hsProp.GetInt32();
            }
            // if the file is corrupted reset the chips and high score
            catch
            {
                PlayerChips = 1000;
                HighScore = 1000;
            }
        }
        // if the file doesn't exist, set the chips and high score
        else
        {
            PlayerChips = 1000;
            HighScore = 1000;
        }
    }
}