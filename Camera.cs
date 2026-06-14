namespace TheAdventure;

public sealed class Camera
{
    private int _x;
    private int _y;
    private int _worldX;
    private int _worldY;
    private int _worldWidth;
    private int _worldHeight;

    public int X => _x;
    public int Y => _y;
    public int Width { get; }
    public int Height { get; }

    public Camera(int width, int height)
    {
        Width = width;
        Height = height;
    }

    public void SetWorldBounds(int x, int y, int width, int height)
    {
        _worldX = x;
        _worldY = y;
        _worldWidth = width;
        _worldHeight = height;

        _x = _worldX;
        _y = _worldY;
    }

    public void LookAt(int x, int y)
    {
        var targetX = x - Width / 2;
        var targetY = y - Height / 2;

        _x = Clamp(targetX, _worldX, _worldX + _worldWidth - Width);
        _y = Clamp(targetY, _worldY, _worldY + _worldHeight - Height);
    }

    public (int X, int Y) ToScreenCoordinates(int worldX, int worldY)
    {
        return (worldX - _x, worldY - _y);
    }

    public (int X, int Y) ToWorldCoordinates(int screenX, int screenY)
    {
        return (screenX + _x, screenY + _y);
    }

    private static int Clamp(int value, int min, int max)
    {
        if (max < min)
        {
            return min;
        }

        if (value < min)
        {
            return min;
        }

        if (value > max)
        {
            return max;
        }

        return value;
    }
}