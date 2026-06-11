using Silk.NET.SDL;

namespace TheAdventure;

public static class BitmapFont
{
    private const int GlyphWidth = 5;
    private const int GlyphHeight = 7;
    private const int GlyphSpacing = 4;
    private const int Scale = 2;

    public static int CharStep => GlyphWidth * Scale + GlyphSpacing;

    // AI-generated
    private static readonly byte[][] DigitRows =
    [
        [0x0E, 0x11, 0x11, 0x11, 0x11, 0x11, 0x0E], // 0
        [0x04, 0x0C, 0x04, 0x04, 0x04, 0x04, 0x0E], // 1
        [0x0E, 0x11, 0x01, 0x02, 0x04, 0x08, 0x1F], // 2
        [0x0E, 0x11, 0x01, 0x06, 0x01, 0x11, 0x0E], // 3
        [0x02, 0x06, 0x0A, 0x12, 0x1F, 0x02, 0x02], // 4
        [0x1F, 0x10, 0x1E, 0x01, 0x01, 0x11, 0x0E], // 5
        [0x06, 0x08, 0x10, 0x1E, 0x11, 0x11, 0x0E], // 6
        [0x1F, 0x01, 0x02, 0x04, 0x08, 0x08, 0x08], // 7
        [0x0E, 0x11, 0x11, 0x0E, 0x11, 0x11, 0x0E], // 8
        [0x0E, 0x11, 0x11, 0x0F, 0x01, 0x02, 0x0C], // 9
    ];

    private static readonly byte[][] LetterRows =
    [
        [0x0E, 0x10, 0x10, 0x0E, 0x01, 0x01, 0x0E], // S
        [0x0F, 0x10, 0x10, 0x10, 0x10, 0x10, 0x0F], // C
        [0x0E, 0x11, 0x11, 0x11, 0x11, 0x11, 0x0E], // O
        [0x1E, 0x11, 0x11, 0x1C, 0x12, 0x13, 0x11], // R
        [0x1F, 0x10, 0x10, 0x1E, 0x10, 0x10, 0x1F], // E
        [0x00, 0x04, 0x00, 0x00, 0x04, 0x00, 0x00], // :
        [0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00], // space
        [0x11, 0x11, 0x11, 0x1F, 0x11, 0x11, 0x11], // H
        [0x0E, 0x04, 0x04, 0x04, 0x04, 0x04, 0x0E], // I
        [0x0E, 0x11, 0x10, 0x17, 0x11, 0x11, 0x0E], // G
    ];
    // end AI-generated

    public static int LineHeight => GlyphHeight * Scale;

    public static unsafe void DrawScore(
        Sdl sdl,
        Renderer* renderer,
        int eatenCoins,
        int rightX,
        int topY,
        byte red = 255,
        byte green = 255,
        byte blue = 255) =>
        DrawText(sdl, renderer, $"SCORE: {eatenCoins}", rightX, topY, red, green, blue);

    public static unsafe void DrawHighScore(
        Sdl sdl,
        Renderer* renderer,
        int highScore,
        int rightX,
        int topY,
        byte red = 200,
        byte green = 200,
        byte blue = 100) =>
        DrawText(sdl, renderer, $"HIGH SCORE: {highScore}", rightX, topY, red, green, blue);

    public static unsafe void DrawText(
        Sdl sdl,
        Renderer* renderer,
        string text,
        int rightX,
        int topY,
        byte red = 255,
        byte green = 255,
        byte blue = 255)
    {
        var totalWidth = text.Length * CharStep - GlyphSpacing;
        var startX = rightX - totalWidth;

        sdl.SetRenderDrawColor(renderer, red, green, blue, 255);

        for (var i = 0; i < text.Length; i++)
        {
            if (!TryGetGlyphRows(text[i], out var rows)){
                continue;
            }

            DrawGlyph(sdl, renderer, rows, startX + i * CharStep, topY);
        }
    }

    private static bool TryGetGlyphRows(char character, out byte[] rows)
    {
        if (character is >= '0' and <= '9'){
            rows = DigitRows[character - '0'];
            return true;
        }

        rows = character switch
        {
            'S' => LetterRows[0],
            'C' => LetterRows[1],
            'O' => LetterRows[2],
            'R' => LetterRows[3],
            'E' => LetterRows[4],
            ':' => LetterRows[5],
            ' ' => LetterRows[6],
            'H' => LetterRows[7],
            'I' => LetterRows[8],
            'G' => LetterRows[9],
            _ => null!,
        };

        return rows is not null;
    }

    private static unsafe void DrawGlyph(Sdl sdl, Renderer* renderer, byte[] rows, int x, int y)
    {
        for (var row = 0; row < GlyphHeight; row++)
        {
            var bits = rows[row];
            for (var col = 0; col < GlyphWidth; col++)
            {
                if ((bits & (1 << (GlyphWidth - 1 - col))) == 0)
                {
                    continue;
                }

                for (var sy = 0; sy < Scale; sy++)
                {
                    for (var sx = 0; sx < Scale; sx++)
                    {
                        sdl.RenderDrawPoint(renderer, x + col * Scale + sx, y + row * Scale + sy);
                    }
                }
            }
        }
    }
}
