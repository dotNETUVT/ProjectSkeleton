using Silk.NET.Maths;
using Silk.NET.SDL;

namespace TheAdventure;

public sealed class BreakoutGame
{
    public const int Width = 800;
    public const int Height = 800;

    private const float PaddleWidth = 120f;
    private const float PaddleHeight = 18f;
    private const float PaddleY = Height - 70f;
    private const float PaddleSpeed = 560f;

    private const float BallSize = 14f;

    private RectF _paddle;
    private RectF _ball;
    private BreakoutState _state;
    private bool _mouseControlEnabled;

    public BreakoutGame()
    {
        ResetGame();
    }

    public void HandleEvent(in Event ev)
    {
        switch (ev.Type)
        {
            case (uint)EventType.Mousemotion:
                _mouseControlEnabled = true;
                MovePaddleTo(ev.Motion.X - _paddle.W / 2f);
                ParkBallOnPaddle();
                break;

            case (uint)EventType.Keydown:
                var key = (KeyCode)ev.Key.Keysym.Scancode;
                if (key is KeyCode.Left or KeyCode.Right or KeyCode.A or KeyCode.D)
                {
                    _mouseControlEnabled = false;
                }

                break;
        }
    }

    public void Update(float deltaSeconds, ReadOnlySpan<byte> keyboardState)
    {
        deltaSeconds = Math.Clamp(deltaSeconds, 0f, 1f / 30f);

        if (!_mouseControlEnabled)
        {
            var direction = 0f;
            if (IsDown(keyboardState, KeyCode.Left) || IsDown(keyboardState, KeyCode.A))
            {
                direction -= 1f;
            }

            if (IsDown(keyboardState, KeyCode.Right) || IsDown(keyboardState, KeyCode.D))
            {
                direction += 1f;
            }

            if (direction != 0f)
            {
                MovePaddleTo(_paddle.X + direction * PaddleSpeed * deltaSeconds);
                ParkBallOnPaddle();
            }
        }
    }

    public unsafe void Render(Sdl sdl, Renderer* renderer)
    {
        sdl.SetRenderDrawColor(renderer, 12, 15, 28, 255);
        sdl.RenderClear(renderer);

        sdl.SetRenderDrawColor(renderer, 220, 235, 255, 255);
        FillRect(sdl, renderer, _paddle);

        sdl.SetRenderDrawColor(renderer, 255, 245, 120, 255);
        FillRect(sdl, renderer, _ball);

        sdl.RenderPresent(renderer);
    }

    private void ResetGame()
    {
        _state = BreakoutState.Ready;
        _mouseControlEnabled = false;
        ResetPaddleAndBall();
    }

    private void ResetPaddleAndBall()
    {
        _paddle = new RectF((Width - PaddleWidth) / 2f, PaddleY, PaddleWidth, PaddleHeight);
        ParkBallOnPaddle();
    }

    private void ParkBallOnPaddle()
    {
        _ball = new RectF(
            _paddle.CenterX - BallSize / 2f,
            _paddle.Y - BallSize - 3f,
            BallSize,
            BallSize);
    }

    private void MovePaddleTo(float x)
    {
        _paddle.X = Math.Clamp(x, 0f, Width - _paddle.W);
    }

    private static bool IsDown(ReadOnlySpan<byte> keyboardState, KeyCode key)
    {
        var index = (int)key;
        return index >= 0 && index < keyboardState.Length && keyboardState[index] > 0;
    }

    // AI-generated
    private static unsafe void FillRect(Sdl sdl, Renderer* renderer, RectF rect)
    {
        var sdlRect = new Rectangle<int>(
            (int)MathF.Round(rect.X),
            (int)MathF.Round(rect.Y),
            (int)MathF.Round(rect.W),
            (int)MathF.Round(rect.H));

        sdl.RenderFillRect(renderer, &sdlRect);
    }
    // end AI-generated
}

internal enum BreakoutState
{
    Ready,
    Playing,
    Won,
    GameOver,
}

internal struct Brick(RectF bounds, bool active, byte red, byte green, byte blue)
{
    public RectF Bounds = bounds;
    public bool Active = active;
    public byte Red = red;
    public byte Green = green;
    public byte Blue = blue;
}

internal struct Vector2(float x, float y)
{
    public float X = x;
    public float Y = y;
}

internal struct RectF(float x, float y, float w, float h)
{
    public float X = x;
    public float Y = y;
    public float W = w;
    public float H = h;

    public readonly float Right => X + W;
    public readonly float Bottom => Y + H;
    public readonly float CenterX => X + W / 2f;

    // AI-generated
    public readonly bool Intersects(RectF other)
    {
        return X < other.Right && Right > other.X && Y < other.Bottom && Bottom > other.Y;
    }
    // end AI-generated
}
