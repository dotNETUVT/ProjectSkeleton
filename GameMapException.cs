namespace TheAdventure;

public sealed class GameMapException : Exception
{
    public GameMapException(string message)
        : base(message)
    {
    }
}