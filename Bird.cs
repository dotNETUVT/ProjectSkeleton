namespace TheAdventure;

public class Bird
{
    private Silk.NET.Maths.Rectangle<int> shape;
    private bool isDead = false;
    public Bird()
    { 
    }

    public Silk.NET.Maths.Rectangle<int> getShape()
    {
        return this.shape;
    }
    
    public bool getisDead()
    {
        return this.isDead;
    }

    public void setShape(Silk.NET.Maths.Rectangle<int> shape)
    {
        this.shape = shape;
    }
    public void setisDead(bool hit)
    {
        this.isDead = hit;
    }
}