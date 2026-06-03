namespace TheAdventure.Game.Entities;


public sealed class SwiftBat : Enemy
{
    public override int Width  => GameConfig.SwiftBatWidth;
    public override int Height => GameConfig.SwiftBatHeight;
    protected override bool IsOffScreen => Y > GameConfig.ScreenHeight;

    private float _targetX;
    private float _animTimer;
    public int CurrentFrame { get; private set; }

    public SwiftBat(float startX)
    {
        X        = startX;
        Y        = -GameConfig.SwiftBatHeight;
        Hp       = 1;
        _targetX = startX;
    }

    public void SetTargetX(float playerX) => _targetX = playerX;

    public override void Update(float deltaSeconds)
    {
        Y += GameConfig.SwiftBatDescentSpeed * deltaSeconds;

        // Faster horizontal tracking than regular bat
        float dx     = _targetX - X;
        float hSpeed = GameConfig.SwiftBatDescentSpeed * 0.9f;
        if (Math.Abs(dx) > 1f)
            X += Math.Sign(dx) * Math.Min(hSpeed * deltaSeconds, Math.Abs(dx));

        X = Math.Clamp(X, 0, GameConfig.ScreenWidth - Width);

        _animTimer += deltaSeconds;
        if (_animTimer >= 1f / GameConfig.BatAnimFps)
        {
            _animTimer = 0f;
            CurrentFrame = (CurrentFrame + 1) % GameConfig.BatFrameCount;
        }
    }
}
