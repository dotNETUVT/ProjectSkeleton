namespace TheAdventure.Models;

/// <summary>
/// Immutable grid coordinate. Uses a record struct for value equality.
/// </summary>
public readonly record struct GridPoint(int X, int Y)
{
    /// <summary>
    /// Returns the adjacent point in the given direction.
    /// Demonstrates pattern matching with switch expression.
    /// </summary>
    public GridPoint Move(Direction direction) => direction switch
    {
        Direction.Up    => this with { Y = Y - 1 },
        Direction.Down  => this with { Y = Y + 1 },
        Direction.Left  => this with { X = X - 1 },
        Direction.Right => this with { X = X + 1 },
        _ => this
    };
}