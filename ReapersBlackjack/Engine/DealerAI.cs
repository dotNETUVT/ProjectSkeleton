using ReapersBlackjack.Domain;

namespace ReapersBlackjack.Engine;

public sealed class DealerAI
{
    // Standard rule: dealer hits on soft 16 or below, stands on 17+.
    // With DealerPeeks curse, dealer keeps hitting until it beats the player.
    public void Play(Hand dealerHand, Deck deck, bool peeksAtPlayer, int playerValue)
    {
        dealerHand.RevealAll();

        while (ShouldHit(dealerHand, peeksAtPlayer, playerValue))
            dealerHand.Add(deck.Draw());
    }

    private static bool ShouldHit(Hand hand, bool peeksAtPlayer, int playerValue)
    {
        if (hand.IsBust) return false;

        return peeksAtPlayer
            ? hand.BestValue <= playerValue   // hit until it beats or busts
            : hand.BestValue < 17;
    }
}
