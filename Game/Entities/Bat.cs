namespace TheAdventure.Game.Entities;

public sealed class Bat : Enemy
{
    public override int Width  => GameConfig.BatWidth;
    public override int Height => GameConfig.BatHeight;
    protected override bool IsOffScreen => Y > GameConfig.ScreenHeight;

    public int CurrentFrame { get; private set; }
    private float _animTimer;
    private float _speedMultiplier;
    private float _targetX;   

    public Bat(float startX, float speedMultiplier = 1f)
    {
        X                = startX;
        Y                = -GameConfig.BatHeight;
        Hp               = GameConfig.BatMaxHp;
        _speedMultiplier = speedMultiplier;
        _targetX         = startX; // updated each frame
    }

    /// <summary>Call each frame with the player's current X so the bat tracks them.</summary>
    public void SetTargetX(float playerX) => _targetX = playerX;

    public override void Update(float deltaSeconds)
    {
        // Descend
        Y += GameConfig.BatDescentSpeed * _speedMultiplier * deltaSeconds;

        float dx = _targetX - X;
        float hSpeed = GameConfig.BatDescentSpeed * 0.6f * _speedMultiplier;
        if (Math.Abs(dx) > 1f)
            X += Math.Sign(dx) * Math.Min(hSpeed * deltaSeconds, Math.Abs(dx));

        X = Math.Clamp(X, 0, GameConfig.ScreenWidth - Width);

        // Animate (REMINDER: i need to modify this later it doesnt look good)
        _animTimer += deltaSeconds;
        if (_animTimer >= 1f / GameConfig.BatAnimFps)
        {
            _animTimer = 0f;
            CurrentFrame = (CurrentFrame + 1) % GameConfig.BatFrameCount;
        }
    }
}
