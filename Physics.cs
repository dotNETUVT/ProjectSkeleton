using Silk.NET.Maths;

namespace NutriQuest;

public static class Physics
{
    public static bool CheckCollision(Rectangle<int> a, Rectangle<int> b)
    {
        return (a.Origin.X < b.Origin.X + b.Size.X &&
                a.Origin.X + a.Size.X > b.Origin.X &&
                a.Origin.Y < b.Origin.Y + b.Size.Y &&
                a.Origin.Y + a.Size.Y > b.Origin.Y);
    }
}