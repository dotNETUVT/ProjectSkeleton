using TheAdventure.Exceptions;

namespace TheAdventure.Map;

// represents one level: the tiles, plus where the player/key/exit/monsters start
public class DungeonMap
{
    // the 4 directions a player/monster can move in (up, down, left, right)
    private static readonly (int rowOffset, int colOffset)[] directions =
    {
        (-1, 0),
        (1, 0),
        (0, -1),
        (0, 1),
    };

    public Grid<TileType> Tiles { get; }
    public int Rows => Tiles.Rows;
    public int Cols => Tiles.Cols;

    public (int Row, int Col) PlayerSpawn { get; }
    public (int Row, int Col) KeyPosition { get; }
    public (int Row, int Col) ExitPosition { get; }
    public List<(int Row, int Col)> MonsterSpawns { get; }

    private DungeonMap(Grid<TileType> tiles, (int Row, int Col) playerSpawn, (int Row, int Col) keyPosition,
        (int Row, int Col) exitPosition, List<(int Row, int Col)> monsterSpawns)
    {
        Tiles = tiles;
        PlayerSpawn = playerSpawn;
        KeyPosition = keyPosition;
        ExitPosition = exitPosition;
        MonsterSpawns = monsterSpawns;
    }


    public static DungeonMap FromLayout(string source, string[] lines)
    {
        if (lines.Length == 0)
        {
            throw new LevelLoadException(source, "level layout is empty");
        }

        int rows = lines.Length;


        int cols = 0;
        foreach (var line in lines)
        {
            if (line.Length > cols)
            {
                cols = line.Length;
            }
        }

        var tiles = new Grid<TileType>(rows, cols, TileType.Wall);

        // -1,-1 means "not found yet"
        (int Row, int Col) playerSpawn = (-1, -1);
        (int Row, int Col) keyPosition = (-1, -1);
        (int Row, int Col) exitPosition = (-1, -1);
        var monsterSpawns = new List<(int Row, int Col)>();

        for (int row = 0; row < rows; row++)
        {
            string line = lines[row];
            for (int col = 0; col < line.Length; col++)
            {
                char symbol = line[col];
                tiles[row, col] = SymbolToTile(symbol);

                switch (symbol)
                {
                    case 'P':
                        playerSpawn = (row, col);
                        break;
                    case 'K':
                        keyPosition = (row, col);
                        break;
                    case 'E':
                        exitPosition = (row, col);
                        break;
                    case 'M':
                        monsterSpawns.Add((row, col));
                        break;
                }
            }
        }


        if (playerSpawn == (-1, -1))
        {
            throw new LevelLoadException(source, "no player start ('P') found in the level");
        }
        if (keyPosition == (-1, -1))
        {
            throw new LevelLoadException(source, "no key ('K') found in the level");
        }
        if (exitPosition == (-1, -1))
        {
            throw new LevelLoadException(source, "no exit ('E') found in the level");
        }

        return new DungeonMap(tiles, playerSpawn, keyPosition, exitPosition, monsterSpawns);
    }

    public bool IsWalkable(int row, int col)
    {
        if (!Tiles.InBounds(row, col))
        {
            return false;
        }

        return Tiles[row, col] != TileType.Wall;
    }

    public IEnumerable<(int Row, int Col)> WalkableNeighbours(int row, int col)
    {
        foreach (var dir in directions)
        {
            int nextRow = row + dir.rowOffset;
            int nextCol = col + dir.colOffset;

            if (IsWalkable(nextRow, nextCol))
            {
                yield return (nextRow, nextCol);
            }
        }
    }

    // AI-generated
    public List<(int Row, int Col)> FindPath((int Row, int Col) start, (int Row, int Col) goal)
    {
        if (start == goal)
        {
            return new List<(int Row, int Col)>();
        }

        var queue = new Queue<(int Row, int Col)>();
        var visited = new HashSet<(int Row, int Col)>();
        var previous = new Dictionary<(int Row, int Col), (int Row, int Col)>();

        queue.Enqueue(start);
        visited.Add(start);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();

            if (current == goal)
            {
                return BuildPath(previous, start, goal);
            }

            foreach (var neighbour in WalkableNeighbours(current.Row, current.Col))
            {
                if (visited.Contains(neighbour))
                {
                    continue;
                }

                visited.Add(neighbour);
                previous[neighbour] = current;
                queue.Enqueue(neighbour);
            }
        }


        return new List<(int Row, int Col)>();
    }

    private static List<(int Row, int Col)> BuildPath(Dictionary<(int Row, int Col), (int Row, int Col)> previous,
        (int Row, int Col) start, (int Row, int Col) goal)
    {
        var path = new List<(int Row, int Col)>();
        var current = goal;

        while (current != start)
        {
            path.Add(current);
            current = previous[current];
        }

        path.Reverse();
        return path;
    }
    // end AI-generated

    private static TileType SymbolToTile(char symbol)
    {
        switch (symbol)
        {
            case '#':
                return TileType.Wall;
            case '.':
            case 'P':
            case 'M':
                return TileType.Floor;
            case 'K':
                return TileType.Key;
            case 'E':
                return TileType.Exit;
            default:
                return TileType.Wall;
        }
    }

}
