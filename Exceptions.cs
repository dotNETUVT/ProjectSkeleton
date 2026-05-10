namespace TheAdventure;

public class SdlInitializationException : Exception
{
    public SdlInitializationException(string message)
        : base(message) { }

    public SdlInitializationException(string message, Exception inner)
        : base(message, inner) { }
}

public class SaveDataException : Exception
{
    public SaveDataException(string message)
        : base(message) { }

    public SaveDataException(string message, Exception inner)
        : base(message, inner) { }
}
