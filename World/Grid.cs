// AI-generated
namespace TheAdventure.World;

public sealed class Grid<T>
{
    private readonly T[,] _items;

    public Grid(int width, int height, T defaultValue)
    {
        if (width <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(width), "Width must be positive.");
        }

        if (height <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(height), "Height must be positive.");
        }

        Width = width;
        Height = height;
        _items = new T[width, height];

        Fill(defaultValue);
    }

    public int Width { get; }

    public int Height { get; }

    public T this[Position position]
    {
        get => _items[position.X, position.Y];
        set => _items[position.X, position.Y] = value;
    }

    public bool Contains(Position position)
    {
        return position.X >= 0 &&
               position.X < Width &&
               position.Y >= 0 &&
               position.Y < Height;
    }

    private void Fill(T value)
    {
        for (var y = 0; y < Height; y++)
        {
            for (var x = 0; x < Width; x++)
            {
                _items[x, y] = value;
            }
        }
    }
}
// end AI-generated