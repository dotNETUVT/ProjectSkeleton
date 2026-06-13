namespace TheAdventure;
using Silk.NET.Maths;
public class Bird
{
    private Rectangle<int> _shape;
    private bool _isDead;

    public Rectangle<int> GetShape()
    {
        return this._shape;
    }
    
    public bool GetisDead()
    {
        return this._isDead;
    }

    public void SetShape(Rectangle<int> shape)
    {
        this._shape = shape;
    }
    public void SetisDead(bool hit)
    {
        this._isDead = hit;
    }
}