using TheAdventure.Game.Rendering;

namespace TheAdventure.Game.Entities;

public sealed class Pipe : GameEntity
{
    public int Width { get; }
    public int GapY { get; }
    public int GapHeight { get; }
    public int GroundY { get; }
    public bool Scored { get; set; }

    private float _scrollSpeed;

    public Pipe(float x, int gapY, int gapHeight, int width, int groundY, float scrollSpeed)
        : base(x, 0)
    {
        Width = width;
        GapY = gapY;
        GapHeight = gapHeight;
        GroundY = groundY;
        _scrollSpeed = scrollSpeed;
    }

    public void SetSpeed(float speed) => _scrollSpeed = speed;

    public AabbBox TopBounds => new(X, 0, Width, GapY);

    public AabbBox BottomBounds => new(X, GapY + GapHeight, Width, GroundY - (GapY + GapHeight));

    public bool IsOffscreen => X + Width < 0;

    public bool HasPassed(float referenceX) => X + Width < referenceX;

    protected override void OnUpdate(float deltaSeconds)
    {
        X -= _scrollSpeed * deltaSeconds;
        if (IsOffscreen)
        {
            Kill();
        }
    }

    // AI-generated
    protected override void OnRender(Renderer renderer)
    {
        DrawPipeColumn(renderer, (int)X, 0, Width, GapY);
        DrawPipeCap(renderer, (int)X - 4, GapY - 24, Width + 8, 24);

        int bottomY = GapY + GapHeight;
        DrawPipeCap(renderer, (int)X - 4, bottomY, Width + 8, 24);
        DrawPipeColumn(renderer, (int)X, bottomY + 24, Width, GroundY - (bottomY + 24));
    }

    private static void DrawPipeColumn(Renderer renderer, int x, int y, int w, int h)
    {
        if (h <= 0)
        {
            return;
        }
        renderer.FillRect(x, y, w, h, RgbColor.PipeBody);
        renderer.FillRect(x + 4, y, 6, h, RgbColor.PipeHighlight);
        renderer.FillRect(x + w - 10, y, 6, h, RgbColor.PipeDark);
        renderer.DrawRectOutline(x, y, w, h, RgbColor.PipeOutline, 2);
    }

    private static void DrawPipeCap(Renderer renderer, int x, int y, int w, int h)
    {
        renderer.FillRect(x, y, w, h, RgbColor.PipeBody);
        renderer.FillRect(x + 4, y + 4, 8, h - 8, RgbColor.PipeHighlight);
        renderer.FillRect(x + w - 12, y + 4, 8, h - 8, RgbColor.PipeDark);
        renderer.DrawRectOutline(x, y, w, h, RgbColor.PipeOutline, 2);
    }
//end of AI-generated
}
