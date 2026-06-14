using Silk.NET.Maths;

namespace TheAdventure;


// end AI-generated
public class UiButton
{
    
    public Rectangle<int> Bounds { get; private set; }

    public UiButton(int x, int y, int width, int height)
    {
        Bounds = new Rectangle<int>(new Vector2D<int>(x, y), new Vector2D<int>(width, height));
    }

  
    public bool IsClicked(int mouseX, int mouseY)
    {
        return mouseX >= Bounds.Origin.X &&
               mouseX <= Bounds.Origin.X + Bounds.Size.X &&
               mouseY >= Bounds.Origin.Y &&
               mouseY <= Bounds.Origin.Y + Bounds.Size.Y;
    }
}

// end AI-generated