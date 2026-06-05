using Silk.NET.SDL;

namespace TheAdventure;

public sealed class Maze
{
    public const int TileSize = 32;

    private readonly TileType[,] _tiles;

    public int Width { get; }
    public int Height { get; }
    public int TotalCoins { get; }
    public (int X, int Y) PacmanStart { get; private set; }
    public IReadOnlyList<(int X, int Y)> EnemySpawns { get; }

    private Maze(TileType[,] tiles, (int X, int Y) pacmanStart, List<(int X, int Y)> enemySpawns)
    {
        _tiles = tiles;
        Width = tiles.GetLength(0);
        Height = tiles.GetLength(1);
        PacmanStart = pacmanStart;
        EnemySpawns = enemySpawns;
        TotalCoins = CountCoins();
    }

    public static Maze LoadFromFile(string path)
    {
        string[] lines;
        try
        {
            lines = File.ReadAllLines(path);
        }
        catch (Exception ex) when (ex is FileNotFoundException or DirectoryNotFoundException)
        {
            throw new MazeLoadException($"Maze file not found: {path}", ex);
        }

        if (lines.Length == 0)
        {
            throw new MazeLoadException("Maze file is empty.");
        }

        var width = lines.Max(line => line.Length);
        if (width == 0)
        {
            throw new MazeLoadException("Maze file has no columns.");
        }

        var tiles = new TileType[width, lines.Length];
        var enemySpawns = new List<(int X, int Y)>();
        (int X, int Y)? pacmanStart = null;

        for (var y = 0; y < lines.Length; y++)
        {
            var line = lines[y];
            for (var x = 0; x < width; x++)
            {
                var symbol = x < line.Length ? line[x] : ' ';
                tiles[x, y] = symbol switch
                {
                    '#' => TileType.Wall,
                    '.' => TileType.Coin,
                    'P' => TileType.Empty,
                    'G' => TileType.Empty,
                    ' ' => TileType.Empty,
                    _ => throw new MazeLoadException($"Unknown maze symbol '{symbol}' at ({x}, {y})."),
                };

                if (symbol == 'P')
                {
                    if (pacmanStart.HasValue)
                    {
                        throw new MazeLoadException("Maze defines more than one Pac-Man spawn ('P').");
                    }

                    pacmanStart = (x, y);
                }
                else if (symbol == 'G')
                {
                    enemySpawns.Add((x, y));
                }
            }
        }

        if (!pacmanStart.HasValue)
        {
            throw new MazeLoadException("Maze must contain exactly one Pac-Man spawn ('P').");
        }

        return new Maze(tiles, pacmanStart.Value, enemySpawns);
    }

    public int RemainingCoins => CountCoins();

    public int EatenCoins => TotalCoins - RemainingCoins;

    private int CountCoins() =>
        Enumerable.Range(0, Width)
            .SelectMany(x => Enumerable.Range(0, Height).Select(y => _tiles[x, y]))
            .Count(tile => tile == TileType.Coin);

    public bool IsWall(int tileX, int tileY) =>
        !IsInside(tileX, tileY) || _tiles[tileX, tileY] == TileType.Wall;

    public bool CircleHitsWall(int centerX, int centerY, int radius)
    {
        var minTileX = (centerX - radius) / TileSize;
        var maxTileX = (centerX + radius) / TileSize;
        var minTileY = (centerY - radius) / TileSize;
        var maxTileY = (centerY + radius) / TileSize;

        for (var tileY = minTileY; tileY <= maxTileY; tileY++)
        {
            for (var tileX = minTileX; tileX <= maxTileX; tileX++)
            {
                if (!IsWall(tileX, tileY))
                {
                    continue;
                }

                if (CircleIntersectsTile(centerX, centerY, radius, tileX, tileY))
                {
                    return true;
                }
            }
        }

        return false;
    }

    public void TryEatCoin(int centerX, int centerY)
    {
        var tileX = centerX / TileSize;
        var tileY = centerY / TileSize;

        if (!IsInside(tileX, tileY) || _tiles[tileX, tileY] != TileType.Coin)
        {
            return;
        }

        _tiles[tileX, tileY] = TileType.Empty;
    }

    public (int X, int Y) TileCenter(int tileX, int tileY) =>
        (tileX * TileSize + TileSize / 2, tileY * TileSize + TileSize / 2);

    public unsafe void Draw(Sdl sdl, Renderer* renderer)
    {
        for (var tileY = 0; tileY < Height; tileY++)
        {
            for (var tileX = 0; tileX < Width; tileX++)
            {
                var tile = _tiles[tileX, tileY];
                var pixelX = tileX * TileSize;
                var pixelY = tileY * TileSize;

                switch (tile)
                {
                    case TileType.Wall:
                        sdl.SetRenderDrawColor(renderer, 33, 33, 222, 255);
                        for (var py = pixelY; py < pixelY + TileSize; py++)
                        {
                            for (var px = pixelX; px < pixelX + TileSize; px++)
                            {
                                sdl.RenderDrawPoint(renderer, px, py);
                            }
                        }

                        break;

                    case TileType.Coin:
                        sdl.SetRenderDrawColor(renderer, 255, 200, 50, 255);
                        var coinRadius = 4;
                        var (centerX, centerY) = TileCenter(tileX, tileY);
                        DrawFilledCircle(sdl, renderer, centerX, centerY, coinRadius);
                        break;
                }
            }
        }
    }

    private static unsafe void DrawFilledCircle(Sdl sdl, Renderer* renderer, int centerX, int centerY, int radius)
    {
        var radiusSquared = radius * radius;
        for (var dy = -radius; dy <= radius; dy++)
        {
            for (var dx = -radius; dx <= radius; dx++)
            {
                if (dx * dx + dy * dy <= radiusSquared)
                {
                    sdl.RenderDrawPoint(renderer, centerX + dx, centerY + dy);
                }
            }
        }
    }

    private static bool CircleIntersectsTile(int centerX, int centerY, int radius, int tileX, int tileY)
    {
        var tileLeft = tileX * TileSize;
        var tileTop = tileY * TileSize;
        var tileRight = tileLeft + TileSize - 1;
        var tileBottom = tileTop + TileSize - 1;

        var closestX = Math.Clamp(centerX, tileLeft, tileRight);
        var closestY = Math.Clamp(centerY, tileTop, tileBottom);
        var deltaX = centerX - closestX;
        var deltaY = centerY - closestY;

        return deltaX * deltaX + deltaY * deltaY <= radius * radius;
    }

    private bool IsInside(int tileX, int tileY) =>
        tileX >= 0 && tileX < Width && tileY >= 0 && tileY < Height;
}
