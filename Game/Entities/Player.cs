namespace TheAdventure.Game.Entities;

/// <summary>The player-controlled cat.</summary>
public sealed class Player : IEntity
{
    public float X { get; private set; }
    public float Y { get; private set; }
    public int Width  => GameConfig.PlayerWidth;
    public int Height => GameConfig.PlayerHeight;
    public bool IsExpired => false;

    public Player()
    {
        X = (GameConfig.ScreenWidth  - GameConfig.PlayerWidth)  / 2f;
        Y =  GameConfig.ScreenHeight - GameConfig.PlayerHeight  - 20;
    }

    public void Update(float deltaSeconds) { }

    public void MoveLeft()  => X = Math.Max(0, X - GameConfig.PlayerStepSize);
    public void MoveRight() => X = Math.Min(GameConfig.ScreenWidth - Width, X + GameConfig.PlayerStepSize);

    public bool Intersects(float ox, float oy, int ow, int oh) =>
        X < ox + ow && X + Width > ox && Y < oy + oh && Y + Height > oy;
}
