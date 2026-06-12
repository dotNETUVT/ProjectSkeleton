using Silk.NET.Maths;
using Silk.NET.SDL;

namespace TheAdventure;

public sealed class Obstacle : IGameEntity
{
    private float _x;
    private readonly int _y;
    private readonly int _width;
    private readonly int _height;
    private readonly float _speed;
    private const int GroundY = 700;

    public bool IsOffScreen => _x + _width < 0;

    public Obstacle(int width, int height, float speed)
    {
        _x = 820f;
        _width = width;
        _height = height;
        _speed = speed;
        _y = GroundY - height;
    }

    public void Update(float deltaTime)
    {
        _x -= _speed * deltaTime;
    }

    public void Render(Sdl sdl, IntPtr renderer)
    {
        unsafe
        {
            var r = (Renderer*)renderer;
            sdl.SetRenderDrawColor(r, 160, 50, 50, 255);
            var body = new Rectangle<int>((int)_x, _y, _width, _height);
            sdl.RenderFillRect(r, ref body);
            sdl.SetRenderDrawColor(r, 100, 30, 30, 255);
            var top = new Rectangle<int>((int)_x, _y, _width, 6);
            sdl.RenderFillRect(r, ref top);
        }
    }

    public Rectangle<int> Bounds => new((int)_x, _y, _width, _height);
}
