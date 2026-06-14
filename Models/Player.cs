using HarvestRush.Interfaces;
using HarvestRush.Rendering;

namespace HarvestRush.Models;

public sealed class Player : IRenderable
{
    private const float Speed = 420f;
    private const double FrameSeconds = 0.15;

    private static readonly Rgba Body = new(80, 140, 255);
    private static readonly Rgba Outline = new(20, 40, 90);

    // Walk cycle: show frames 1, 2, 3, 2 while moving. Frame 2 is the standing pose.
    private static readonly int[] WalkFrames = { 1, 2, 3, 2 };

    private readonly int _minX;
    private readonly int _minY;
    private readonly int _maxX;
    private readonly int _maxY;

    // Facing matches the sprite file prefixes: fata = down, spate = up, stanga = left, dreapta = right.
    private string _facing = "fata";
    private double _animTime;
    private bool _moving;

    public Player(int minX, int minY, int maxX, int maxY)
    {
        _minX = minX;
        _minY = minY;
        _maxX = maxX;
        _maxY = maxY;
        CenterIn();
    }

    public int Size { get; } = 64;

    public float X { get; private set; }

    public float Y { get; private set; }

    public float CenterX => X + Size / 2f;

    public float CenterY => Y + Size / 2f;

    public void CenterIn()
    {
        X = (_minX + _maxX - Size) / 2f;
        Y = (_minY + _maxY - Size) / 2f;
    }

    public void Move(TimeSpan elapsed, ReadOnlySpan<byte> keyboard)
    {
        float dx = 0f;
        float dy = 0f;

        if (keyboard[(int)KeyCode.W] != 0)
        {
            dy -= 1f;
        }

        if (keyboard[(int)KeyCode.S] != 0)
        {
            dy += 1f;
        }

        if (keyboard[(int)KeyCode.A] != 0)
        {
            dx -= 1f;
        }

        if (keyboard[(int)KeyCode.D] != 0)
        {
            dx += 1f;
        }

        // Choose which way the player faces (horizontal wins when moving diagonally).
        if (dx < 0f)
        {
            _facing = "stanga";
        }
        else if (dx > 0f)
        {
            _facing = "dreapta";
        }
        else if (dy < 0f)
        {
            _facing = "spate";
        }
        else if (dy > 0f)
        {
            _facing = "fata";
        }

        _moving = dx != 0f || dy != 0f;
        if (_moving)
        {
            _animTime += elapsed.TotalSeconds;
        }
        else
        {
            _animTime = 0;
        }

        if (dx != 0f && dy != 0f)
        {
            // Normalise so diagonal movement is not faster.
            const float inv = 0.70710677f;
            dx *= inv;
            dy *= inv;
        }

        float distance = Speed * (float)elapsed.TotalSeconds;
        X = Math.Clamp(X + dx * distance, _minX, _maxX - Size);
        Y = Math.Clamp(Y + dy * distance, _minY, _maxY - Size);
    }

    public void Render(IRenderer renderer)
    {
        string sprite = CurrentSprite();
        if (!renderer.TryDrawSprite(sprite, (int)X, (int)Y, Size, Size))
        {
            renderer.FillRect((int)X, (int)Y, Size, Size, Body);
            renderer.DrawRect((int)X, (int)Y, Size, Size, Outline, 2);
        }
    }

    private string CurrentSprite()
    {
        int frame = 2;
        if (_moving)
        {
            int step = (int)(_animTime / FrameSeconds) % WalkFrames.Length;
            frame = WalkFrames[step];
        }

        return _facing + frame;
    }
}
