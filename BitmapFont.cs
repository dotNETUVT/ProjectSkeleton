namespace TheAdventure;

// AI-generated
public sealed class BitmapFont
{
    private static readonly string[][] Digits =
    {
        new[] { ".XXX.", "X...X", "X...X", "X...X", "X...X", "X...X", ".XXX." }, 
        new[] { "..X..", ".XX..", "..X..", "..X..", "..X..", "..X..", "XXXXX" }, 
        new[] { ".XXX.", "X...X", "....X", "...X.", "..X..", ".X...", "XXXXX" }, 
        new[] { "XXXX.", "....X", "....X", ".XXX.", "....X", "....X", "XXXX." }, 
        new[] { "X...X", "X...X", "X...X", "XXXXX", "....X", "....X", "....X" }, 
        new[] { "XXXXX", "X....", "XXXX.", "....X", "....X", "X...X", ".XXX." }, 
        new[] { ".XXX.", "X....", "X....", "XXXX.", "X...X", "X...X", ".XXX." }, 
        new[] { "XXXXX", "....X", "...X.", "..X..", ".X...", "X....", "X...." }, 
        new[] { ".XXX.", "X...X", "X...X", ".XXX.", "X...X", "X...X", ".XXX." }, 
        new[] { ".XXX.", "X...X", "X...X", ".XXXX", "....X", "....X", ".XXX." }, 
    };

    private const int GlyphWidth = 5;
    private const int GlyphHeight = 7;

    public int Height(int pixelSize) => GlyphHeight * pixelSize;

    public int MeasureNumber(int value, int pixelSize)
    {
        var text = value.ToString();
        return text.Length * GlyphWidth * pixelSize + (text.Length - 1) * pixelSize;
    }

    public void DrawNumber(GameRenderer renderer, int x, int y, int value,
        int pixelSize, byte r, byte g, byte b)
    {
        var text = value.ToString();
        var cursorX = x;
        foreach (var ch in text)
        {
            var digit = ch - '0';
            if (digit is < 0 or > 9) continue;
            DrawGlyph(renderer, cursorX, y, Digits[digit], pixelSize, r, g, b);
            cursorX += GlyphWidth * pixelSize + pixelSize; 
        }
    }

    private static void DrawGlyph(GameRenderer renderer, int x, int y,
        string[] pattern, int pixelSize, byte r, byte g, byte b)
    {
        for (var row = 0; row < GlyphHeight; row++)
        {
            for (var col = 0; col < GlyphWidth; col++)
            {
                if (pattern[row][col] == 'X')
                {
                    renderer.FillRect(
                        x + col * pixelSize,
                        y + row * pixelSize,
                        pixelSize, pixelSize, r, g, b);
                }
            }
        }
    }
}

// end AI-generated