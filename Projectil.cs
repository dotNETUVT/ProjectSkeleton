namespace TheAdventure;

public class Projectil
{
    private Silk.NET.Maths.Rectangle<int> shape;
    private bool hitBird = false;
    public Projectil()
    { 
    }

    public Silk.NET.Maths.Rectangle<int> getShape()
    {
        return this.shape;
    }
    
    public bool getHitBird()
    {
        return this.hitBird;
    }

    public void setShape(Silk.NET.Maths.Rectangle<int> shape)
    {
        this.shape = shape;
    }
    public void setHitBird(bool hit)
    {
        this.hitBird = hit;
    }
}