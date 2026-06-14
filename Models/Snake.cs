namespace TheAdventure.Models;

/// <summary>
/// The player-controlled snake. Manages body segments, movement, and collision detection.
/// </summary>
public class Snake : IGameObject
{
    private readonly LinkedList<GridPoint> _body = new();
    private readonly int _gridWidth;
    private readonly int _gridHeight;

    public Direction CurrentDirection { get; private set; }
    public bool IsAlive { get; private set; } = true;
    public GridPoint Head => _body.First!.Value;
    public int Length => _body.Count;

    // Interface implementation — converts the linked list to a read-only snapshot.
    public IReadOnlyList<GridPoint> OccupiedCells => _body.ToList();

    public Snake(int gridWidth, int gridHeight)
    {
        _gridWidth = gridWidth;
        _gridHeight = gridHeight;
        Reset();
    }

    /// <summary>
    /// Resets the snake to its starting position in the center of the grid.
    /// </summary>
    public void Reset()
    {
        _body.Clear();

        int centerX = _gridWidth / 2;
        int centerY = _gridHeight / 2;

        // Start with 3 segments going right
        _body.AddFirst(new GridPoint(centerX, centerY));
        _body.AddLast(new GridPoint(centerX - 1, centerY));
        _body.AddLast(new GridPoint(centerX - 2, centerY));

        CurrentDirection = Direction.Right;
        IsAlive = true;
    }

    /// <summary>
    /// Attempts to change direction. Ignores 180° reversals.
    /// Demonstrates pattern matching with tuple patterns.
    /// </summary>
    public void ChangeDirection(Direction newDirection)
    {
        bool isOpposite = (CurrentDirection, newDirection) switch
        {
            (Direction.Up, Direction.Down)    => true,
            (Direction.Down, Direction.Up)    => true,
            (Direction.Left, Direction.Right) => true,
            (Direction.Right, Direction.Left) => true,
            _ => false
        };

        if (!isOpposite)
        {
            CurrentDirection = newDirection;
        }
    }

    /// <summary>
    /// Advances the snake by one cell. Returns true if the move was valid.
    /// </summary>
    /// <param name="grow">If true, the tail is not removed (snake grows by one).</param>
    public bool Update(bool grow)
    {
        if (!IsAlive) return false;

        var newHead = Head.Move(CurrentDirection);

        // Wall collision
        if (newHead.X < 0 || newHead.X >= _gridWidth ||
            newHead.Y < 0 || newHead.Y >= _gridHeight)
        {
            IsAlive = false;
            return false;
        }

        // Self collision — uses LINQ .Any()
        if (_body.Any(segment => segment == newHead))
        {
            IsAlive = false;
            return false;
        }

        _body.AddFirst(newHead);

        if (!grow)
        {
            _body.RemoveLast();
        }

        return true;
    }
}