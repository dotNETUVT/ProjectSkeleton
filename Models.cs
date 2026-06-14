namespace TheAdventure;
//the suits listed based on the image used for the UI
public enum Suit { Clubs = 0, Diamonds = 1, Spades = 2, Hearts = 3 }
public enum Rank { Ace = 0, Two = 1, Three = 2, Four = 3, Five = 4, Six = 5, Seven = 6, Eight = 7, Nine = 8, Ten = 9, Jack = 10, Queen = 11, King = 12 }
public enum GameState { Betting, PlayerTurn, DealerTurn, GameOver }

public record Card(Suit Suit, Rank Rank);

public class Deck
{
    private Stack<Card> _cards = new();

    public Deck() => Shuffle();

    //randomizes the cards (AI used for help)
    public void Shuffle()
    {
        var newCards = Enum.GetValues<Suit>()
            .SelectMany(s => Enum.GetValues<Rank>().Select(r => new Card(s, r)))
            .OrderBy(_ => Guid.NewGuid()) 
            .ToList();

        _cards = new Stack<Card>(newCards);
    }

    public Card Draw() => _cards.Pop();
}
