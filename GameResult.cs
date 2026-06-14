namespace TheAdventure;

public class GameException : Exception
{
    public GameException(string message) : base(message) { }
}

public record GameResult<T>(bool Success, T Value, string Message)
{
    public static GameResult<T> Ok(T value) => new(true, value, string.Empty);
    public static GameResult<T> Fail(string reason) => new(false, default!, reason);
}
