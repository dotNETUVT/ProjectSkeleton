namespace TheAdventure.GameObjects.Enemies;
using TheAdventure.Models;

public sealed class Octopus : Enemy
{
    private readonly int _normalWidth;
    private readonly int _extendedWidth;
    private readonly double _normalDurationSeconds;
    private readonly double _extendedDurationSeconds;
    private double _stateTimeSeconds;

    private readonly SpriteSheet _spriteSheet;
    private readonly int _visualWidth;

    public Octopus(
    int centerX,
    int y,
    int normalWidth,
    int extendedWidth,
    int height,
    int speed,
    double normalDurationSeconds,
    double extendedDurationSeconds,
    SpriteSheet spriteSheet)
    : base(centerX - normalWidth / 2, y, normalWidth, height, speed)
{
    CenterX = centerX;
    _normalWidth = normalWidth;
    _extendedWidth = extendedWidth;
    _visualWidth = extendedWidth;
    _normalDurationSeconds = normalDurationSeconds;
    _extendedDurationSeconds = extendedDurationSeconds;
    _spriteSheet = spriteSheet;
    _spriteSheet.ActivateAnimation("Normal");
}

    public int CenterX { get; }
    public bool IsExtended { get; private set; }

    public override void Update(double millisecondsSinceLastFrame)
    {
        base.Update(millisecondsSinceLastFrame);

        _stateTimeSeconds += millisecondsSinceLastFrame / 1000.0;

        if (!IsExtended && _stateTimeSeconds >= _normalDurationSeconds)
        {
            IsExtended = true;
            _stateTimeSeconds = 0;
            X = CenterX - _extendedWidth / 2;
            _spriteSheet.ActivateAnimation("Extended");
            return;
        }

        if (IsExtended && _stateTimeSeconds >= _extendedDurationSeconds)
        {
            IsExtended = false;
            _stateTimeSeconds = 0;
            X = CenterX - _normalWidth / 2;
            _spriteSheet.ActivateAnimation("Normal");
        }
    }

    public override void Render(GameRenderer renderer)
    {
        _spriteSheet.Render(
            renderer,
            (CenterX, Y + Height / 2),
            _visualWidth,
            Height
        );
    }

    public override (int X, int Y, int Width, int Height) GetHitbox()
    {
        if (IsExtended)
        {
            return (CenterX - _extendedWidth / 2, Y, _extendedWidth, Height);
        }

        return (CenterX - _normalWidth / 2, Y, _normalWidth, Height);
    }
}