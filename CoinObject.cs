namespace TheAdventure;

public sealed class CoinObject : GameEntity
{
    public CoinObject(GridPosition position)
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
        renderer.FillRect(x + tile / 3, y + tile / 4, tile / 3, tile / 2, Rgba.Coin);
        renderer.FillRect(x + tile / 4, y + tile / 3, tile / 2, tile / 3, Rgba.Coin);
    }
}
