namespace TheAdventure.Exceptions;

public class LevelLoadException : Exception
{
    public string LevelSource { get; }

    public LevelLoadException(string levelSource, string message)
        : base(message)
    {
        LevelSource = levelSource;
    }

    public LevelLoadException(string levelSource, string message, Exception inner)
        : base(message, inner)
    {
        LevelSource = levelSource;
    }
}

// thrown when reading/writing the high score file fails for some reason
public class ScorePersistenceException : Exception
{
    public ScorePersistenceException(string message) : base(message)
    {
    }

    public ScorePersistenceException(string message, Exception inner) : base(message, inner)
    {
    }
}
