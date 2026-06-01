namespace TheAdventure;

public enum Suit
{
    Spade, Heart, Diamond, Club
}

public enum Rank
{
    Two = 2, Three, Four, Five, Six, Seven, Eight, Nine, Ten, Jack, King, Queen, Ace
}

public sealed record Card(Suit Suit, Rank Rank, bool FaceUp = true)
{
    public int BaseValue => Rank switch
    {
        Rank.Jack or Rank.Queen or Rank.King => 10,
        Rank.Ace => 11,
        _ => (int) Rank
    };
    
    public bool IsRed => Suit is Suit.Heart or Suit.Diamond;

    public string RLabel => Rank switch
    {
        Rank.Jack => "J",
        Rank.King => "K",
        Rank.Queen => "Q",
        Rank.Ace => "A",
        _ => ((int)Rank).ToString()
    };

    public string SLabel => Suit switch
    {
        Suit.Spade => "\u2660",
        Suit.Heart => "\u2665",
        Suit.Diamond => "\u2666",
        Suit.Club => "\u2660",
        _ => ""
    };

    public Card RevealCard() => this with
    {
        FaceUp = true
    };
}