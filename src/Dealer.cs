namespace TheAdventure;

public sealed class Dealer
{
    public Hand Hand {get;} = new();

    public bool MustDraw => Hand.Value < 17;

    public void RevealFaceDownCard() => Hand.RevealAllCards();

    public void PlayTurn(Deck deck)
    {
        RevealFaceDownCard();
        while (MustDraw)
        {
            Hand.AddCard(deck.Draw());
        }
    }

    public void NewRound() => Hand.Clear();
}