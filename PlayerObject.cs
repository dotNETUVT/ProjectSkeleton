namespace TheAdventure;

public sealed class PlayerObject : GameEntity
{
    public PlayerObject(GridPosition position)
        : base(position)
    {
    }

    public bool HasKey { get; private set; }
    public int Lives { get; private set; } = 1;

    public void MoveTo(GridPosition position)
    {
        Position = position;
    }

    public void PickUpKey()
    {
        HasKey = true;
    }

    public void Kill()
    {
        Lives = 0;
        IsActive = false;
    }

    public override void Render(GameRenderer renderer, RenderContext context)
    {
        var tile = context.TileSize;
        var (x, y) = context.ToPixels(Position);
        renderer.FillRect(x + tile / 4, y + tile / 5, tile / 2, tile * 3 / 5, Rgba.Player);
        renderer.FillRect(x + tile / 3, y + tile / 10, tile / 3, tile / 6, Rgba.White);
    }
}
