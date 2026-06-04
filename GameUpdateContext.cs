namespace TheAdventure;

public ref struct GameUpdateContext
{
    public required Maze Maze { get; init; }
    public required ReadOnlySpan<byte> KeyboardState { get; init; }
    public required TimeSpan Elapsed { get; init; }
    public required Random Random { get; init; }
    public required GameState State { get; init; }
}
