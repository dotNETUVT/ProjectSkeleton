namespace TheAdventure;

public abstract class Entity : IGameEntity
{
    protected Entity(float x,float y,float width,float height)
    {
        X =x;
        Y=y;
        Width=width;
        Height= height;}

    public float X {get;protected set;}
    public float Y {get;protected set;}
    public float Width{ get; }
    public float Height{ get; }
    public bool IsActive{ get;private set; }= true;
    public abstract void Update(float deltaSeconds);
    public void Deactivate()
    {
        IsActive = false;}

    public bool Intersects(Entity other)
    {
        return X < other.X + other.Width &&
               X + Width > other.X &&
               Y < other.Y + other.Height &&
               Y + Height > other.Y;
    }
    protected bool IsBelowScreen(int windowHeight)
    {
        return Y > windowHeight + Height;
    }
}