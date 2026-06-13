namespace TheAdventure;

public class InvalidBetException : Exception
{
    public InvalidBetException(string message) : base(message) { }
}

public class InvalidActionException : Exception
{
    public InvalidActionException(string message) : base(message) { }
}

public class BlackjackGame
{
    private readonly Deck _deck;
    private readonly Hand _dealerHand;
    private readonly GameState _gameState;

    private sealed class PlayerHandState
    {
        public required Hand Hand { get; init; }
        public required decimal Bet { get; set; }
        public required bool IsSplitHand { get; init; }
        public bool IsDone { get; set; }
    }

    private readonly List<PlayerHandState> _playerHands = [];
    private int _activeHandIndex;

    private decimal _totalStakeThisRound;
    private decimal _insuranceBet;
    private bool _insuranceTaken;

    private readonly List<Powerup> _playerPowerups = [];
    private readonly List<Powerup> _dealerPowerups = [];
    private bool _dealerHasFreezeActive = false;
    private Card? _peekedCard = null;
    private string? _dealerAnnouncementMessage = null;
    private Random _random = new();

    public enum RoundOutcome
    {
        PlayerWin,
        PlayerLose,
        Push,
        PlayerBlackjack
    }

    public enum GamePhase
    {
        Betting,
        InsuranceOffer,
        PlayerTurn,
        DealerTurn,
        Result,
        GameOver
    }

    public decimal CurrentBet { get; private set; } = 0;
    public GamePhase Phase { get; private set; } = GamePhase.Betting;
    public string? Message { get; private set; }

    public Hand PlayerHand => _playerHands.Count == 0 ? new Hand() : _playerHands[_activeHandIndex].Hand;
    public Hand DealerHand => _dealerHand;
    public GameState State => _gameState;

    public int PlayerHandsCount => _playerHands.Count;
    public int ActiveHandIndex => _activeHandIndex;
    public Hand GetPlayerHand(int index) => _playerHands[index].Hand;
    public decimal GetHandBet(int index) => _playerHands[index].Bet;

    public List<Powerup> PlayerPowerups => _playerPowerups;
    public List<Powerup> DealerPowerups => _dealerPowerups;
    public Card? PeekedCard => _peekedCard;
    public bool RevealDealerHoleCard => false;

    public bool CanSplit =>
        Phase == GamePhase.PlayerTurn &&
        _playerHands.Count == 1 &&
        _playerHands[0].Hand.Cards.Count == 2 &&
        _playerHands[0].Hand.Cards[0].Rank == _playerHands[0].Hand.Cards[1].Rank &&
        _gameState.Balance >= _playerHands[0].Bet;

    public bool CanDoubleDown =>
        Phase == GamePhase.PlayerTurn &&
        _playerHands.Count > 0 &&
        _playerHands[_activeHandIndex].Hand.Cards.Count == 2 &&
        _gameState.Balance >= _playerHands[_activeHandIndex].Bet;

    public bool CanTakeInsurance =>
        Phase == GamePhase.InsuranceOffer &&
        _insuranceBet == 0m &&
        _dealerHand.Cards.Count > 1 &&
        _dealerHand.Cards[1].Rank == Rank.Ace;

    public BlackjackGame(GameState gameState)
    {
        _deck = new Deck(6);
        _dealerHand = new Hand();
        _gameState = gameState;
    }

    private Card DrawDealerCard()
    {
        _peekedCard = null;
        return _deck.DrawCard();
    }

    private Card DrawPlayerCard()
    {
        var card = _deck.DrawCard();

        _peekedCard = null;

        return card;
    }

    public void PlaceBet(decimal amount)
    {
        amount = Math.Round(amount);
        
        if (amount <= 0 || amount > _gameState.Balance)
            throw new InvalidBetException("Invalid bet amount");

        CurrentBet = amount;
        _gameState.Balance -= CurrentBet;
        _totalStakeThisRound = CurrentBet;
        _insuranceBet = 0m;
        _insuranceTaken = false;
        DealInitialCards();
    }

    public void DoubleDown()
    {
        if (Phase != GamePhase.PlayerTurn)
            throw new InvalidActionException("You can only double down on your turn.");

        if (_playerHands.Count == 0)
            throw new InvalidActionException("No active hand.");

        var handState = _playerHands[_activeHandIndex];

        if (handState.Hand.Cards.Count != 2)
            throw new InvalidActionException("Double down is only allowed on the first two cards.");

        if (_gameState.Balance < handState.Bet)
            throw new InvalidBetException("Not enough balance to double down.");

        _gameState.Balance -= handState.Bet;
        _totalStakeThisRound += handState.Bet;
        handState.Bet *= 2;

        handState.Hand.AddCard(DrawPlayerCard());
        TryAwardPowerup(true);

        if (handState.Hand.IsBusted)
        {
            handState.IsDone = true;
            Message = "Bust after double down!";
            AdvanceToNextHandOrDealer();
            return;
        }

        handState.IsDone = true;
        Message = "Double down!";
        AdvanceToNextHandOrDealer();
    }

    private void DealInitialCards()
    {
        _playerHands.Clear();
        _activeHandIndex = 0;
        _dealerHand.Clear();
        ResetForNewHand();

        _playerHands.Add(new PlayerHandState
        {
            Hand = new Hand(),
            Bet = CurrentBet,
            IsSplitHand = false,
            IsDone = false,
        });

        var playerHand = _playerHands[0].Hand;

        playerHand.AddCard(DrawPlayerCard());
        TryAwardPowerup(true);
        _dealerHand.AddCard(DrawDealerCard());
        TryAwardPowerup(false);
        playerHand.AddCard(DrawPlayerCard());
        TryAwardPowerup(true);
        _dealerHand.AddCard(DrawDealerCard());
        TryAwardPowerup(false);

        if (_dealerHand.Cards.Count > 1 && _dealerHand.Cards[1].Rank == Rank.Ace)
        {
            Phase = GamePhase.InsuranceOffer;
            decimal previewInsurance = GetInsuranceCost();
            Message = $"Dealer shows an Ace. I=Insurance (${previewInsurance:F2})  N=No";
            return;
        }

        if (playerHand.IsBlackjack && !_dealerHand.IsBlackjack)
        {
            EndRound(playerHasBlackjack: true);
            return;
        }

        Phase = GamePhase.PlayerTurn;
        Message = _dealerHand.IsBlackjack
            ? "Dealer has Blackjack. You still play your hand."
            : "Press H to Hit, S to Stand";
    }

    public void TakeInsurance()
    {
        if (Phase != GamePhase.InsuranceOffer)
            throw new InvalidActionException("Insurance is not available right now.");

        decimal cost = GetInsuranceCost();
        if (cost <= 0m)
            throw new InvalidActionException("Invalid insurance amount.");

        if (_gameState.Balance < cost)
            throw new InvalidBetException("Not enough balance for insurance.");

        _gameState.Balance -= cost;
        _totalStakeThisRound += cost;
        _insuranceBet = cost;
        _insuranceTaken = true;

        ResolveInsuranceThenContinue();
    }

    public void DeclineInsurance()
    {
        if (Phase != GamePhase.InsuranceOffer)
            throw new InvalidActionException("Insurance is not available right now.");

        _insuranceBet = 0m;
        _insuranceTaken = false;
        ResolveInsuranceThenContinue();
    }

    private void ResolveInsuranceThenContinue()
    {
        if (_playerHands.Count == 1 && _playerHands[0].Hand.IsBlackjack && !_dealerHand.IsBlackjack)
        {
            EndRound(playerHasBlackjack: true);
            return;
        }

        Phase = GamePhase.PlayerTurn;
        Message = _dealerHand.IsBlackjack
            ? "Dealer has Blackjack. You still play your hand."
            : "Press H to Hit, S to Stand";
    }

    public void Hit()
    {
        if (Phase != GamePhase.PlayerTurn)
            return;

        if (_playerHands.Count == 0)
            return;

        var handState = _playerHands[_activeHandIndex];
        handState.Hand.AddCard(DrawPlayerCard());
        TryAwardPowerup(true);

        if (handState.Hand.IsBusted)
        {
            handState.IsDone = true;
            Message = "Bust!";
            AdvanceToNextHandOrDealer();
        }
        else
        {
            Message = $"Hit. Hand value: {handState.Hand.GetValue()}.";
        }
    }

    public void Stand()
    {
        if (Phase != GamePhase.PlayerTurn)
            return;

        if (_playerHands.Count == 0)
            return;

        _playerHands[_activeHandIndex].IsDone = true;
        AdvanceToNextHandOrDealer();
    }

    public void Split()
    {
        if (!CanSplit)
            throw new InvalidActionException("Split is not allowed right now.");

        var first = _playerHands[0];
        decimal bet = first.Bet;

        _gameState.Balance -= bet;
        _totalStakeThisRound += bet;

        var secondCard = first.Hand.RemoveAt(1);
        var secondHand = new Hand();
        secondHand.AddCard(secondCard);

        _playerHands.Clear();

        var h1 = new Hand();
        h1.AddCard(first.Hand.Cards[0]);
        var h2 = secondHand;

        _playerHands.Add(new PlayerHandState { Hand = h1, Bet = bet, IsSplitHand = true, IsDone = false });
        _playerHands.Add(new PlayerHandState { Hand = h2, Bet = bet, IsSplitHand = true, IsDone = false });

        _playerHands[0].Hand.AddCard(DrawPlayerCard());
        TryAwardPowerup(true);
        _playerHands[1].Hand.AddCard(DrawPlayerCard());
        TryAwardPowerup(true);

        _activeHandIndex = 0;
        Message = "Split. Playing hand 1/2.";
    }

    private void DealerPlay()
    {
        if (_dealerHand.IsBlackjack)
        {
            DetermineWinnersAndEndRound();
            return;
        }

        int targetValue = GetDealerTargetValue();
        UseDealerPowerupStrategically(targetValue);

        while (ShouldDealerHit(targetValue))
        {
            if (_dealerHasFreezeActive && _dealerHand.GetValue() > 15)
                break;

            _dealerHand.AddCard(DrawDealerCard());
            TryAwardPowerup(false);
            _peekedCard = null;

            targetValue = GetDealerTargetValue();
        }

        DetermineWinnersAndEndRound();
    }

    private void AdvanceToNextHandOrDealer()
    {
        for (int i = _activeHandIndex + 1; i < _playerHands.Count; i++)
        {
            if (!_playerHands[i].IsDone)
            {
                _activeHandIndex = i;
                Message = _playerHands.Count > 1
                    ? $"Playing hand {_activeHandIndex + 1}/{_playerHands.Count}."
                    : Message;
                return;
            }
        }

        bool allDone = _playerHands.Count > 0 && _playerHands.All(h => h.IsDone);
        if (!allDone)
            return;

        Phase = GamePhase.DealerTurn;
        Message = "Dealer plays...";
        DealerPlay();
    }

    private void ResolveAgainstDealerBlackjack()
    {
        decimal insurancePayout = (_insuranceTaken && _insuranceBet > 0m) ? (_insuranceBet * 3m) : 0m;

        bool playerHasBlackjack = _playerHands.Count == 1 && _playerHands[0].Hand.IsBlackjack;

        decimal mainPayout = playerHasBlackjack ? _playerHands[0].Bet : 0m;

        string msg = playerHasBlackjack
            ? "Push! Both have Blackjack."
            : "Dealer has Blackjack. You lose.";

        if (_insuranceTaken)
        {
            msg += insurancePayout > 0m ? " Insurance wins." : " Insurance lost.";
        }

        EndRoundInternal(totalPayout: mainPayout + insurancePayout, anyWin: insurancePayout > _insuranceBet, message: msg);
    }

    private void DetermineWinnersAndEndRound()
    {
        int dealerValue = _dealerHand.GetValue();
        bool dealerBusted = _dealerHand.IsBusted;
        bool dealerBlackjack = _dealerHand.IsBlackjack;

        decimal totalPayout = 0m;
        bool anyWin = false;

        for (int i = 0; i < _playerHands.Count; i++)
        {
            var hs = _playerHands[i];
            int playerValue = hs.Hand.GetValue();

            bool playerBusted = hs.Hand.IsBusted;
            bool playerNaturalBlackjack = !hs.IsSplitHand && hs.Hand.Cards.Count == 2 && playerValue == 21;

            if (playerBusted)
            {
                continue;
            }

            if (dealerBlackjack)
            {
                if (playerNaturalBlackjack)
                {
                    totalPayout += hs.Bet;
                }
                continue;
            }

            if (playerNaturalBlackjack)
            {
                totalPayout += hs.Bet * 2.5m;
                anyWin = true;
                continue;
            }

            if (dealerBusted)
            {
                totalPayout += hs.Bet * 2m;
                anyWin = true;
                continue;
            }

            if (playerValue > dealerValue)
            {
                totalPayout += hs.Bet * 2m;
                anyWin = true;
            }
            else if (playerValue == dealerValue)
            {
                totalPayout += hs.Bet;
            }
        }

        EndRoundInternal(totalPayout: totalPayout, anyWin: anyWin, message: BuildResultMessage());
    }

    private string BuildResultMessage()
    {
        if (_playerHands.Count == 1)
        {
            int p = _playerHands[0].Hand.GetValue();
            int d = _dealerHand.GetValue();
            if (_playerHands[0].Hand.IsBusted) return "Bust! You lost.";
            if (_dealerHand.IsBusted) return "Dealer busted! You win!";
            if (p > d) return "You win!";
            if (p < d) return "You lose.";
            return "Push!";
        }

        return "Round complete.";
    }

    private void EndRound(bool playerHasBlackjack)
    {
        var hs = _playerHands[0];
        decimal payout = playerHasBlackjack ? (hs.Bet * 2.5m) : 0m;
        EndRoundInternal(totalPayout: payout, anyWin: playerHasBlackjack, message: playerHasBlackjack ? "Blackjack! You win!" : "Round complete.");
    }

    private void EndRoundInternal(decimal totalPayout, bool anyWin, string message)
    {
        Phase = GamePhase.Result;
        _gameState.GamesPlayed++;
        _gameState.HandsPlayed++;

        _gameState.Balance += totalPayout;
        _gameState.Balance = Math.Round(_gameState.Balance);

        if (_gameState.MaxBalanceDuringSession < _gameState.Balance)
        {
            _gameState.MaxBalanceDuringSession = _gameState.Balance;
        }

        decimal profit = totalPayout - _totalStakeThisRound;
        if (profit > 0m)
        {
            _gameState.TotalWinnings += profit;
            _gameState.HandsWon++;
        }
        else if (profit < 0m)
        {
            _gameState.HandsLost++;
        }
        else
        {
            _gameState.HandsPush++;
        }

        if (anyWin || profit > 0m)
        {
            _gameState.GamesWon++;
        }

        if (_gameState.IsCampaignMode && _gameState.OpponentBalance > 0m)
        {
            decimal opponentLoss = totalPayout - _totalStakeThisRound;
            _gameState.OpponentBalance = Math.Max(0m, _gameState.OpponentBalance - opponentLoss);
            _gameState.OpponentBalance = Math.Round(_gameState.OpponentBalance);
        }

        _gameState.Save();
        Message = string.IsNullOrWhiteSpace(_dealerAnnouncementMessage)
            ? message
            : $"{_dealerAnnouncementMessage}\n\n{message}";
        _dealerAnnouncementMessage = null;

        if (_gameState.Balance <= 0)
        {
            Phase = GamePhase.GameOver;
            Message = "GAME OVER! NO MORE BALANCE. PRESS R TO RESTART";
        }
    }

    public void NewHand()
    {
        if (Phase == GamePhase.Result || Phase == GamePhase.GameOver)
        {
            CurrentBet = 0;
            _totalStakeThisRound = 0m;
            _insuranceBet = 0m;
            _insuranceTaken = false;
            Phase = GamePhase.Betting;
            Message = "Place your bet (1-" + _gameState.Balance + "). Press a number key.";
        }
    }

    public void Restart()
    {
        _gameState.Reset(resetStats: true);
        CurrentBet = 0;
        _playerHands.Clear();
        _dealerHand.Clear();
        _totalStakeThisRound = 0m;
        _insuranceBet = 0m;
        _insuranceTaken = false;
        _playerPowerups.Clear();
        _dealerPowerups.Clear();
        _dealerHasFreezeActive = false;
        _peekedCard = null;
        Phase = GamePhase.Betting;
        Message = "New game started. Place your bet (1-" + _gameState.Balance + ").";
    }

    public void ResetForNewLevel()
    {
        CurrentBet = 0;
        _playerHands.Clear();
        _dealerHand.Clear();
        _totalStakeThisRound = 0m;
        _insuranceBet = 0m;
        _insuranceTaken = false;
        Phase = GamePhase.Betting;
        Message = "Place your bet. You have $" + _gameState.Balance + ".";
    }

    private void TryAwardPowerup(bool isPlayer)
    {
        const int chance = 10;
        if (_random.Next(100) < chance)
        {
            var powerupTypes = Enum.GetValues(typeof(PowerupType)).Cast<PowerupType>().ToArray();
            var randomType = powerupTypes[_random.Next(powerupTypes.Length)];
            var powerup = new Powerup(randomType);
            
            if (isPlayer)
                _playerPowerups.Add(powerup);
            else
                _dealerPowerups.Add(powerup);
        }
    }

    public void UsePeek()
    {
        if (_playerPowerups.FirstOrDefault(p => p.Type == PowerupType.Peek) is not Powerup peek)
            return;

        if (_deck.RemainingCards > 0)
        {
            _peekedCard = _deck.PeekCard();
        }

        _playerPowerups.Remove(peek);
        _gameState.PowerupsUsed++;
    }

    public void UseSwap(int cardIndex)
    {
        if (_playerPowerups.FirstOrDefault(p => p.Type == PowerupType.Swap) is not Powerup swap)
            return;

        if (Phase != GamePhase.PlayerTurn || _playerHands.Count == 0)
            return;

        var hand = _playerHands[_activeHandIndex].Hand;
        if (cardIndex < 0 || cardIndex >= hand.Cards.Count)
            return;

        hand.RemoveAt(cardIndex);
        var newCard = DrawPlayerCard();
        hand.AddCard(newCard);

        _playerPowerups.Remove(swap);
        _peekedCard = null;

        _gameState.PowerupsUsed++;

        Message = $"Swapped! New hand value: {hand.GetValue()}";

        if (hand.IsBusted)
        {
            _playerHands[_activeHandIndex].IsDone = true;
            Message = "Bust! After swap.";
            AdvanceToNextHandOrDealer();
        }
    }

    public void UseFreeze()
    {
        if (_playerPowerups.FirstOrDefault(p => p.Type == PowerupType.Freeze) is not Powerup freeze)
            return;

        _dealerHasFreezeActive = true;
        _playerPowerups.Remove(freeze);
        _gameState.PowerupsUsed++;
    }

    private int GetDealerTargetValue()
    {
        int bestPlayerValue = 0;

        for (int i = 0; i < _playerHands.Count; i++)
        {
            int value = _playerHands[i].Hand.GetValue();
            if (!(_playerHands[i].Hand.IsBusted) && value > bestPlayerValue)
            {
                bestPlayerValue = value;
            }
        }

        return Math.Max(17, bestPlayerValue == 0 ? 17 : bestPlayerValue);
    }

    private bool ShouldDealerHit(int targetValue)
    {
        int dealerValue = _dealerHand.GetValue();
        if (dealerValue >= 21)
            return false;

        if (_dealerHasFreezeActive && dealerValue > 15)
            return false;

        int bestPlayerValue = 0;
        for (int i = 0; i < _playerHands.Count; i++)
        {
            var h = _playerHands[i].Hand;
            if (!h.IsBusted)
            {
                int v = h.GetValue();
                if (v > bestPlayerValue) bestPlayerValue = v;
            }
        }

        if (bestPlayerValue > 0 && dealerValue > bestPlayerValue)
            return false;

        if (bestPlayerValue > dealerValue && bestPlayerValue < 21)
            return true;

        if (dealerValue < 17)
            return true;

        if (dealerValue < targetValue && dealerValue < 20)
        {
            return true;
        }

        return false;
    }

    private void UseDealerPowerupStrategically(int targetValue)
    {
        if (_dealerPowerups.Count == 0)
            return;

        int dealerValue = _dealerHand.GetValue();
        Powerup? chosenPowerup = null;

        Powerup? freeze = _dealerPowerups.FirstOrDefault(p => p.Type == PowerupType.Freeze);
        Powerup? peek = _dealerPowerups.FirstOrDefault(p => p.Type == PowerupType.Peek);
        Powerup? swap = _dealerPowerups.FirstOrDefault(p => p.Type == PowerupType.Swap);

        if (freeze != null && dealerValue >= 16 && dealerValue >= targetValue - 1)
        {
            chosenPowerup = freeze;
        }
        else if (peek != null && dealerValue >= 12 && dealerValue <= 18)
        {
            chosenPowerup = peek;
        }
        else if (swap != null && dealerValue <= 15)
        {
            chosenPowerup = swap;
        }

        if (chosenPowerup == null)
            return;

        switch (chosenPowerup.Type)
        {
            case PowerupType.Peek:
                _peekedCard = _deck.PeekCard();
                _dealerAnnouncementMessage = _peekedCard != null
                    ? "Dealer uses PEEK and inspects the next card."
                    : "Dealer tries to PEEK, but the deck is empty.";
                break;
            case PowerupType.Swap:
                if (_dealerHand.Cards.Count > 0)
                {
                    int cardIndex = 0;
                    int lowestValue = int.MaxValue;

                    for (int i = 0; i < _dealerHand.Cards.Count; i++)
                    {
                        int cardValue = _dealerHand.Cards[i].GetValue();
                        if (cardValue < lowestValue)
                        {
                            lowestValue = cardValue;
                            cardIndex = i;
                        }
                    }

                    _dealerHand.RemoveAt(cardIndex);
                    _dealerHand.AddCard(DrawDealerCard());
                    _dealerAnnouncementMessage = "Dealer uses SWAP and improves the weakest card.";
                }
                else
                {
                    _dealerAnnouncementMessage = "Dealer tries to SWAP, but has no cards to replace.";
                }
                break;
            case PowerupType.Freeze:
                _dealerHasFreezeActive = true;
                _dealerAnnouncementMessage = "Dealer uses FREEZE and locks in an earlier stand.";
                break;
        }

        _dealerPowerups.Remove(chosenPowerup);
    }

    public void ResetForNewHand()
    {
        _peekedCard = null;
        _dealerHasFreezeActive = false;
        _dealerAnnouncementMessage = null;
    }

    private decimal GetInsuranceCost()
    {
        decimal baseCost = CurrentBet / 2m;
        return Math.Max(1m, Math.Round(baseCost));
    }
}
