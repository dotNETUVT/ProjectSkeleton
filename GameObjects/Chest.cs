using TheAdventure.Models;

namespace TheAdventure.GameObjects;

public sealed class Chest : GameObject
{
    private readonly SpriteSheet _spriteSheet;

    public Chest(int x, int y, int width, int height, SpriteSheet spriteSheet)
    {
        X = x;
        Y = y;
        Width = width;
        Height = height;
        _spriteSheet = spriteSheet;
        _spriteSheet.ActivateAnimation("Closed");
    }

    public int X { get; }
    public int Y { get; }
    public int Width { get; }
    public int Height { get; }
    public bool IsOpen { get; private set; }

    public void Open()
    {
        if (IsOpen)
        {
            return;
        }

        IsOpen = true;
        _spriteSheet.ActivateAnimation("Open");
    }

    public (int X, int Y, int Width, int Height) GetHitbox()
    {
        return (X, Y, Width, Height);
    }

    public void Render(GameRenderer renderer)
    {
        _spriteSheet.Render(
            renderer,
            (X + Width / 2, Y + Height / 2),
            Width,
            Height
        );
    }
}