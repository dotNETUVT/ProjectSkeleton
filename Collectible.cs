using Silk.NET.Maths;

namespace NutriQuest;

public class Collectible
{
    public Rectangle<int> Bounds;

    public Collectible(int x, int y, int size)
    {
        Bounds = new Rectangle<int>(x, y, size, size);
    }

}