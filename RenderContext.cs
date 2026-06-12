
namespace TheAdventure;

public readonly record struct RenderContext(int TileSize, int OffsetX, int OffsetY)
{
    public (int X, int Y) ToPixels(GridPosition position)
    {
        return (OffsetX + position.X * TileSize, OffsetY + position.Y * TileSize);
    }
}

