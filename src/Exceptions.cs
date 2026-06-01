namespace TheAdventure;

// thrown when a hand exceeds 21
public sealed class BustException : Exception
{
    public int HandValue {get;}

    public BustException(int handValue)
        : base($"Hand busted with a value of {handValue}.")
    {
        HandValue = handValue;
    }
}

public sealed class InvalidBetException : Exception
{
    public int AttemptedBet {get;}
    public int PlayerChips {get;}

    public InvalidBetException(int attemptedBet, int playerChips)
        : base($"Invalid bet of {attemptedBet}. Player has {playerChips} chips.")
    {
        AttemptedBet = attemptedBet;
        PlayerChips = playerChips;
    }
}