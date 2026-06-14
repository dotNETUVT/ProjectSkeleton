using TheAdventure.Entities;
using TheAdventure.World;

namespace TheAdventure.Game;

public sealed class GameState
{
    public const int BoardWidth = 20;
    public const int BoardHeight = 20;

    private const int RequiredTreasuresToWin = 5;

    private readonly List<Enemy> _enemies;
    private readonly List<Treasure> _treasures;

    private int _turnCounter;

    private GameState(
        Grid<Tile> board,
        Player player,
        List<Enemy> enemies,
        List<Treasure> treasures,
        Position exitPosition)
    {
        Board = board;
        Player = player;
        _enemies = enemies;
        _treasures = treasures;
        ExitPosition = exitPosition;
    }

    public Grid<Tile> Board { get; }

    public Player Player { get; }

    public IReadOnlyList<Enemy> Enemies => _enemies;

    public IReadOnlyList<Treasure> Treasures => _treasures;

    public Position ExitPosition { get; }

    public GameStatus Status { get; private set; } = GameStatus.Running;

    public int CollectedTreasures { get; private set; }

    public int RequiredTreasures => RequiredTreasuresToWin;

    public static GameState CreateDefault()
    {
        var board = new Grid<Tile>(BoardWidth, BoardHeight, Tile.Floor);

        AddBorderWalls(board);
        AddInnerWalls(board);

        var exitPosition = new Position(18, 18);
        board[exitPosition] = Tile.Exit;

        var player = new Player(new Position(1, 1));

        var treasures = new List<Treasure>
        {
            new(new Position(3, 3), 100),
            new(new Position(6, 5), 100),
            new(new Position(14, 4), 100),
            new(new Position(8, 15), 100),
            new(new Position(16, 13), 100),
            new(new Position(4, 17), 100)
        };

        var enemies = new List<Enemy>
        {
            new(new Position(12, 10)),
            new(new Position(17, 6)),
            new(new Position(5, 14))
        };

        return new GameState(board, player, enemies, treasures, exitPosition);
    }

    public void Update(Direction direction)
    {
        if (Status != GameStatus.Running || direction == Direction.None)
        {
            return;
        }

        _turnCounter++;

        TryMovePlayer(direction);
        CheckEnemyCollision();

        if (Status != GameStatus.Running)
        {
            return;
        }

        if (_turnCounter % 2 == 0)
        {
            MoveEnemies();
            CheckEnemyCollision();
        }
    }

    private static void AddBorderWalls(Grid<Tile> board)
    {
        for (var x = 0; x < board.Width; x++)
        {
            board[new Position(x, 0)] = Tile.Wall;
            board[new Position(x, board.Height - 1)] = Tile.Wall;
        }

        for (var y = 0; y < board.Height; y++)
        {
            board[new Position(0, y)] = Tile.Wall;
            board[new Position(board.Width - 1, y)] = Tile.Wall;
        }
    }

    private static void AddInnerWalls(Grid<Tile> board)
    {
        for (var x = 3; x < 16; x++)
        {
            board[new Position(x, 8)] = Tile.Wall;
        }

        for (var y = 10; y < 17; y++)
        {
            board[new Position(10, y)] = Tile.Wall;
        }

        board[new Position(7, 8)] = Tile.Floor;
        board[new Position(10, 13)] = Tile.Floor;
    }

    private void TryMovePlayer(Direction direction)
    {
        var newPosition = Player.Position.Move(direction);

        if (!CanWalkTo(newPosition))
        {
            return;
        }

        Player.MoveTo(newPosition);
        CollectTreasureAt(newPosition);
        CheckWinCondition();
    }

    private void CollectTreasureAt(Position position)
    {
        var treasure = _treasures.FirstOrDefault(item => item.Position == position);

        if (treasure is null)
        {
            return;
        }

        _treasures.Remove(treasure);
        CollectedTreasures++;
        Player.AddScore(treasure.Value);
    }

    private void CheckWinCondition()
    {
        if (Player.Position == ExitPosition && CollectedTreasures >= RequiredTreasuresToWin)
        {
            Status = GameStatus.Won;
        }
    }

    private void CheckEnemyCollision()
    {
        if (_enemies.Any(enemy => enemy.Position == Player.Position))
        {
            Status = GameStatus.Lost;
        }
    }

    private void MoveEnemies()
    {
        foreach (var enemy in _enemies)
        {
            var nextPosition = GetBestEnemyMove(enemy);

            if (nextPosition is not null)
            {
                enemy.MoveTo(nextPosition.Value);
            }
        }
    }

    private Position? GetBestEnemyMove(Enemy enemy)
    {
        var candidates = new[]
            {
                Direction.Up,
                Direction.Down,
                Direction.Left,
                Direction.Right
            }
            .Select(direction => enemy.Position.Move(direction))
            .Where(CanWalkTo)
            .OrderBy(position => GetManhattanDistance(position, Player.Position))
            .ToList();

        return candidates.Count == 0 ? null : candidates[0];
    }

    private bool CanWalkTo(Position position)
    {
        return Board.Contains(position) && Board[position] != Tile.Wall;
    }

    private static int GetManhattanDistance(Position first, Position second)
    {
        return Math.Abs(first.X - second.X) + Math.Abs(first.Y - second.Y);
    }
}