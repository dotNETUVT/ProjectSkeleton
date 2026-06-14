namespace HarvestRush.Game;
public static class Layout
{
    public const int Width = 800;
    public const int Height = 800;

    public const int HudHeight = 56;
    public const int InventoryHeight = 84;

    public const int Cols = 5;
    public const int Rows = 5;
    public const int Tile = 110;

    public static readonly int GridW = Cols * Tile;
    public static readonly int GridH = Rows * Tile;

    public static readonly int PlayTop = HudHeight;
    public static readonly int PlayBottom = Height - InventoryHeight;

    public static readonly int OriginX = (Width - GridW) / 2;
    public static readonly int OriginY = PlayTop + ((PlayBottom - PlayTop) - GridH) / 2;
}
