namespace TheAdventure.Models;

/// <summary>
/// A food item that spawns at a random empty cell on the grid.
/// </summary>
public class Food : IGameObject
{
    private GridPoint _position;
    private readonly int _gridWidth;
    private readonly int _gridHeight;
    private readonly Random _random = new();

    public GridPoint Position => _position;

    // Interface implementation — food occupies exactly one cell.
    public IReadOnlyList<GridPoint> OccupiedCells => [_position];

    public Food(int gridWidth, int gridHeight)
    {
        _gridWidth = gridWidth;
        _gridHeight = gridHeight;
        _position = new GridPoint(gridWidth / 2 + 5, gridHeight / 2);
    }

    /// <summary>
    /// Moves the food to a random cell that is not in <paramref name="occupiedCells"/>.
    /// Demonstrates LINQ with SelectMany, Where, and ToList.
    /// </summary>
    public void Respawn(IReadOnlyList<GridPoint> occupiedCells)
    {
        var availableCells = Enumerable.Range(0, _gridWidth)
            .SelectMany(
                x => Enumerable.Range(0, _gridHeight),
                (x, y) => new GridPoint(x, y))
            .Where(cell => !occupiedCells.Contains(cell))
            .ToList();

        if (availableCells.Count > 0)
        {
            _position = availableCells[_random.Next(availableCells.Count)];
        }
    }
}