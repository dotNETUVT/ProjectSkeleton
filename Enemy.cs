using Silk.NET.SDL;

namespace TheAdventure;

public sealed class Enemy : CircleCharacter, IGameEntity
{
    private const double DirectionChangeSeconds = 0.75;
    private const double MovementFrameSeconds = 0.1;
    private const double IdleFrameSeconds = 0.15;

    private int _directionX;
    private int _directionY;
    private double _directionTimer;
    private bool _isMoving;
    private readonly SpriteAnimation _movementAnimation = new();
    private readonly SpriteAnimation _idleAnimation = new();

    public Enemy(int x, int y, int radius = DefaultRadius)
        : base(x, y, radius)
    {
        ResetDirection();
    }

    public void ResetDirection()
    {
        _directionX = 1;
        _directionY = 0;
        _directionTimer = DirectionChangeSeconds;
        _isMoving = false;
        _movementAnimation.Reset();
        _idleAnimation.Reset();
    }

    protected override byte DrawColorR => 220;
    protected override byte DrawColorG => 30;
    protected override byte DrawColorB => 30;

    public void Update(GameUpdateContext context)
    {
        if (context.State != GameState.Playing)
        {
            return;
        }

        var deltaSeconds = context.Elapsed.TotalSeconds;
        _directionTimer -= deltaSeconds;

        if (_directionTimer <= 0 || !CanMove(context.Maze, X, Y, _directionX, _directionY, Radius))
        {
            PickRandomDirection(context.Maze, context.Random);
            _directionTimer = DirectionChangeSeconds;
        }

        var step = MovementDelta(MoveSpeedPixelsPerSecond, deltaSeconds);
        if (_directionX == 0 && _directionY == 0)
        {
            _isMoving = false;
        }
        else
        {
            _isMoving = TryMove(context.Maze, _directionX * step, _directionY * step);
        }

        if (_isMoving)
        {
            _movementAnimation.Update(deltaSeconds, CharacterSpriteFrames.EnemyMovement.Length, MovementFrameSeconds);
        }
        else
        {
            _idleAnimation.Update(deltaSeconds, CharacterSpriteFrames.EnemyIdle.Length, IdleFrameSeconds);
        }
    }

    public override unsafe void Draw(Sdl sdl, Renderer* renderer, SpriteSheet? sprites)
    {
        if (sprites is null)
        {
            base.Draw(sdl, renderer, sprites);
            return;
        }

        var frames = _isMoving ? CharacterSpriteFrames.EnemyMovement : CharacterSpriteFrames.EnemyIdle;
        var animation = _isMoving ? _movementAnimation : _idleAnimation;
        sprites.Draw(renderer, X, Y, frames[animation.CurrentFrame]);
    }

    private static bool CanMove(Maze maze, int x, int y, int directionX, int directionY, int radius)
    {
        if (directionX == 0 && directionY == 0)
        {
            return false;
        }

        if (directionX != 0)
        {
            return !maze.CircleHitsWall(x + directionX, y, radius);
        }

        return !maze.CircleHitsWall(x, y + directionY, radius);
    }

    private void PickRandomDirection(Maze maze, Random random)
    {
        var directions = new (int X, int Y)[]
        {
            (1, 0),
            (-1, 0),
            (0, 1),
            (0, -1),
        };

        foreach (var direction in directions.OrderBy(_ => random.Next()))
        {
            if (CanMove(maze, X, Y, direction.X, direction.Y, Radius))
            {
                _directionX = direction.X;
                _directionY = direction.Y;
                return;
            }
        }

        _directionX = 0;
        _directionY = 0;
    }
}
