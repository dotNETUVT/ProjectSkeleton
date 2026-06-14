using Silk.NET.SDL;

namespace TheAdventure;

public class OxygenPickup : IGameObject
{
    public int X { get; set; }
    public int Y { get; set; }
    public bool IsCollected { get; set; } = false;
    private int _size = 15;

    public OxygenPickup(int x, int y)
    {
        X = x;
        Y = y;
    }

    public bool CollidesWith(Player player)
    {
        return X < player.X + 30 &&
               X + _size > player.X &&
               Y < player.Y + 30 &&
               Y + _size > player.Y;
    }

    // AI-generated
    public unsafe void Render(Sdl sdl, Renderer* renderer)
    {
        sdl.SetRenderDrawColor(renderer, 0, 200, 255, 255);
        for (int i = 0; i < _size; i++)
            sdl.RenderDrawLine(renderer, X, Y + i, X + _size, Y + i);

        sdl.SetRenderDrawColor(renderer, 255, 255, 255, 255);
        for (int i = 0; i < 5; i++)
            sdl.RenderDrawLine(renderer, X + 3, Y + 3 + i, X + 12, Y + 3 + i);
    }
    // end AI-generated

}