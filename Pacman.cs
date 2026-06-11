using Silk.NET.SDL;

namespace TheAdventure;

public sealed class Pacman : CircleCharacter, IGameEntity
{
    private const int WallCollisionRadius = 11;
    private const double MovementFrameSeconds = 0.1;
    private const double IdleFrameSeconds = 0.15;

    public override int CollisionRadius => WallCollisionRadius;

    private readonly SpriteAnimation _movementAnimation = new();
    private readonly SpriteAnimation _idleAnimation = new();
    private bool _isMoving;

    public Pacman(int x, int y, int radius = DefaultRadius)
        : base(x, y, radius)
    {
    }

    public void Update(GameUpdateContext context)
    {
        if (context.State != GameState.Playing)
        {
            return;
        }

        var deltaSeconds = context.Elapsed.TotalSeconds;
        var step = MovementDelta(MoveSpeedPixelsPerSecond, deltaSeconds);

        var deltaX = 0;
        var deltaY = 0;

        if (context.KeyboardState[(byte)KeyCode.Up] > 0)
        {
            deltaY -= step;
        }

        if (context.KeyboardState[(byte)KeyCode.Down] > 0)
        {
            deltaY += step;
        }

        if (context.KeyboardState[(byte)KeyCode.Left] > 0)
        {
            deltaX -= step;
        }

        if (context.KeyboardState[(byte)KeyCode.Right] > 0)
        {
            deltaX += step;
        }

        if (deltaX == 0 && deltaY == 0)
        {
            _isMoving = false;
            _idleAnimation.Update(deltaSeconds, CharacterSpriteFrames.PacmanIdle.Length, IdleFrameSeconds);
            return;
        }

        _isMoving = TryMove(context.Maze, deltaX, deltaY);
        context.Maze.TryEatCoin(X, Y);

        if (_isMoving)
        {
            _movementAnimation.Update(deltaSeconds, CharacterSpriteFrames.PacmanMovement.Length, MovementFrameSeconds);
        }
        else
        {
            _idleAnimation.Update(deltaSeconds, CharacterSpriteFrames.PacmanIdle.Length, IdleFrameSeconds);
        }
    }

    public override unsafe void Draw(Sdl sdl, Renderer* renderer, SpriteSheet? sprites)
    {
        if (sprites is null)
        {
            base.Draw(sdl, renderer, sprites);
            return;
        }

        var frames = _isMoving ? CharacterSpriteFrames.PacmanMovement : CharacterSpriteFrames.PacmanIdle;
        var animation = _isMoving ? _movementAnimation : _idleAnimation;
        sprites.Draw(renderer, X, Y, frames[animation.CurrentFrame]);
    }

    public void ResetAnimation()
    {
        _isMoving = false;
        _movementAnimation.Reset();
        _idleAnimation.Reset();
    }
}
