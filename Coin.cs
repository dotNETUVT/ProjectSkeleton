namespace TheAdventure;

public sealed class Coin : IGameEntity
{
    public Coin(Position position)
    {
        Position = position;
    }

    public Position Position { get; }

    public bool IsCollected { get; private set; }

    public void Collect()
    {
        IsCollected = true;
    }
}