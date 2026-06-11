using Silk.NET.SDL;

namespace TheAdventure;

public class CircleCharacter
{
    public const int DefaultRadius = 14;
    protected const double MoveSpeedPixelsPerSecond = 100;
    private const int SweepStepPixels = 1;

    public int X { get; protected set; }
    public int Y { get; protected set; }
    public int Radius { get; }
    public virtual int CollisionRadius => Radius;

    protected CircleCharacter(int x, int y, int radius = DefaultRadius)
    {
        X = x;
        Y = y;
        Radius = radius;
    }

    protected bool TryMove(Maze maze, int deltaX, int deltaY)
    {
        var startX = X;
        var startY = Y;
        SweepAxis(maze, deltaX, 0);
        SweepAxis(maze, 0, deltaY);
        return X != startX || Y != startY;
    }

    // AI-generated
    private void SweepAxis(Maze maze, int deltaX, int deltaY)
    {
        if (deltaX == 0 && deltaY == 0)
        {
            return;
        }

        var signX = Math.Sign(deltaX);
        var signY = Math.Sign(deltaY);
        var remainingX = Math.Abs(deltaX);
        var remainingY = Math.Abs(deltaY);

        while (remainingX > 0 || remainingY > 0)
        {
            var stepX = remainingX > 0 ? Math.Min(SweepStepPixels, remainingX) : 0;
            var stepY = remainingY > 0 ? Math.Min(SweepStepPixels, remainingY) : 0;

            if (stepX > 0 && maze.CircleHitsWall(X + signX * stepX, Y, CollisionRadius))
            {
                break;
            }

            if (stepY > 0 && maze.CircleHitsWall(X, Y + signY * stepY, CollisionRadius))
            {
                break;
            }

            if (stepX > 0)
            {
                X += signX * stepX;
                remainingX -= stepX;
            }

            if (stepY > 0)
            {
                Y += signY * stepY;
                remainingY -= stepY;
            }
        }
    }
    // end AI-generated

    protected static int MovementDelta(double speed, double deltaSeconds) =>
        Math.Max(1, (int)(speed * deltaSeconds));

    public void ResetPosition(int x, int y)
    {
        X = x;
        Y = y;
    }

    public virtual unsafe void Draw(Sdl sdl, Renderer* renderer, SpriteSheet? sprites) =>
        DrawCircle(sdl, renderer, DrawColorR, DrawColorG, DrawColorB);

    protected virtual byte DrawColorR => 255;
    protected virtual byte DrawColorG => 255;
    protected virtual byte DrawColorB => 0;

    protected unsafe void DrawCircle(Sdl sdl, Renderer* renderer, byte red, byte green, byte blue)
    {
        sdl.SetRenderDrawColor(renderer, red, green, blue, 255);

        var radiusSquared = Radius * Radius;
        for (var dy = -Radius; dy <= Radius; dy++)
        {
            for (var dx = -Radius; dx <= Radius; dx++)
            {
                if (dx * dx + dy * dy <= radiusSquared)
                {
                    sdl.RenderDrawPoint(renderer, X + dx, Y + dy);
                }
            }
        }
    }
}
