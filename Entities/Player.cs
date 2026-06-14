// AI-generated
using TheAdventure.World;

namespace TheAdventure.Entities;

public sealed class Player
{
    public Player(Position startPosition)
    {
        Position = startPosition;
    }

    public Position Position { get; private set; }

    public int Score { get; private set; }

    public void MoveTo(Position newPosition)
    {
        Position = newPosition;
    }

    public void AddScore(int points)
    {
        if (points < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(points), "Score points cannot be negative.");
        }

        Score += points;
    }
}
// end AI-generated