namespace NeonRider;


public abstract class GameObject
{
    public double Z { get; set; }
    public double LaneOffset { get; set; }
    public bool IsAlive { get; set; } = true;

    public double HitboxRadius { get; protected set; } 

    protected GameObject(double startZ, double laneOffset)
    {
        Z = startZ;
        LaneOffset = laneOffset;
    }
}
public class Obstacle : GameObject
{
    public Obstacle(double startZ, double laneOffset) : base(startZ, laneOffset)
    {
        HitboxRadius = 200.0;
    }
}

public class Collectible : GameObject
{
    public Collectible(double startZ, double laneOffset) : base(startZ, laneOffset)
    {
        HitboxRadius = 400.0;
    }
}