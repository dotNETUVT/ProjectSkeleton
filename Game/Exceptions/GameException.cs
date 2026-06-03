namespace TheAdventure.Game.Exceptions;

public sealed class GameException : Exception
{
    public GameException(string message) : base(message) { }
    public GameException(string message, Exception inner) : base(message, inner) { }
}
