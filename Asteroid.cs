using Silk.NET.SDL;

namespace TheAdventure;

public class Asteroid : IGameObject
{
    public int X { get; set; }
    public int Y { get; set; }
    private int _speed;
    private int _size;
    private int _moveType;
    private int _dirX;
    private int _dirY;
    private double _angle = 0;
    public bool IsAlive { get; set; } = true;

    public Asteroid(int x, int y, int size, int moveType, int speed)
    {
        X = x;
        Y = y;
        _speed = speed;
        _size = size;
        _moveType = moveType;
        _dirX = Random.Shared.Next(-3, 3);
        _dirY = Random.Shared.Next(-3, 3);
        if (_dirX == 0) _dirX = 1;
        if (_dirY == 0) _dirY = 1;
    }

    public void UpdateTowards(int targetX, int targetY)
    {
        // pattern matching pe _moveType
        switch (_moveType)
        {
            case 9:
                int dx = targetX - X;
                int dy = targetY - Y;
                double distance = Math.Sqrt(dx * dx + dy * dy);
                if (distance > 0)
                {
                    X += (int)(dx / distance * _speed);
                    Y += (int)(dy / distance * _speed);
                }
                break;
            case >= 7:
                X += _dirX * _speed;
                Y += (int)(Math.Sin(_angle) * 3);
                _angle += 0.1;
                break;
            default:
                X += _dirX;
                Y += _dirY;
                break;
        }

        if (X < -50 || X > 850 || Y < -50 || Y > 850)
            IsAlive = false;
    }

    public bool CollidesWith(Player player)
    {
        return X < player.X + 30 &&
               X + _size > player.X &&
               Y < player.Y + 30 &&
               Y + _size > player.Y;
    }

    // AI-generated
    public unsafe void Render(Sdl sdl, Renderer* renderer)
    {
        sdl.SetRenderDrawColor(renderer, 150, 120, 90, 255);
        for (int i = 0; i < _size; i++)
            sdl.RenderDrawLine(renderer, X, Y + i, X + _size, Y + i);

        sdl.SetRenderDrawColor(renderer, 100, 80, 60, 255);
        for (int i = 0; i < _size / 2; i++)
            sdl.RenderDrawLine(renderer, X + 4, Y + 4 + i, X + _size - 4, Y + 4 + i);
    }
    // end AI-generated

}