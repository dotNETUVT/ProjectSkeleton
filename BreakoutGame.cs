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
    private const float BallSpeed = 390f;

    private const int BrickRows = 5;
    private const int BrickColumns = 8;
    private const float BrickGap = 8f;
    private const float BrickTop = 80f;
    private const float BrickSideMargin = 48f;
    private const float BrickHeight = 30f;

    private readonly Brick[] _bricks = new Brick[BrickRows * BrickColumns];

    private RectF _paddle;
    private RectF _ball;
    private Vector2 _ballVelocity;
    private BreakoutState _state;
    private int _lives;
    private int _score;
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
                if (_state == BreakoutState.Ready)
                {
                    ParkBallOnPaddle();
                }

                break;

            case (uint)EventType.Keydown:
                var key = (KeyCode)ev.Key.Keysym.Scancode;
                if (key is KeyCode.Left or KeyCode.Right or KeyCode.A or KeyCode.D)
                {
                    _mouseControlEnabled = false;
                }

                if (key is KeyCode.Space or KeyCode.Return)
                {
                    LaunchOrRestart();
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
            }
        }

        if (_state == BreakoutState.Ready)
        {
            ParkBallOnPaddle();
            return;
        }

        if (_state != BreakoutState.Playing)
        {
            return;
        }

        _ball.X += _ballVelocity.X * deltaSeconds;
        _ball.Y += _ballVelocity.Y * deltaSeconds;

        HandleWallCollisions();
        HandlePaddleCollision();
        HandleBrickCollisions();

        if (_ball.Y > Height)
        {
            LoseLife();
        }
    }

    public unsafe void Render(Sdl sdl, Renderer* renderer)
    {
        SetColorForBackground(sdl, renderer);
        sdl.RenderClear(renderer);

        DrawBricks(sdl, renderer);

        sdl.SetRenderDrawColor(renderer, 220, 235, 255, 255);
        FillRect(sdl, renderer, _paddle);

        sdl.SetRenderDrawColor(renderer, 255, 245, 120, 255);
        FillRect(sdl, renderer, _ball);

        DrawLives(sdl, renderer);
        DrawScoreMeter(sdl, renderer);

        sdl.RenderPresent(renderer);
    }

    private void ResetGame()
    {
        _score = 0;
        _lives = 3;
        _state = BreakoutState.Ready;
        _mouseControlEnabled = false;

        ResetPaddleAndBall();
        CreateBricks();
    }

    private void ResetPaddleAndBall()
    {
        _paddle = new RectF((Width - PaddleWidth) / 2f, PaddleY, PaddleWidth, PaddleHeight);
        ParkBallOnPaddle();
        _ballVelocity = new Vector2(0f, 0f);
    }

    // AI-generated
    private void CreateBricks()
    {
        var brickWidth = (Width - 2f * BrickSideMargin - (BrickColumns - 1) * BrickGap) / BrickColumns;

        for (var row = 0; row < BrickRows; row++)
        {
            for (var column = 0; column < BrickColumns; column++)
            {
                var index = row * BrickColumns + column;
                _bricks[index] = new Brick(
                    new RectF(
                        BrickSideMargin + column * (brickWidth + BrickGap),
                        BrickTop + row * (BrickHeight + BrickGap),
                        brickWidth,
                        BrickHeight),
                    true,
                    (byte)(230 - row * 25),
                    (byte)(80 + row * 28),
                    (byte)(95 + column * 12));
            }
        }
    }
    // end AI-generated

    private void LaunchOrRestart()
    {
        if (_state is BreakoutState.Won or BreakoutState.GameOver)
        {
            ResetGame();
            return;
        }

        if (_state == BreakoutState.Ready)
        {
            _state = BreakoutState.Playing;
            _ballVelocity = new Vector2(BallSpeed * 0.35f, -BallSpeed);
        }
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

    // AI-generated
    private void HandleWallCollisions()
    {
        if (_ball.X <= 0f)
        {
            _ball.X = 0f;
            _ballVelocity.X = Math.Abs(_ballVelocity.X);
        }
        else if (_ball.Right >= Width)
        {
            _ball.X = Width - _ball.W;
            _ballVelocity.X = -Math.Abs(_ballVelocity.X);
        }

        if (_ball.Y <= 0f)
        {
            _ball.Y = 0f;
            _ballVelocity.Y = Math.Abs(_ballVelocity.Y);
        }
    }

    private void HandlePaddleCollision()
    {
        if (_ballVelocity.Y <= 0f || !_ball.Intersects(_paddle))
        {
            return;
        }

        _ball.Y = _paddle.Y - _ball.H;

        var hitPosition = (_ball.CenterX - _paddle.CenterX) / (_paddle.W / 2f);
        hitPosition = Math.Clamp(hitPosition, -1f, 1f);

        _ballVelocity.X = hitPosition * BallSpeed * 0.9f;
        _ballVelocity.Y = -BallSpeed;
    }

    private void HandleBrickCollisions()
    {
        for (var i = 0; i < _bricks.Length; i++)
        {
            var brick = _bricks[i];
            if (!brick.Active || !_ball.Intersects(brick.Bounds))
            {
                continue;
            }

            brick.Active = false;
            _bricks[i] = brick;
            _score += 10;

            BounceBallFrom(brick.Bounds);

            if (AllBricksCleared())
            {
                _state = BreakoutState.Won;
            }

            return;
        }
    }

    private void BounceBallFrom(RectF brick)
    {
        var overlapLeft = _ball.Right - brick.X;
        var overlapRight = brick.Right - _ball.X;
        var overlapTop = _ball.Bottom - brick.Y;
        var overlapBottom = brick.Bottom - _ball.Y;

        var minHorizontal = Math.Min(overlapLeft, overlapRight);
        var minVertical = Math.Min(overlapTop, overlapBottom);

        if (minHorizontal < minVertical)
        {
            _ballVelocity.X = overlapLeft < overlapRight ? -Math.Abs(_ballVelocity.X) : Math.Abs(_ballVelocity.X);
        }
        else
        {
            _ballVelocity.Y = overlapTop < overlapBottom ? -Math.Abs(_ballVelocity.Y) : Math.Abs(_ballVelocity.Y);
        }
    }
    // end AI-generated

    private bool AllBricksCleared()
    {
        foreach (var brick in _bricks)
        {
            if (brick.Active)
            {
                return false;
            }
        }

        return true;
    }

    private void LoseLife()
    {
        _lives--;
        if (_lives <= 0)
        {
            _state = BreakoutState.GameOver;
            ResetPaddleAndBall();
            return;
        }

        _state = BreakoutState.Ready;
        ResetPaddleAndBall();
    }

    private unsafe void SetColorForBackground(Sdl sdl, Renderer* renderer)
    {
        switch (_state)
        {
            case BreakoutState.Won:
                sdl.SetRenderDrawColor(renderer, 18, 72, 42, 255);
                break;
            case BreakoutState.GameOver:
                sdl.SetRenderDrawColor(renderer, 72, 22, 28, 255);
                break;
            default:
                sdl.SetRenderDrawColor(renderer, 12, 15, 28, 255);
                break;
        }
    }

    private unsafe void DrawBricks(Sdl sdl, Renderer* renderer)
    {
        foreach (var brick in _bricks)
        {
            if (!brick.Active)
            {
                continue;
            }

            sdl.SetRenderDrawColor(renderer, brick.Red, brick.Green, brick.Blue, 255);
            FillRect(sdl, renderer, brick.Bounds);
        }
    }

    private unsafe void DrawLives(Sdl sdl, Renderer* renderer)
    {
        sdl.SetRenderDrawColor(renderer, 255, 255, 255, 255);
        for (var i = 0; i < _lives; i++)
        {
            FillRect(sdl, renderer, new RectF(20f + i * 24f, Height - 28f, 16f, 16f));
        }
    }

    private unsafe void DrawScoreMeter(Sdl sdl, Renderer* renderer)
    {
        var maxScore = BrickRows * BrickColumns * 10;
        var width = Math.Clamp(_score / (float)maxScore, 0f, 1f) * 180f;

        sdl.SetRenderDrawColor(renderer, 90, 90, 110, 255);
        FillRect(sdl, renderer, new RectF(Width - 210f, Height - 28f, 180f, 10f));

        sdl.SetRenderDrawColor(renderer, 110, 230, 150, 255);
        FillRect(sdl, renderer, new RectF(Width - 210f, Height - 28f, width, 10f));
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
