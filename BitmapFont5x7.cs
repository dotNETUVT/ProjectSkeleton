using Silk.NET.SDL;

namespace TheAdventure;

public static class BitmapFont5x7
{
    private static readonly Dictionary<char, byte[]> Glyphs = new()
    {
        [' '] = [0, 0, 0, 0, 0, 0, 0],
        [':'] = [0, 0b00100, 0, 0, 0b00100, 0, 0],
        ['.'] = [0, 0, 0, 0, 0, 0b00100, 0],
        [','] = [0, 0, 0, 0, 0b00100, 0b00100, 0b01000],
        ['-'] = [0, 0, 0, 0b11111, 0, 0, 0],
        ['/'] = [0b00001, 0b00010, 0b00100, 0b01000, 0b10000, 0, 0],
        ['$'] = [0b00100, 0b01111, 0b10100, 0b01110, 0b00101, 0b11110, 0b00100],
        ['%'] = [0b11001, 0b11010, 0b00100, 0b01000, 0b10110, 0b00110, 0],
        ['!'] = [0b00100, 0b00100, 0b00100, 0b00100, 0, 0b00100, 0],

        ['0'] = [0b01110, 0b10001, 0b10011, 0b10101, 0b11001, 0b10001, 0b01110],
        ['1'] = [0b00100, 0b01100, 0b00100, 0b00100, 0b00100, 0b00100, 0b01110],
        ['2'] = [0b01110, 0b10001, 0b00001, 0b00010, 0b00100, 0b01000, 0b11111],
        ['3'] = [0b11111, 0b00010, 0b00100, 0b00010, 0b00001, 0b10001, 0b01110],
        ['4'] = [0b00010, 0b00110, 0b01010, 0b10010, 0b11111, 0b00010, 0b00010],
        ['5'] = [0b11111, 0b10000, 0b11110, 0b00001, 0b00001, 0b10001, 0b01110],
        ['6'] = [0b00110, 0b01000, 0b10000, 0b11110, 0b10001, 0b10001, 0b01110],
        ['7'] = [0b11111, 0b00001, 0b00010, 0b00100, 0b01000, 0b01000, 0b01000],
        ['8'] = [0b01110, 0b10001, 0b10001, 0b01110, 0b10001, 0b10001, 0b01110],
        ['9'] = [0b01110, 0b10001, 0b10001, 0b01111, 0b00001, 0b00010, 0b01100],

        ['A'] = [0b01110, 0b10001, 0b10001, 0b11111, 0b10001, 0b10001, 0b10001],
        ['B'] = [0b11110, 0b10001, 0b10001, 0b11110, 0b10001, 0b10001, 0b11110],
        ['C'] = [0b01110, 0b10001, 0b10000, 0b10000, 0b10000, 0b10001, 0b01110],
        ['D'] = [0b11110, 0b10001, 0b10001, 0b10001, 0b10001, 0b10001, 0b11110],
        ['E'] = [0b11111, 0b10000, 0b10000, 0b11110, 0b10000, 0b10000, 0b11111],
        ['F'] = [0b11111, 0b10000, 0b10000, 0b11110, 0b10000, 0b10000, 0b10000],
        ['G'] = [0b01110, 0b10001, 0b10000, 0b10111, 0b10001, 0b10001, 0b01110],
        ['H'] = [0b10001, 0b10001, 0b10001, 0b11111, 0b10001, 0b10001, 0b10001],
        ['I'] = [0b01110, 0b00100, 0b00100, 0b00100, 0b00100, 0b00100, 0b01110],
        ['J'] = [0b00001, 0b00001, 0b00001, 0b00001, 0b10001, 0b10001, 0b01110],
        ['K'] = [0b10001, 0b10010, 0b10100, 0b11000, 0b10100, 0b10010, 0b10001],
        ['L'] = [0b10000, 0b10000, 0b10000, 0b10000, 0b10000, 0b10000, 0b11111],
        ['M'] = [0b10001, 0b11011, 0b10101, 0b10101, 0b10001, 0b10001, 0b10001],
        ['N'] = [0b10001, 0b11001, 0b10101, 0b10011, 0b10001, 0b10001, 0b10001],
        ['O'] = [0b01110, 0b10001, 0b10001, 0b10001, 0b10001, 0b10001, 0b01110],
        ['P'] = [0b11110, 0b10001, 0b10001, 0b11110, 0b10000, 0b10000, 0b10000],
        ['Q'] = [0b01110, 0b10001, 0b10001, 0b10001, 0b10101, 0b10010, 0b01101],
        ['R'] = [0b11110, 0b10001, 0b10001, 0b11110, 0b10100, 0b10010, 0b10001],
        ['S'] = [0b01111, 0b10000, 0b10000, 0b01110, 0b00001, 0b00001, 0b11110],
        ['T'] = [0b11111, 0b00100, 0b00100, 0b00100, 0b00100, 0b00100, 0b00100],
        ['U'] = [0b10001, 0b10001, 0b10001, 0b10001, 0b10001, 0b10001, 0b01110],
        ['V'] = [0b10001, 0b10001, 0b10001, 0b10001, 0b10001, 0b01010, 0b00100],
        ['W'] = [0b10001, 0b10001, 0b10001, 0b10101, 0b10101, 0b10101, 0b01010],
        ['X'] = [0b10001, 0b10001, 0b01010, 0b00100, 0b01010, 0b10001, 0b10001],
        ['Y'] = [0b10001, 0b10001, 0b01010, 0b00100, 0b00100, 0b00100, 0b00100],
        ['Z'] = [0b11111, 0b00001, 0b00010, 0b00100, 0b01000, 0b10000, 0b11111],
    };

    public static unsafe void DrawText(Sdl sdl, Renderer* renderer, string text, int x, int y, int scale, byte r, byte g, byte b)
    {
        DrawTextWithOutline(sdl, renderer, text, x, y, scale, r, g, b, outlineWidth: 2);
    }

    public static unsafe void DrawTextWithOutline(Sdl sdl, Renderer* renderer, string text, int x, int y, int scale, byte r, byte g, byte b, int outlineWidth = 2)
    {
        if (string.IsNullOrEmpty(text))
            return;

        if (outlineWidth > 0)
        {
            sdl.SetRenderDrawColor(renderer, 0, 0, 0, 255);
            for (int ox = -outlineWidth; ox <= outlineWidth; ox++)
            {
                for (int oy = -outlineWidth; oy <= outlineWidth; oy++)
                {
                    if (ox == 0 && oy == 0) continue;
                    DrawTextInternal(sdl, renderer, text, x + ox, y + oy, scale);
                }
            }
        }

        sdl.SetRenderDrawColor(renderer, r, g, b, 255);
        DrawTextInternal(sdl, renderer, text, x, y, scale);
    }

    private static unsafe void DrawTextInternal(Sdl sdl, Renderer* renderer, string text, int x, int y, int scale)
    {
        if (string.IsNullOrEmpty(text))
            return;

        int cursorX = x;
        foreach (char rawChar in text)
        {
            char ch = char.ToUpperInvariant(rawChar);
            if (!Glyphs.TryGetValue(ch, out byte[]? rows))
            {
                cursorX += (6 * scale);
                continue;
            }

            for (int row = 0; row < 7; row++)
            {
                byte bits = rows[row];
                for (int col = 0; col < 5; col++)
                {
                    bool on = ((bits >> (4 - col)) & 1) == 1;
                    if (!on) continue;

                    int px = cursorX + (col * scale);
                    int py = y + (row * scale);
                    for (int dy = 0; dy < scale; dy++)
                    {
                        for (int dx = 0; dx < scale; dx++)
                        {
                            sdl.RenderDrawPoint(renderer, px + dx, py + dy);
                        }
                    }
                }
            }

            cursorX += (6 * scale);
        }
    }
}
