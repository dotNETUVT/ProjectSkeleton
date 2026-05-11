using System.Collections.Generic;

namespace TheAdventure;

public class NormalSkeleton : Enemy
{
    public int XPValue { get; private set; } = 20;
    
    public NormalSkeleton(float worldWidth, float worldHeight, int health, float speed) 
        : base(worldWidth, worldHeight, health, speed)
    {
        Width = 48;
        Height = 48;
        Speed = 260f;
    }
}