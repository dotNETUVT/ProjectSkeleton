// AI-generated
using Silk.NET.SDL;

namespace TheAdventure;

public sealed class CircleCharacter
{
    public const int DefaultRadius = 16;
    private const int MoveStepPixels = 5;

    public int X { get; private set; }
    public int Y { get; private set; }
    public int Radius { get; }

    public CircleCharacter(int x, int y, int radius = DefaultRadius)
    {
        X = x;
        Y = y;
        Radius = radius;
    }

    public void OnKeyDown(KeyCode key)
    {
        switch (key)
        {
            case KeyCode.Up:
                Y -= MoveStepPixels;
                break;
            case KeyCode.Down:
                Y += MoveStepPixels;
                break;
            case KeyCode.Left:
                X -= MoveStepPixels;
                break;
            case KeyCode.Right:
                X += MoveStepPixels;
                break;
        }
    }

    public unsafe void Draw(Sdl sdl, Renderer* renderer)
    {
        sdl.SetRenderDrawColor(renderer, 255, 255, 0, 255);

        var radiusSquared = Radius * Radius;
        for (var dy = -Radius; dy <= Radius; dy++)
        {
            for (var dx = -Radius; dx <= Radius; dx++)
            {
                if (dx * dx + dy * dy <= radiusSquared)
                {
                    sdl.RenderDrawPoint(renderer, X + dx, Y + dy);
                }
            }
        }
    }
}
// end AI-generated
