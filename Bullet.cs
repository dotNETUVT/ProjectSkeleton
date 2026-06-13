namespace TheAdventure;
using Silk.NET.Maths;

public class Bullet
{
    private Rectangle<int> _shape;
    private bool _hitBird;

    public Rectangle<int> GetShape()
    {
        return this._shape;
    }
    
    public bool GetHitBird()
    {
        return this._hitBird;
    }

    public void SetShape(Rectangle<int> shape)
    {
        this._shape = shape;
    }
    public void SetHitBird(bool hit)
    {
        this._hitBird = hit;
    }
}