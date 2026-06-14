using Silk.NET.SDL;

namespace TheAdventure;

public sealed unsafe class GameRenderer : IDisposable
{
    private readonly Sdl _sdl;
    private Renderer* _renderer;
    private bool _disposed;

    public int WindowWidth { get; private set; }
    public int WindowHeight { get; private set; }

    public GameRenderer(Sdl sdl, GameWindow window)
    {
        _sdl = sdl;
        _renderer = (Renderer*)window.CreateRenderer();
        _sdl.RenderSetVSync(_renderer, 1);

        int w = 0,
            h = 0;
        _sdl.GetRendererOutputSize(_renderer, ref w, ref h);
        WindowWidth = w;
        WindowHeight = h;
    }

    public void UpdateSize(int w, int h)
    {
        WindowWidth = w;
        WindowHeight = h;
    }

    public void Clear(byte r = 0, byte g = 0, byte b = 0)
    {
        _sdl.SetRenderDrawColor(_renderer, r, g, b, 255);
        _sdl.RenderClear(_renderer);
    }

    public void Present() => _sdl.RenderPresent(_renderer);

    // AI-generated
    public void FillRect(int x, int y, int w, int h, byte r, byte g, byte b, byte a = 255)
    {
        _sdl.SetRenderDrawColor(_renderer, r, g, b, a);
        for (var row = 0; row < h; row++)
            _sdl.RenderDrawLine(_renderer, x, y + row, x + w - 1, y + row);
    }

    public void DrawRect(int x, int y, int w, int h, byte r, byte g, byte b, byte a = 255)
    {
        _sdl.SetRenderDrawColor(_renderer, r, g, b, a);
        _sdl.RenderDrawLine(_renderer, x, y, x + w - 1, y);
        _sdl.RenderDrawLine(_renderer, x + w - 1, y, x + w - 1, y + h - 1);
        _sdl.RenderDrawLine(_renderer, x, y + h - 1, x + w - 1, y + h - 1);
        _sdl.RenderDrawLine(_renderer, x, y, x, y + h - 1);
    }

    public void DrawLine(int x1, int y1, int x2, int y2, byte r, byte g, byte b)
    {
        _sdl.SetRenderDrawColor(_renderer, r, g, b, 255);
        _sdl.RenderDrawLine(_renderer, x1, y1, x2, y2);
    }

    public void DrawThickRect(int x, int y, int w, int h, int thickness, byte r, byte g, byte b)
    {
        for (int i = 0; i < thickness; i++)
            DrawRect(x + i, y + i, w - i * 2, h - i * 2, r, g, b);
    }

    public void Draw3DRect(int x, int y, int w, int h, bool raised)
    {
        const byte light = 255;
        const byte dark = 100;
        const byte mid = 192;

        FillRect(x, y, w, h, mid, mid, mid);

        var tlR = raised ? light : dark;
        var tlG = raised ? light : dark;
        var tlB = raised ? light : dark;
        DrawLine(x, y, x + w - 1, y, tlR, tlG, tlB);
        DrawLine(x, y, x, y + h - 1, tlR, tlG, tlB);

        var brR = raised ? dark : light;
        var brG = raised ? dark : light;
        var brB = raised ? dark : light;
        DrawLine(x + w - 1, y, x + w - 1, y + h - 1, brR, brG, brB);
        DrawLine(x, y + h - 1, x + w - 1, y + h - 1, brR, brG, brB);
    }

    private static readonly Dictionary<char, byte[]> Glyphs = BuildGlyphs();

    private static Dictionary<char, byte[]> BuildGlyphs()
    {
        return new Dictionary<char, byte[]>
        {
            ['0'] = [0b01110, 0b10001, 0b10011, 0b10101, 0b11001, 0b10001, 0b01110],
            ['1'] = [0b00100, 0b01100, 0b00100, 0b00100, 0b00100, 0b00100, 0b01110],
            ['2'] = [0b01110, 0b10001, 0b00001, 0b00110, 0b01000, 0b10000, 0b11111],
            ['3'] = [0b11111, 0b00010, 0b00100, 0b00110, 0b00001, 0b10001, 0b01110],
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
            ['G'] = [0b01110, 0b10001, 0b10000, 0b10111, 0b10001, 0b10001, 0b01111],
            ['H'] = [0b10001, 0b10001, 0b10001, 0b11111, 0b10001, 0b10001, 0b10001],
            ['I'] = [0b01110, 0b00100, 0b00100, 0b00100, 0b00100, 0b00100, 0b01110],
            ['J'] = [0b00111, 0b00010, 0b00010, 0b00010, 0b10010, 0b10010, 0b01100],
            ['K'] = [0b10001, 0b10010, 0b10100, 0b11000, 0b10100, 0b10010, 0b10001],
            ['L'] = [0b10000, 0b10000, 0b10000, 0b10000, 0b10000, 0b10000, 0b11111],
            ['M'] = [0b10001, 0b11011, 0b10101, 0b10001, 0b10001, 0b10001, 0b10001],
            ['N'] = [0b10001, 0b11001, 0b10101, 0b10011, 0b10001, 0b10001, 0b10001],
            ['O'] = [0b01110, 0b10001, 0b10001, 0b10001, 0b10001, 0b10001, 0b01110],
            ['P'] = [0b11110, 0b10001, 0b10001, 0b11110, 0b10000, 0b10000, 0b10000],
            ['Q'] = [0b01110, 0b10001, 0b10001, 0b10001, 0b10101, 0b10010, 0b01101],
            ['R'] = [0b11110, 0b10001, 0b10001, 0b11110, 0b10100, 0b10010, 0b10001],
            ['S'] = [0b01111, 0b10000, 0b10000, 0b01110, 0b00001, 0b00001, 0b11110],
            ['T'] = [0b11111, 0b00100, 0b00100, 0b00100, 0b00100, 0b00100, 0b00100],
            ['U'] = [0b10001, 0b10001, 0b10001, 0b10001, 0b10001, 0b10001, 0b01110],
            ['V'] = [0b10001, 0b10001, 0b10001, 0b10001, 0b10001, 0b01010, 0b00100],
            ['W'] = [0b10001, 0b10001, 0b10001, 0b10101, 0b10101, 0b11011, 0b10001],
            ['X'] = [0b10001, 0b01010, 0b00100, 0b00100, 0b00100, 0b01010, 0b10001],
            ['Y'] = [0b10001, 0b10001, 0b01010, 0b00100, 0b00100, 0b00100, 0b00100],
            ['Z'] = [0b11111, 0b00001, 0b00010, 0b00100, 0b01000, 0b10000, 0b11111],
            [':'] = [0b00000, 0b00100, 0b00000, 0b00000, 0b00000, 0b00100, 0b00000],
            [' '] = [0b00000, 0b00000, 0b00000, 0b00000, 0b00000, 0b00000, 0b00000],
            ['!'] = [0b00100, 0b00100, 0b00100, 0b00100, 0b00000, 0b00000, 0b00100],
            ['-'] = [0b00000, 0b00000, 0b00000, 0b11111, 0b00000, 0b00000, 0b00000],
            ['>'] = [0b10000, 0b01000, 0b00100, 0b00010, 0b00100, 0b01000, 0b10000],
            ['*'] = [0b00000, 0b10101, 0b01110, 0b11111, 0b01110, 0b10101, 0b00000],
            ['?'] = [0b01110, 0b10001, 0b00001, 0b00110, 0b00100, 0b00000, 0b00100],
        };
    }

    public void DrawText(string text, int x, int y, int scale, byte r, byte g, byte b)
    {
        var cx = x;
        foreach (var ch in text.ToUpperInvariant())
        {
            if (Glyphs.TryGetValue(ch, out var rows))
            {
                for (var row = 0; row < 7; row++)
                {
                    for (var col = 0; col < 5; col++)
                    {
                        if ((rows[row] & (1 << (4 - col))) != 0)
                        {
                            FillRect(cx + col * scale, y + row * scale, scale, scale, r, g, b);
                        }
                    }
                }
            }
            cx += 6 * scale;
        }
    }
    // end AI-generated

    public static int TextWidth(string text, int scale) => text.Length * 6 * scale;

    public static int TextHeight(int scale) => 7 * scale;

    public void Dispose()
    {
        if (_disposed)
            return;
        _disposed = true;
    }
}
