namespace ReapersBlackjack.Exceptions;

public sealed class InvalidGameStateException : Exception
{
    public InvalidGameStateException(string message) : base(message) { }
}

public sealed class PersistenceException : Exception
{
    public PersistenceException(string message, Exception? inner = null)
        : base(message, inner) { }
}
