namespace DungeonSnake.Game;

public sealed class SnakeGame
{
    private readonly Random _random = new();
    private readonly LinkedList<GridPosition> _snake = new();
    private Direction _nextDirection = Direction.Right;
    private int _growthPending;

    public SnakeGame(int width, int height)
    {
        if (width < 6 || height < 6)
        {
            throw new ArgumentOutOfRangeException(nameof(width), "Board must be at least 6x6.");
        }

        Width = width;
        Height = height;
        Reset();
    }

    public int Width { get; }

    public int Height { get; }

    public int Score { get; private set; }

    public int HighScore { get; set; }

    public GameStatus Status { get; private set; }

    public Direction CurrentDirection { get; private set; } = Direction.Right;

    public Apple Apple { get; private set; }

    public IReadOnlyCollection<GridPosition> Snake => _snake;

    public GridPosition Head => _snake.First?.Value ?? new GridPosition(0, 0);

    public void Start()
    {
        if (Status is GameStatus.Playing)
        {
            return;
        }

        Reset();
        Status = GameStatus.Playing;
    }

    public void ChangeDirection(Direction direction)
    {
        // Keep the player from turning straight back into the snake.
        if (Status is not GameStatus.Playing || direction.IsOppositeOf(CurrentDirection))
        {
            return;
        }

        _nextDirection = direction;
    }

    public void Tick()
    {
        if (Status is not GameStatus.Playing)
        {
            return;
        }

        CurrentDirection = _nextDirection;
        var nextHead = Head.Move(CurrentDirection);

        if (IsOutside(nextHead) || HitsSelf(nextHead))
        {
            Status = GameStatus.Lost;
            HighScore = Math.Max(HighScore, Score);
            return;
        }

        _snake.AddFirst(nextHead);

        if (nextHead == Apple.Position)
        {
            Score += Apple.Type.ScoreValue();
            HighScore = Math.Max(HighScore, Score);
            _growthPending += Apple.Type.GrowthValue();

            if (_snake.Count == Width * Height)
            {
                Status = GameStatus.Won;
                return;
            }

            Apple = SpawnApple();
        }

        if (_growthPending > 0)
        {
            _growthPending--;
        }
        else
        {
            _snake.RemoveLast();
        }
    }

    private void Reset()
    {
        // Start near the middle with a short snake moving to the right.
        _snake.Clear();
        var start = new GridPosition(Width / 2, Height / 2);
        _snake.AddLast(start);
        _snake.AddLast(start with { X = start.X - 1 });
        _snake.AddLast(start with { X = start.X - 2 });

        Score = 0;
        _growthPending = 0;
        CurrentDirection = Direction.Right;
        _nextDirection = Direction.Right;
        Status = GameStatus.Ready;
        Apple = SpawnApple();
    }

    private bool IsOutside(GridPosition position)
    {
        return position.X < 0 || position.Y < 0 || position.X >= Width || position.Y >= Height;
    }

    private bool HitsSelf(GridPosition position)
    {
        // The tail is allowed because it moves away on the same tick.
        var body = _growthPending > 0 ? _snake : _snake.SkipLast(1);
        return body.Contains(position);
    }

    private Apple SpawnApple()
    {
        // Pick only empty cells so apples don't appear inside the snake.
        var occupied = _snake.ToHashSet();
        var freeCells = Enumerable.Range(0, Width)
            .SelectMany(x => Enumerable.Range(0, Height).Select(y => new GridPosition(x, y)))
            .Where(position => !occupied.Contains(position))
            .ToArray();

        if (freeCells.Length == 0)
        {
            return new Apple(Head, AppleType.Red);
        }

        var position = freeCells[_random.Next(freeCells.Length)];
        return new Apple(position, RollAppleType());
    }

    private AppleType RollAppleType()
    {
        var roll = _random.Next(100);
        // Red is common, green is uncommon, gold is rare.
        return roll switch
        {
            < 70 => AppleType.Red,
            < 92 => AppleType.Green,
            _ => AppleType.Gold,
        };
    }
}
