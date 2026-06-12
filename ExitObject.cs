namespace TheAdventure;

public sealed class ExitObject : GameEntity
{
    public ExitObject(GridPosition position)
        : base(position)
    {
    }

    public override void Render(GameRenderer renderer, RenderContext context)
    {
        var tile = context.TileSize;
        var (x, y) = context.ToPixels(Position);
        renderer.DrawRect(x + tile / 5, y + tile / 6, tile * 3 / 5, tile * 2 / 3, Rgba.ExitLocked);
        renderer.FillRect(x + tile * 3 / 8, y + tile / 3, tile / 4, tile / 3, Rgba.ExitOpen);
    }
}
