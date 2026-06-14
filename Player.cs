namespace TheAdventure;

public sealed class Player : IGameEntity
{
    public Player(Position startPosition)
    {
        Position = startPosition;
    }

    public Position Position { get; private set; }

    public void Move(Direction direction, GameMap map)
    {
        var nextPosition = Position.Move(direction);
        MoveTo(nextPosition, map);
    }

    public void MoveTo(Position position, GameMap map)
    {
        if (map.IsWalkable(position))
        {
            Position = position;
        }
    }

    public void Reset(Position startPosition)
    {
        Position = startPosition;
    }
}