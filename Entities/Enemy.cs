// AI-generated

namespace TheAdventure.Entities;
using TheAdventure.World;

public sealed class Enemy
{
    public Enemy(Position startPosition)
    {
        Position = startPosition;
    }

    public Position Position { get; private set; }

    public void MoveTo(Position newPosition)
    {
        Position = newPosition;
    }
}
// end AI-generated