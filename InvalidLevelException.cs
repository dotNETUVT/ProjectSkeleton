
namespace TheAdventure;

public sealed class InvalidLevelException : Exception
{
    public InvalidLevelException(string message)
        : base(message)
    {
    }
}

