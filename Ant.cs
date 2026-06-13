namespace TheAdventure;

public class Ant : IUpdatable
{
    private readonly CellType[,] _grid;
    private readonly Point _goal;

    public Point Position { get; private set; }
    public bool IsTrapped { get; private set; }
    public bool ReachedGoal { get; private set; }

    public Ant(Point startPosition, CellType[,] grid, Point goal)
    {
        Position = startPosition;
        _grid = grid;
        _goal = goal;
    }

    public void Update()
    {
        if (IsTrapped || ReachedGoal) return;

        if (Position == _goal)
        {
            ReachedGoal = true;
            return;
        }

        var path = BFS.FindPath(_grid, Position, _goal);

        if (path == null || path.Count == 0)
        {
            IsTrapped = true;
            return;
        }

        Position = path[0];

        if (Position == _goal)
        {
            ReachedGoal = true;
        }
    }
}
