namespace TheAdventure;

/// <summary>Custom exception raised when SDL fails to initialize.</summary>
public sealed class SdlInitException : Exception
{
    public SdlInitException(string message) : base(message) { }
    public SdlInitException(string message, Exception inner) : base(message, inner) { }
}
