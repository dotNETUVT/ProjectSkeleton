namespace TheAdventure;

public class Zombie : Enemy
{
    public int XPValue { get; private set; } = 10;
    
    public Zombie(float worldWidth, float worldHeight) 
        : base(worldWidth, worldHeight, 50, 100f)
    {
        Speed = 200f;
    }
}