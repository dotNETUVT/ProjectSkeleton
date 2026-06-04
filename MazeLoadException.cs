namespace TheAdventure;

public sealed class MazeLoadException : Exception
{
    public MazeLoadException(string message)
        : base(message)
    {
    }

    public MazeLoadException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
