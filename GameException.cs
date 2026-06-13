namespace TheAdventure;

/// <summary>Base exception for all game-specific errors.</summary>
public class GameException : Exception
{
    public GameException(string message) : base(message) { }
    public GameException(string message, Exception inner) : base(message, inner) { }
}

/// <summary>
/// Thrown when the snake collides with a wall or its own body.
/// Inherits from <see cref="GameException"/> to form an exception hierarchy.
/// </summary>
public sealed class CollisionException : GameException
{
    public CollisionType CollisionType { get; }

    public CollisionException(CollisionType type, string message) : base(message)
    {
        CollisionType = type;
    }
}

/// <summary>Distinguishes the two kinds of snake collision that end the game.</summary>
public enum CollisionType { Wall, Self }
