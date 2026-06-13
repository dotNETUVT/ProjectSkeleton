namespace TheAdventure;

public enum Direction { Up, Down, Left, Right }

public static class DirectionExtensions
{
    // AI-generated
    /// <summary>
    /// Maps each direction to its (dx, dy) unit vector using a pattern-matching switch expression.
    /// </summary>
    public static (int dx, int dy) ToDelta(this Direction direction) => direction switch
    {
        Direction.Up    => ( 0, -1),
        Direction.Down  => ( 0,  1),
        Direction.Left  => (-1,  0),
        Direction.Right => ( 1,  0),
        _ => throw new ArgumentOutOfRangeException(nameof(direction), direction, null)
    };
    // end AI-generated

    /// <summary>Returns true when <paramref name="a"/> and <paramref name="b"/> point in exact opposite directions.</summary>
    public static bool IsOpposite(this Direction a, Direction b) => (a, b) switch
    {
        (Direction.Up,    Direction.Down)  or
        (Direction.Down,  Direction.Up)    or
        (Direction.Left,  Direction.Right) or
        (Direction.Right, Direction.Left)  => true,
        _ => false
    };
}
