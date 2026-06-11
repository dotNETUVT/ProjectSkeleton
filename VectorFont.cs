using System.Collections.Generic;
using Silk.NET.SDL;

namespace TheAdventure;

// AI-generated
public static class VectorFont
{
    private static readonly Dictionary<char, (float, float, float, float)[]> Characters = new()
    {
        { '0', new[] { (0f,0f, 2f,0f), (2f,0f, 2f,4f), (2f,4f, 0f,4f), (0f,4f, 0f,0f) } },
        { '1', new[] { (1f,0f, 1f,4f), (0.5f,1f, 1f,0f) } },
        { '2', new[] { (0f,0f, 2f,0f), (2f,0f, 2f,2f), (2f,2f, 0f,2f), (0f,2f, 0f,4f), (0f,4f, 2f,4f) } },
        { '3', new[] { (0f,0f, 2f,0f), (2f,0f, 2f,4f), (2f,4f, 0f,4f), (0f,2f, 2f,2f) } },
        { '4', new[] { (0f,0f, 0f,2f), (0f,2f, 2f,2f), (2f,0f, 2f,4f) } },
        { '5', new[] { (2f,0f, 0f,0f), (0f,0f, 0f,2f), (0f,2f, 2f,2f), (2f,2f, 2f,4f), (2f,4f, 0f,4f) } },
        { '6', new[] { (2f,0f, 0f,0f), (0f,0f, 0f,4f), (0f,4f, 2f,4f), (2f,4f, 2f,2f), (2f,2f, 0f,2f) } },
        { '7', new[] { (0f,0f, 2f,0f), (2f,0f, 2f,4f) } },
        { '8', new[] { (0f,0f, 2f,0f), (2f,0f, 2f,4f), (2f,4f, 0f,4f), (0f,4f, 0f,0f), (0f,2f, 2f,2f) } },
        { '9', new[] { (0f,2f, 2f,2f), (2f,2f, 2f,4f), (2f,0f, 2f,2f), (0f,0f, 2f,0f), (0f,0f, 0f,2f), (0f,4f, 2f,4f) } },
        { 'A', new[] { (0f,4f, 0f,0f), (0f,0f, 2f,0f), (2f,0f, 2f,4f), (0f,2f, 2f,2f) } },
        { 'B', new[] { (0f,0f, 0f,4f), (0f,0f, 1.5f,0f), (1.5f,0f, 2f,1f), (2f,1f, 1.5f,2f), (1.5f,2f, 0f,2f), (1.5f,2f, 2f,3f), (2f,3f, 1.5f,4f), (1.5f,4f, 0f,4f) } },
        { 'C', new[] { (2f,0f, 0f,0f), (0f,0f, 0f,4f), (0f,4f, 2f,4f) } },
        { 'D', new[] { (0f,0f, 0f,4f), (0f,0f, 1.5f,0.5f), (1.5f,0.5f, 1.5f,3.5f), (1.5f,3.5f, 0f,4f) } },
        { 'E', new[] { (2f,0f, 0f,0f), (0f,0f, 0f,4f), (0f,4f, 2f,4f), (0f,2f, 1.5f,2f) } },
        { 'F', new[] { (2f,0f, 0f,0f), (0f,0f, 0f,4f), (0f,2f, 1.5f,2f) } },
        { 'G', new[] { (2f,0f, 0f,0f), (0f,0f, 0f,4f), (0f,4f, 2f,4f), (2f,4f, 2f,2f), (2f,2f, 1f,2f) } },
        { 'H', new[] { (0f,0f, 0f,4f), (2f,0f, 2f,4f), (0f,2f, 2f,2f) } },
        { 'I', new[] { (0f,0f, 2f,0f), (1f,0f, 1f,4f), (0f,4f, 2f,4f) } },
        { 'J', new[] { (1f,0f, 2f,0f), (2f,0f, 2f,3f), (2f,3f, 1f,4f), (1f,4f, 0f,3f) } },
        { 'K', new[] { (0f,0f, 0f,4f), (0f,2f, 2f,0f), (0f,2f, 2f,4f) } },
        { 'L', new[] { (0f,0f, 0f,4f), (0f,4f, 2f,4f) } },
        { 'M', new[] { (0f,4f, 0f,0f), (0f,0f, 1f,2f), (1f,2f, 2f,0f), (2f,0f, 2f,4f) } },
        { 'N', new[] { (0f,4f, 0f,0f), (0f,0f, 2f,4f), (2f,4f, 2f,0f) } },
        { 'O', new[] { (0f,0f, 2f,0f), (2f,0f, 2f,4f), (2f,4f, 0f,4f), (0f,4f, 0f,0f) } },
        { 'P', new[] { (0f,4f, 0f,0f), (0f,0f, 2f,0f), (2f,0f, 2f,2f), (2f,2f, 0f,2f) } },
        { 'Q', new[] { (0f,0f, 2f,0f), (2f,0f, 2f,4f), (2f,4f, 0f,4f), (0f,4f, 0f,0f), (1f,3f, 2f,4f) } },
        { 'R', new[] { (0f,4f, 0f,0f), (0f,0f, 2f,0f), (2f,0f, 2f,2f), (2f,2f, 0f,2f), (1f,2f, 2f,4f) } },
        { 'S', new[] { (2f,0f, 0f,0f), (0f,0f, 0f,2f), (0f,2f, 2f,2f), (2f,2f, 2f,4f), (2f,4f, 0f,4f) } },
        { 'T', new[] { (0f,0f, 2f,0f), (1f,0f, 1f,4f) } },
        { 'U', new[] { (0f,0f, 0f,4f), (0f,4f, 2f,4f), (2f,4f, 2f,0f) } },
        { 'V', new[] { (0f,0f, 1f,4f), (1f,4f, 2f,0f) } },
        { 'W', new[] { (0f,0f, 0f,4f), (0f,4f, 1f,2.5f), (1f,2.5f, 2f,4f), (2f,4f, 2f,0f) } },
        { 'X', new[] { (0f,0f, 2f,4f), (0f,4f, 2f,0f) } },
        { 'Y', new[] { (0f,0f, 1f,2f), (2f,0f, 1f,2f), (1f,2f, 1f,4f) } },
        { 'Z', new[] { (0f,0f, 2f,0f), (2f,0f, 0f,4f), (0f,4f, 2f,4f) } },
        { ' ', new (float, float, float, float)[0] },
        { '-', new[] { (0f,2f, 2f,2f) } },
        { ':', new[] { (1f,1f, 1.1f,1.1f), (1f,3f, 1.1f,3.1f) } },
        { '/', new[] { (0f,4f, 2f,0f) } },
        { '.', new[] { (1f,4f, 1.1f,4.1f) } },
        { '!', new[] { (1f,0f, 1f,2.5f), (1f,3.5f, 1f,4f) } },
        { '?', new[] { (0f,1f, 0f,0f), (0f,0f, 2f,0f), (2f,0f, 2f,2f), (2f,2f, 1f,2f), (1f,3f, 1f,3.1f), (1f,4f, 1f,4.1f) } }
    };

    public static unsafe void DrawString(Sdl sdl, Renderer* renderer, string text, int x, int y, int scale, byte r, byte g, byte b, byte a = 255)
    {
        sdl.SetRenderDrawColor(renderer, r, g, b, a);
        int currentX = x;

        foreach (char c in text.ToUpperInvariant())
        {
            if (Characters.TryGetValue(c, out var segments))
            {
                foreach (var (x1, y1, x2, y2) in segments)
                {
                    int px1 = currentX + (int)(x1 * scale);
                    int py1 = y + (int)(y1 * scale);
                    int px2 = currentX + (int)(x2 * scale);
                    int py2 = y + (int)(y2 * scale);

                    sdl.RenderDrawLine(renderer, px1, py1, px2, py2);
                }
            }
            currentX += 4 * scale; // spacing
        }
    }
}
// end AI-generated