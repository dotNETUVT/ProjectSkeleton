using Silk.NET.SDL;

namespace TheAdventure;

public class Spaceship : IGameObject
{
    public int X { get; set; }
    public int Y { get; set; }
    private int _size = 50;

    public Spaceship(int x, int y)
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
        sdl.SetRenderDrawColor(renderer, 0, 255, 100, 255);
        for (int i = 0; i < _size; i++)
            sdl.RenderDrawLine(renderer, X, Y + i, X + _size, Y + i);

        sdl.SetRenderDrawColor(renderer, 255, 255, 255, 255);
        for (int i = 0; i < 10; i++)
            sdl.RenderDrawLine(renderer, X + 10, Y + 10 + i, X + 40, Y + 10 + i);

        sdl.SetRenderDrawColor(renderer, 0, 150, 255, 255);
        for (int i = 0; i < 15; i++)
            sdl.RenderDrawLine(renderer, X + 15, Y + 25 + i, X + 35, Y + 25 + i);
    }
    // end AI-generated

}