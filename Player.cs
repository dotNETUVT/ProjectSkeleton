using Silk.NET.SDL;

namespace TheAdventure;

public class Player : IGameObject
{
    public int X { get; set; }
    public int Y { get; set; }
    private int _speed = 4;
    public int HP { get; set; } = 5;

    public Player(int startX, int startY)
    {
        X = startX;
        Y = startY;
    }

    public void Update(bool up, bool down, bool left, bool right)
    {
        if (up) Y -= _speed;
        if (down) Y += _speed;
        if (left) X -= _speed;
        if (right) X += _speed;
    }

    // AI-generated
    public unsafe void Render(Sdl sdl, Renderer* renderer)
    {
        sdl.SetRenderDrawColor(renderer, 220, 220, 220, 255);
        for (int i = 0; i < 20; i++)
            sdl.RenderDrawLine(renderer, X + 5, Y + 12 + i, X + 25, Y + 12 + i);

        sdl.SetRenderDrawColor(renderer, 255, 255, 255, 255);
        for (int i = 0; i < 10; i++)
            sdl.RenderDrawLine(renderer, X + 6 + i / 4, Y + i, X + 24 - i / 4, Y + i);

        sdl.SetRenderDrawColor(renderer, 100, 180, 255, 255);
        for (int i = 0; i < 5; i++)
            sdl.RenderDrawLine(renderer, X + 9, Y + 3 + i, X + 21, Y + 3 + i);

        sdl.SetRenderDrawColor(renderer, 180, 180, 180, 255);
        for (int i = 0; i < 8; i++)
        {
            sdl.RenderDrawLine(renderer, X + 7, Y + 32 + i, X + 13, Y + 32 + i);
            sdl.RenderDrawLine(renderer, X + 17, Y + 32 + i, X + 23, Y + 32 + i);
        }

        sdl.SetRenderDrawColor(renderer, 255, 140, 0, 255);
        for (int i = 0; i < 15; i++)
            sdl.RenderDrawLine(renderer, X, Y + 12 + i, X + 5, Y + 12 + i);
    }
    // end AI-generated

}