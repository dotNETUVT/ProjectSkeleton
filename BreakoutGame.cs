namespace TheAdventure;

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
