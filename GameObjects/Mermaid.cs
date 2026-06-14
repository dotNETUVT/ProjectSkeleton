using TheAdventure.Models;

namespace TheAdventure.GameObjects;

public enum MermaidVisualDirection
{
    Down,
    Left,
    Right
}

public sealed class Mermaid : GameObject
{
    private readonly int _speed;
    private readonly int _visualSize;
    private readonly SpriteSheet _spriteSheet;
    private double _invulnerabilityRemainingSeconds;
    private MermaidVisualDirection _visualDirection = MermaidVisualDirection.Down;
    private MermaidVisualDirection? _transitionTargetDirection;

    public Mermaid(
        int x,
        int y,
        int width,
        int height,
        int speed,
        int visualSize,
        SpriteSheet spriteSheet)
    {
        X = x;
        Y = y;
        Width = width;
        Height = height;
        _speed = speed;
        _visualSize = visualSize;
        _spriteSheet = spriteSheet;
        _spriteSheet.ActivateAnimation("MoveDown");
    }

    public int X { get; private set; }
    public int Y { get; private set; }
    public int Width { get; }
    public int Height { get; }
    public bool IsInvulnerable => _invulnerabilityRemainingSeconds > 0;

    public void Update(
        bool moveLeft,
        bool moveRight,
        bool moveDown,
        double millisecondsSinceLastFrame,
        int worldWidth,
        int worldHeight)
    {
        UpdatePosition(moveLeft, moveRight, moveDown, millisecondsSinceLastFrame, worldWidth, worldHeight);
        UpdateInvulnerability(millisecondsSinceLastFrame);
        UpdateAnimation(moveLeft, moveRight);
    }

    public void StartInvulnerability(double durationSeconds)
    {
        _invulnerabilityRemainingSeconds = durationSeconds;
    }

    public (int X, int Y, int Width, int Height) GetHitbox()
    {
        return (X, Y, Width, Height);
    }

    public void Render(GameRenderer renderer)
    {
        if (IsInvulnerable)
        {
            var milliseconds = DateTimeOffset.Now.ToUnixTimeMilliseconds();

            if ((milliseconds / 120) % 2 == 0)
            {
                return;
            }
        }

        _spriteSheet.Render(
            renderer,
            (X + Width / 2, Y + Height / 2),
            _visualSize,
            _visualSize
        );
    }

    private void UpdatePosition(
        bool moveLeft,
        bool moveRight,
        bool moveDown,
        double millisecondsSinceLastFrame,
        int worldWidth,
        int worldHeight)
    {
        var pixelsToMove = (int)(_speed * millisecondsSinceLastFrame / 1000.0);

        if (moveLeft && !moveRight)
        {
            X -= pixelsToMove;
        }

        if (moveRight && !moveLeft)
        {
            X += pixelsToMove;
        }

        if (moveDown)
        {
            Y += pixelsToMove;
        }

        X = Math.Clamp(X, 0, worldWidth - Width);
        Y = Math.Clamp(Y, 0, worldHeight - Height);
    }

    private void UpdateInvulnerability(double millisecondsSinceLastFrame)
    {
        if (_invulnerabilityRemainingSeconds <= 0)
        {
            return;
        }

        _invulnerabilityRemainingSeconds -= millisecondsSinceLastFrame / 1000.0;

        if (_invulnerabilityRemainingSeconds < 0)
        {
            _invulnerabilityRemainingSeconds = 0;
        }
    }
    
    private void UpdateAnimation(bool moveLeft, bool moveRight)
    {
        var requestedDirection = GetRequestedVisualDirection(moveLeft, moveRight);

        if (_transitionTargetDirection != null)
        {
            if (!_spriteSheet.IsActiveAnimationFinished())
            {
                return;
            }

            _visualDirection = _transitionTargetDirection.Value;
            _transitionTargetDirection = null;
            ActivateLoopAnimationFor(requestedDirection);
            return;
        }

        if (requestedDirection == MermaidVisualDirection.Left)
        {
            if (_visualDirection == MermaidVisualDirection.Down)
            {
                _transitionTargetDirection = MermaidVisualDirection.Left;
                _spriteSheet.ActivateAnimation("DownToLeft");
                return;
            }

            _visualDirection = MermaidVisualDirection.Left;
            _spriteSheet.ActivateAnimation("MoveLeft");
            return;
        }

        if (requestedDirection == MermaidVisualDirection.Right)
        {
            if (_visualDirection == MermaidVisualDirection.Down)
            {
                _transitionTargetDirection = MermaidVisualDirection.Right;
                _spriteSheet.ActivateAnimation("DownToRight");
                return;
            }

            _visualDirection = MermaidVisualDirection.Right;
            _spriteSheet.ActivateAnimation("MoveRight");
            return;
        }

        _visualDirection = MermaidVisualDirection.Down;
        _spriteSheet.ActivateAnimation("MoveDown");
    }

    private static MermaidVisualDirection GetRequestedVisualDirection(bool moveLeft, bool moveRight)
    {
        if (moveLeft && !moveRight)
        {
            return MermaidVisualDirection.Left;
        }

        if (moveRight && !moveLeft)
        {
            return MermaidVisualDirection.Right;
        }

        return MermaidVisualDirection.Down;
    }

    private void ActivateLoopAnimationFor(MermaidVisualDirection direction)
    {
        if (direction == MermaidVisualDirection.Left)
        {
            _visualDirection = MermaidVisualDirection.Left;
            _spriteSheet.ActivateAnimation("MoveLeft");
            return;
        }

        if (direction == MermaidVisualDirection.Right)
        {
            _visualDirection = MermaidVisualDirection.Right;
            _spriteSheet.ActivateAnimation("MoveRight");
            return;
        }

        _visualDirection = MermaidVisualDirection.Down;
        _spriteSheet.ActivateAnimation("MoveDown");
    }
}