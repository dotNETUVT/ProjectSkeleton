namespace TheAdventure;

public sealed class GameException : Exception
{
    public GameException(string message)
        : base(message)
    {
    }}