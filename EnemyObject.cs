namespace TheAdventure;

public sealed class EnemyObject : GameEntity, IUpdatable
{
    private Direction _direction;

    public EnemyObject(GridPosition position, Direction direction)
        : base(position)
    {
        _direction = direction;
    }

    public void Update(GameLogic gameLogic)
    {
        var next = Position.Move(_direction);
        if (!gameLogic.Map.IsWalkable(next) || gameLogic.IsEnemyAt(next))
        {
            _direction = _direction switch
            {
                Direction.Left => Direction.Right,
                Direction.Right => Direction.Left,
                Direction.Up => Direction.Down,
                Direction.Down => Direction.Up,
                _ => Direction.Left,
            };
            next = Position.Move(_direction);
        }

        if (gameLogic.Map.IsWalkable(next) && !gameLogic.IsEnemyAt(next))
        {
            Position = next;
        }
    }

    public override void Render(GameRenderer renderer, RenderContext context)
    {
        var tile = context.TileSize;
        var (x, y) = context.ToPixels(Position);
        renderer.FillRect(x + tile / 5, y + tile / 4, tile * 3 / 5, tile / 2, Rgba.Enemy);
        renderer.FillRect(x + tile / 3, y + tile * 2 / 5, tile / 10, tile / 10, Rgba.Black);
        renderer.FillRect(x + tile * 7 / 12, y + tile * 2 / 5, tile / 10, tile / 10, Rgba.Black);
    }
}
