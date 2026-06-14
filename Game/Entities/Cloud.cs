using TheAdventure.Game.Rendering;

namespace TheAdventure.Game.Entities;


public sealed class Cloud : GameEntity
{
    private readonly int _width;
    private readonly int _height;
    private readonly float _scrollSpeed;
    private readonly int _worldWidth;

    public Cloud(float x, float y, int width, int height, float scrollSpeed, int worldWidth)
        : base(x, y)
    {
        _width = width;
        _height = height;
        _scrollSpeed = scrollSpeed;
        _worldWidth = worldWidth;
    }

    protected override void OnUpdate(float deltaSeconds)
    {
        X -= _scrollSpeed * deltaSeconds;
        if (X + _width < 0)
        {
            X = _worldWidth;
        }
    }

    // AI-generated
    protected override void OnRender(Renderer renderer)
    {
        int x = (int)X;
        int y = (int)Y;
        renderer.FillRect(x + _width / 4, y, _width / 2, _height, RgbColor.Cloud);
        renderer.FillRect(x, y + _height / 3, _width, _height / 2, RgbColor.Cloud);
        renderer.FillRect(x + _width / 6, y + _height / 6, _width * 2 / 3, _height * 2 / 3, RgbColor.Cloud);
    }
//end of AI-generated
}
