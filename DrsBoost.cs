namespace TheAdventure;

public sealed class DrsBoost : Entity
{
    private readonly float _speed;
    private readonly int _windowHeight;
    public DrsBoost(float x,float y,float speed,int windowHeight)
        : base(x, y, 30f, 30f)
    {
        _speed = speed;
        _windowHeight = windowHeight;}
    public override void Update(float deltaSeconds)
    {
        Y += _speed * deltaSeconds;

        if(IsBelowScreen(_windowHeight))
        {
            Deactivate();}}
}