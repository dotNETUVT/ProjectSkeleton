namespace TheAdventure.Game.Entities;

/// <summary>A yarn ball fired upward by the player.</summary>
public sealed class Projectile : IEntity
{
    public float X { get; private set; }
    public float Y { get; private set; }
    public int Width  => GameConfig.ProjectileSize;
    public int Height => GameConfig.ProjectileSize;
    public bool IsExpired { get; set; }

    public Projectile(float x, float y)
    {
        X = x;
        Y = y;
    }

    public void Update(float deltaSeconds)
    {
        Y -= GameConfig.ProjectileSpeed * deltaSeconds;
        if (Y + Height < 0) IsExpired = true;
    }

    public bool Intersects(float ox, float oy, int ow, int oh) =>
        X < ox + ow && X + Width > ox && Y < oy + oh && Y + Height > oy;
}
