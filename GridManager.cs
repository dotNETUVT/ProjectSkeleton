namespace TheAdventure;

public class GridManager
{
    public const int Rows = 10;
    public const int Cols = 16;
    public const int CellSize = 48;

    public static readonly Point SpawnPoint = new(4, 0);
    public static readonly Point GoalPoint = new(4, 15);

    private readonly CellType[,] _grid = new CellType[Rows, Cols];

    public CellType[,] Grid => _grid;

    public Action<Point>? ValidateWallPlacement { get; set; }
    public event Action<string>? StatusMessage;

    public GridManager()
    {
        _grid[SpawnPoint.R, SpawnPoint.C] = CellType.Spawn;
        _grid[GoalPoint.R, GoalPoint.C] = CellType.Goal;
    }

    public void Reset()
    {
        for (int r = 0; r < Rows; r++)
            for (int c = 0; c < Cols; c++)
                _grid[r, c] = CellType.Empty;

        _grid[SpawnPoint.R, SpawnPoint.C] = CellType.Spawn;
        _grid[GoalPoint.R, GoalPoint.C] = CellType.Goal;
    }

    public void HandleClick(Point p)
    {
        if (_grid[p.R, p.C] == CellType.Spawn || _grid[p.R, p.C] == CellType.Goal)
            return;

        if (_grid[p.R, p.C] == CellType.Wall)
        {
            _grid[p.R, p.C] = CellType.Empty;
            return;
        }

        _grid[p.R, p.C] = CellType.Wall;

        try
        {
            ValidateWallPlacement?.Invoke(p);
        }
        catch (InvalidPlacementException)
        {
            _grid[p.R, p.C] = CellType.Empty;
            StatusMessage?.Invoke("Path blocked — wall removed");
        }
    }
}
