using Silk.NET.SDL;

namespace TheAdventure;

public sealed class Pacman : CircleCharacter, IGameEntity
{
    public Pacman(int x, int y, int radius = DefaultRadius)
        : base(x, y, radius)
    {
    }

    public void Update(GameUpdateContext context)
    {
        if (context.State != GameState.Playing)
        {
            return;
        }

        var deltaSeconds = context.Elapsed.TotalSeconds;
        var step = MovementDelta(MoveSpeedPixelsPerSecond, deltaSeconds);

        var deltaX = 0;
        var deltaY = 0;

        if (context.KeyboardState[(byte)KeyCode.Up] > 0)
        {
            deltaY -= step;
        }

        if (context.KeyboardState[(byte)KeyCode.Down] > 0)
        {
            deltaY += step;
        }

        if (context.KeyboardState[(byte)KeyCode.Left] > 0)
        {
            deltaX -= step;
        }

        if (context.KeyboardState[(byte)KeyCode.Right] > 0)
        {
            deltaX += step;
        }

        if (deltaX == 0 && deltaY == 0)
        {
            return;
        }

        TryMove(context.Maze, deltaX, deltaY);
        context.Maze.TryEatCoin(X, Y);
    }
}
