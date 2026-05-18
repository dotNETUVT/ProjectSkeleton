namespace TheAdventure.Models;

public class FoodSpawner
{
    private readonly Random _random;
    private readonly GameBoard _board;

    public FoodSpawner(GameBoard board)
    {
        _board = board;
        _random = new Random();
    }

    public GridPosition? PickEmptyCell(Snake snake)
    {
        HashSet<GridPosition> occupied = new HashSet<GridPosition>();
        foreach (GridPosition segment in snake.Segments)
        {
            occupied.Add(segment);
        }

        int totalCells = _board.Columns * _board.Rows;
        if (occupied.Count >= totalCells)
        {
            return null;
        }

        while (true)
        {
            int col = _random.Next(_board.Columns);
            int row = _random.Next(_board.Rows);
            GridPosition candidate = new GridPosition(col, row);
            if (!occupied.Contains(candidate))
            {
                return candidate;
            }
        }
    }
}