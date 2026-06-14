using TheAdventure.Game.Rendering;

namespace TheAdventure.Game.Entities;

public sealed class Ground : GameEntity
{
    private readonly int _width;
    private readonly int _height;
    private float _scroll;
    private float _scrollSpeed;

    public Ground(float y, int width, int height, float scrollSpeed)
        : base(0, y)
    {
        _width = width;
        _height = height;
        _scrollSpeed = scrollSpeed;
    }

    public int TopY => (int)Y;

    public AabbBox Bounds => new(0, Y, _width, _height);

    public void SetSpeed(float speed) => _scrollSpeed = speed;

    protected override void OnUpdate(float deltaSeconds)
    {
        _scroll = (_scroll + _scrollSpeed * deltaSeconds) % 32f;
    }

    // AI-generated
    protected override void OnRender(Renderer renderer)
    {
        renderer.FillRect(0, (int)Y, _width, 6, RgbColor.GroundTop);
        renderer.FillRect(0, (int)Y + 6, _width, _height - 6, RgbColor.GroundBody);

        int offset = (int)_scroll;
        for (int x = -offset; x < _width; x += 32)
        {
            renderer.FillRect(x, (int)Y + 16, 16, 6, RgbColor.GroundDark);
            renderer.FillRect(x + 16, (int)Y + 26, 12, 4, RgbColor.GroundDark);
        }
    }
//end of AI-generated
}
