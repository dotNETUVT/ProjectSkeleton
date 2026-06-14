// AI-generated
using TheAdventure.World;

namespace TheAdventure.Entities;

public sealed class Treasure
{
    public Treasure(Position position, int value)
    {
        if (value <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(value), "Treasure value must be positive.");
        }

        Position = position;
        Value = value;
    }

    public Position Position { get; }

    public int Value { get; }
}

// end AI-generated