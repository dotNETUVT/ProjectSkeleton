namespace TheAdventure;

public sealed class Enemy : IGameEntity
{
    private readonly Direction[] patrolRoute;
    private int routeIndex;

    public Enemy(Position startPosition, Direction[] patrolRoute)
    {
        Position = startPosition;
        this.patrolRoute = patrolRoute;

        if (patrolRoute.Length == 0)
        {
            throw new ArgumentException("Enemy patrol route cannot be empty.", nameof(patrolRoute));
        }
    }

    public Position Position { get; private set; }

    public void Update(GameMap map)
    {
        var direction = patrolRoute[routeIndex];
        routeIndex = (routeIndex + 1) % patrolRoute.Length;

        var nextPosition = Position.Move(direction);

        if (map.IsWalkable(nextPosition))
        {
            Position = nextPosition;
        }
    }

    public void Reset(Position startPosition)
    {
        Position = startPosition;
        routeIndex = 0;
    }
}