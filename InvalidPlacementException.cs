namespace TheAdventure;

public class InvalidPlacementException : Exception
{
    public Point OffendingPoint { get; }

    public InvalidPlacementException(string message, Point offendingPoint) : base(message)
    {
        OffendingPoint = offendingPoint;
    }
}
