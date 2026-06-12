namespace TheAdventure;

public sealed class GameMap
{
    private readonly TileType[,] _tiles;

    private GameMap(TileType[,] tiles)
    {
        _tiles = tiles;
    }

    public int Width => _tiles.GetLength(0);
    public int Height => _tiles.GetLength(1);

    public GridPosition PlayerStart { get; private init; }
    public GridPosition ExitPosition { get; private init; }
    public IReadOnlyList<GridPosition> CoinPositions { get; private init; } = [];
    public IReadOnlyList<GridPosition> EnemyPositions { get; private init; } = [];
    public GridPosition KeyPosition { get; private init; }

    public static GameMap CreateDefault()
    {
        string[] rows =
        [
            "####################",
            "#P.....#.....C.....#",
            "#.###..#.#####.###.#",
            "#...#..#.....#...#.#",
            "###.#..###.#.###.#.#",
            "#...#......#.....#.#",
            "#.#####.#######..#.#",
            "#.....#....C.#...#.#",
            "#.###.####.#.#.###.#",
            "#C#...E....#...#...#",
            "#.#.##########.#.#X#",
            "#.#......^.....#.#.#",
            "#.######.#######.#.#",
            "#....K....E.......C#",
            "####################",
        ];

        return FromRows(rows);
    }

    public TileType GetTile(GridPosition position)
    {
        if (position.X < 0 || position.X >= Width || position.Y < 0 || position.Y >= Height)
        {
            return TileType.Wall;
        }

        return _tiles[position.X, position.Y];
    }

    public bool IsWalkable(GridPosition position)
    {
        return GetTile(position) is TileType.Floor or TileType.Trap;
    }

    private static GameMap FromRows(IReadOnlyList<string> rows)
    {
        if (rows.Count == 0)
        {
            throw new InvalidLevelException("Level must contain at least one row.");
        }

        var width = rows[0].Length;
        if (rows.Any(row => row.Length != width))
        {
            throw new InvalidLevelException("All level rows must have the same width.");
        }

        var tiles = new TileType[width, rows.Count];
        var coinPositions = new List<GridPosition>();
        var enemyPositions = new List<GridPosition>();
        GridPosition? playerStart = null;
        GridPosition? exitPosition = null;
        GridPosition? keyPosition = null;

        for (var y = 0; y < rows.Count; ++y)
        {
            for (var x = 0; x < width; ++x)
            {
                var position = new GridPosition(x, y);
                tiles[x, y] = rows[y][x] switch
                {
                    '#' => TileType.Wall,
                    '^' => TileType.Trap,
                    _ => TileType.Floor,
                };

                switch (rows[y][x])
                {
                    case 'P':
                        playerStart = position;
                        break;
                    case 'X':
                        exitPosition = position;
                        break;
                    case 'K':
                        keyPosition = position;
                        break;
                    case 'C':
                        coinPositions.Add(position);
                        break;
                    case 'E':
                        enemyPositions.Add(position);
                        break;
                }
            }
        }

        return new GameMap(tiles)
        {
            PlayerStart = playerStart ?? throw new InvalidLevelException("Level is missing player start."),
            ExitPosition = exitPosition ?? throw new InvalidLevelException("Level is missing exit."),
            KeyPosition = keyPosition ?? throw new InvalidLevelException("Level is missing key."),
            CoinPositions = coinPositions,
            EnemyPositions = enemyPositions,
        };
    }
}

