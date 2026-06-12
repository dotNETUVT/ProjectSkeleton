namespace TheAdventure;

public sealed class KeyObject : GameEntity
{
    public KeyObject(GridPosition position)
        : base(position)
    {
    }

    public void Collect()
    {
        IsActive = false;
    }

    public override void Render(GameRenderer renderer, RenderContext context)
    {
        if (!IsActive)
        {
            return;
        }

        var tile = context.TileSize;
        var (x, y) = context.ToPixels(Position);
        renderer.FillRect(x + tile / 5, y + tile * 2 / 5, tile / 3, tile / 5, Rgba.Key);
        renderer.FillRect(x + tile / 2, y + tile * 7 / 16, tile / 3, tile / 8, Rgba.Key);
        renderer.FillRect(x + tile * 3 / 4, y + tile / 2, tile / 12, tile / 5, Rgba.Key);
    }
}
