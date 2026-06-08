namespace TheAdventure;

public sealed class Obstacle : Entity
{
    private readonly float _speed;
    private readonly int _windowHeight;
    public Obstacle(float x,float y,float width, float height, float speed, int windowHeight)
        : base(x, y, width, height)
    {
        _speed = speed;
        _windowHeight = windowHeight;
    }
    public override void Update(float deltaSeconds)
    {
        Y += _speed * deltaSeconds;
        if(IsBelowScreen(_windowHeight))
        {
            Deactivate();}
    }
}