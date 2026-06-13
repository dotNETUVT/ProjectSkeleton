namespace TheAdventure;

/// <summary>Represents an immutable 2D grid coordinate.</summary>
public readonly record struct Position(int X, int Y)
{
    /// <summary>Returns the position one step in the given direction.</summary>
    public Position Moved(Direction direction)
    {
        var (dx, dy) = direction.ToDelta();
        return new Position(X + dx, Y + dy);
    }

    /// <summary>Returns true when this position falls inside the grid [0, width) x [0, height).</summary>
    public bool IsInBounds(int width, int height) =>
        X >= 0 && Y >= 0 && X < width && Y < height;
}
