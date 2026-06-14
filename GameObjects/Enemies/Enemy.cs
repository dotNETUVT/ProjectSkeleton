using TheAdventure.Models;

namespace TheAdventure.GameObjects.Enemies;

public abstract class Enemy : GameObject
{
    protected Enemy(int x, int y, int width, int height, int speed)
    {
        X = x;
        Y = y;
        Width = width;
        Height = height;
        Speed = speed;
        IsActive = true;
    }

    public int X { get; protected set; }
    public int Y { get; protected set; }
    public int Width { get; }
    public int Height { get; }
    public int Speed { get; }
    public bool IsActive { get; private set; }

    public virtual void Update(double millisecondsSinceLastFrame)
    {
        var pixelsToMove = (int)(Speed * (millisecondsSinceLastFrame / 1000.0));
        Y -= pixelsToMove;
    }

    public virtual (int X, int Y, int Width, int Height) GetHitbox()
    {
        return (X, Y, Width, Height);
    }

    public bool IsAbove(int worldY)
    {
        return Y + Height < worldY;
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    public abstract void Render(GameRenderer renderer);
}