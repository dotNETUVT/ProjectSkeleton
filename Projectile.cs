using System;
using Silk.NET.Maths;

namespace NutriQuest;

public class Projectile
{
    public float X { get; private set; }
    public float Y { get; private set; }
    public int Size { get; private set; } = 10;
    public float DirX { get; private set; }
    public float DirY { get; private set; }
    public float Speed { get; private set; } = 10f;

    public Projectile(int startX, int startY, int targetX, int targetY)
    {
        X = startX;
        Y = startY;

        // Direction
        float dx = targetX - startX;
        float dy = targetY - startY;
        float length = (float)Math.Sqrt(dx * dx + dy * dy);
        
        if (length > 0)
        {
            DirX = dx / length;
            DirY = dy / length;
        }
    }

    public void Update()
    {
        X += DirX * Speed;
        Y += DirY * Speed;
    }

    public Rectangle<int> GetBounds()
    {
        return new Rectangle<int>((int)X, (int)Y, Size, Size);
    }

}