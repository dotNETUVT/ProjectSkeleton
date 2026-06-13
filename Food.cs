namespace TheAdventure;

/// <summary>
/// A single food item placed on a random free grid cell.
/// Implements <see cref="IRenderable"/> so the game loop can render it uniformly.
/// </summary>
public sealed class Food : IRenderable
{
    private const int CellSize = 40;

    private static readonly Random _rng = new();

    private Position _position;
    private readonly (byte R, byte G, byte B) _color;

    public Position Position => _position;

    public Food(int gridWidth, int gridHeight, IEnumerable<Position> occupied,
                (byte R, byte G, byte B) color)
    {
        _color = color;
        Respawn(gridWidth, gridHeight, occupied);
    }

    /// <summary>
    /// Picks a new random position that is not currently occupied by the snake.
    /// LINQ enumerates all free cells and picks one at random.
    /// </summary>
    // AI-generated
    public void Respawn(int gridWidth, int gridHeight, IEnumerable<Position> occupied)
    {
        var occupiedSet = new HashSet<Position>(occupied);

        var freeCells = Enumerable.Range(0, gridWidth)
            .SelectMany(x => Enumerable.Range(0, gridHeight)
                .Select(y => new Position(x, y)))
            .Where(p => !occupiedSet.Contains(p))
            .ToList();

        if (freeCells.Count == 0)
            throw new GameException("No free cells remain — the board is completely full!");

        _position = freeCells[_rng.Next(freeCells.Count)];
    }
    // end AI-generated

    public void Render(SdlRenderer renderer)
    {
        int px = _position.X * CellSize;
        int py = _position.Y * CellSize;

        // Outer square in player-chosen color
        var (r, g, b) = _color;
        renderer.SetDrawColor(r, g, b);
        renderer.FillRect(px + 4, py + 4, CellSize - 8, CellSize - 8);

        // Brighter inner highlight (lighten each channel)
        renderer.SetDrawColor(
            (byte)Math.Min(255, r + 60),
            (byte)Math.Min(255, g + 60),
            (byte)Math.Min(255, b + 60));
        renderer.FillRect(px + 9, py + 9, CellSize - 22, CellSize - 22);
    }
}
