namespace TheAdventure.Game.Exceptions;


public sealed class SdlException : Exception
{
    public string Operation { get; }

    public SdlException(string operation, string sdlError)
        : base($"SDL operation '{operation}' failed: {sdlError}")
    {
        Operation = operation;
    }

    public SdlException(string operation, string sdlError, Exception innerException)
        : base($"SDL operation '{operation}' failed: {sdlError}", innerException)
    {
        Operation = operation;
    }
}
