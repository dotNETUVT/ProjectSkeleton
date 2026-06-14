using TheAdventure.Models;

namespace TheAdventure.GameObjects;

public sealed class Pearl : GameObject
{
    private readonly SpriteSheet _spriteSheet;
    public int X { get; }
    public int Y { get; }
    public int Size { get; }
    public bool IsCollected { get; private set; }

    public Pearl(int x, int y, int size, SpriteSheet spriteSheet)
    {
        X = x;
        Y = y;
        Size = size;
        _spriteSheet = spriteSheet;
    }

    public (int X, int Y, int Width, int Height) GetHitbox()
    {
        return (X, Y, Size, Size);
    }

    public void Collect()
    {
        IsCollected = true;
    }

    public void Render(GameRenderer renderer)
    {
        if (IsCollected)
        {
            return;
        }

        _spriteSheet.Render(
            renderer,
            (X + Size / 2, Y + Size / 2),
            Size,
            Size
        );
    }
}