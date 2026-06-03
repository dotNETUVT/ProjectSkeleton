namespace TheAdventure.Game.Entities;

public enum ObstacleType { YarnBall, Droplet, Cucumber }

/// <summary>A falling obstacle the player must dodge.</summary>
public sealed class Obstacle : IEntity
{
    public float X { get; private set; }
    public float Y { get; private set; }
    public int Width  => GameConfig.ObstacleSize;
    public int Height => GameConfig.ObstacleSize;
    public bool IsExpired { get; private set; }
    public ObstacleType Type { get; }

    public Obstacle(ObstacleType type, float x)
    {
        Type = type;
        X    = x;
        Y    = -GameConfig.ObstacleSize;
    }

    public void Update(float deltaSeconds)
    {
        Y += GameConfig.ObstacleBaseSpeed * deltaSeconds;
        if (Y > GameConfig.ScreenHeight)
            IsExpired = true;
    }

    public bool Intersects(float ox, float oy, int ow, int oh) =>
        X < ox + ow && X + Width > ox && Y < oy + oh && Y + Height > oy;
}
