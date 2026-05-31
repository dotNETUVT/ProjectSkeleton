using Silk.NET.SDL;

namespace Snake.Rendering;

public static class MatrixColors
{
    // https://colorhunt.co/palette/1e104e452e5aff653fffc85c
    public static readonly Color background = new() { A = 255, R = 30, G = 16, B = 78 };
    public static readonly Color cell = new() { A = 255, R = 69, G = 46, B = 90 };
    public static readonly Color food = new() { A = 255, R = 255, G = 200, B = 92 };
    public static readonly Color snake = new() { A = 255, R = 255, G = 101, B = 64 };
}
