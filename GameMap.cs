namespace TheAdventure;

public sealed class GameMap
{
    private const char WallCharacter = '#';
    private readonly Tile[,] tiles;

    public GameMap(string[] layout)
    {
        if (layout.Length == 0)
        {
            throw new GameMapException("The map cannot be empty.");
        }

        var width = layout[0].Length;

        if (layout.Any(row => row.Length != width))
        {
            throw new GameMapException("All map rows must have the same width.");
        }

        tiles = new Tile[layout.Length, width];

        for (var y = 0; y < layout.Length; y++)
        {
            for (var x = 0; x < width; x++)
            {
                tiles[y, x] = layout[y][x] == WallCharacter ? Tile.Wall : Tile.Floor;
            }
        }
    }

    public int Width => tiles.GetLength(1);

    public int Height => tiles.GetLength(0);

    public bool IsInside(Position position)
    {
        return position.X >= 0 &&
               position.Y >= 0 &&
               position.X < Width &&
               position.Y < Height;
    }

    public bool IsWalkable(Position position)
    {
        return IsInside(position) && GetTile(position) == Tile.Floor;
    }

    public Tile GetTile(Position position)
    {
        if (!IsInside(position))
        {
            throw new GameMapException("Position is outside the map.");
        }

        return tiles[position.Y, position.X];
    }

    public static GameMap CreateDefault()
    {
        return new GameMap(
        [
            "################",
            "#..............#",
            "#..####........#",
            "#.......###....#",
            "#...#..........#",
            "#...#....####..#",
            "#..............#",
            "################"
        ]);
    }
}