using System.Collections.Generic;
using System.Linq;

namespace Blackjack.Models;

public class Hand
{
    public List<Card> Cards { get; } = new();

    public int Score
    {
        get
        {
            int score = Cards.Sum(c => c.Value);
            int aces = Cards.Count(c => c.Rank == Rank.Ace);

            while (score > 21 && aces > 0)
            {
                score -= 10;
                aces--;
            }

            return score;
        }
    }

    public bool IsBust => Score > 21;

    public bool IsBlackjack => Cards.Count == 2 && Score == 21;

    public void AddCard(Card card)
    {
        Cards.Add(card);
    }

    public void Clear()
    {
        Cards.Clear();
    }
}

