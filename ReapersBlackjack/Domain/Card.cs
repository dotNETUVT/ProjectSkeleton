namespace ReapersBlackjack.Domain;

public enum Suit { Spades, Hearts, Diamonds, Clubs }

// Distinct integer values; BaseValue maps face cards to 10
public enum Rank { Two = 2, Three, Four, Five, Six, Seven, Eight, Nine, Ten, Jack, Queen, King, Ace }

public sealed record Card(Suit Suit, Rank Rank, bool FaceDown = false)
{
    public int BaseValue => Rank switch
    {
        Rank.Ace                             => 11,
        Rank.Jack or Rank.Queen or Rank.King => 10,
        _                                    => (int)Rank
    };

    public string Symbol => Rank switch
    {
        Rank.Ace   => "A",
        Rank.King  => "K",
        Rank.Queen => "Q",
        Rank.Jack  => "J",
        _          => ((int)Rank).ToString()
    };

    public string SuitSymbol => Suit switch
    {
        Suit.Spades   => "♠",
        Suit.Hearts   => "♥",
        Suit.Diamonds => "♦",
        Suit.Clubs    => "♣",
        _             => "?"
    };

    public bool IsRed => Suit is Suit.Hearts or Suit.Diamonds;
}
