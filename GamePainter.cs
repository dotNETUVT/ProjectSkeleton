using Silk.NET.SDL;
using SdlRectangle = Silk.NET.Maths.Rectangle<int>;

namespace TheAdventure;

public unsafe sealed class GamePainter
{
    private readonly Sdl _sdl;
    private readonly Renderer* _renderer;
    private readonly int _width;
    private readonly int _height;

    public GamePainter(Sdl sdl, Renderer* renderer, int width, int height)
    {
        _sdl = sdl;
        _renderer = renderer;
        _width = width;
        _height = height;
    }

    public void Clear(byte red, byte green, byte blue)
    {
        SetColor(red, green, blue);
        _sdl.RenderClear(_renderer);
    }

    public void DrawStarField()
    {
        SetColor(58, 75, 113);
        for (var y = 38; y < _height; y += 73)
        {
            for (var x = 31; x < _width; x += 97)
            {
                FillRect(x + y % 17, y, 3, 3);
            }
        }
    }

    public void DrawScorePanel(int score, int highScore, int level, int lives)
    {
        FillRect(0, 0, _width, 112, 12, 18, 34);
        FillRect(0, 108, _width, 4, 35, 77, 150);

        DrawPixelText("SCORE", 22, 14, 2, 232, 238, 255);
        DrawNumber(score, 22, 48, 2, 241, 222, 95);

        DrawPixelText("BEST", 250, 14, 2, 232, 238, 255);
        DrawNumber(highScore, 250, 48, 2, 126, 217, 255);

        DrawPixelText("LEVEL", 510, 14, 2, 232, 238, 255);
        DrawNumber(level, 532, 48, 2, 120, 232, 156);

        DrawPixelText("LIVES", 650, 14, 2, 232, 238, 255);

        for (var i = 0; i < lives; i++)
        {
            DrawTinyShip(650 + i * 34, 60);
        }
    }

    public void DrawCenteredBanner(byte red, byte green, byte blue, byte alpha)
    {
        _ = alpha;
        FillRect(118, 278, 564, 258, 6, 10, 23);
        FillRect(128, 288, 544, 238, 18, 28, 58);
        FillRect(128, 288, 544, 5, red, green, blue);
        FillRect(128, 521, 544, 5, red, green, blue);
        FillRect(128, 288, 5, 238, red, green, blue);
        FillRect(667, 288, 5, 238, red, green, blue);
    }

    public void DrawMessageDigits(int score, string title)
    {
        DrawPixelTextCentered(title, 322, 3, 232, 238, 255);
        DrawPixelTextCentered("SCORE", 382, 2, 232, 238, 255);
        DrawNumberCentered(score, 414, 3, 241, 222, 95);
        DrawPixelTextCentered("R OR ENTER TO RESTART", 500, 2, 126, 217, 255);
    }

    public void DrawStartScreen(int highScore)
    {
        FillRect(118, 238, 564, 320, 6, 10, 23);
        FillRect(128, 248, 544, 300, 18, 28, 58);
        FillRect(128, 248, 5, 300, 120, 232, 156);
        FillRect(667, 248, 5, 300, 120, 232, 156);

        DrawPixelTextCentered("CHICKEN CADETS", 292, 4, 241, 222, 95);
        DrawPixelTextCentered("PRESS SPACE TO START", 386, 2, 232, 238, 255);
        DrawPixelTextCentered("HOLD SPACE TO FIRE", 424, 2, 126, 217, 255);
        DrawPixelTextCentered("BEST SCORE", 474, 2, 232, 238, 255);
        DrawNumberCentered(highScore, 508, 2, 126, 217, 255);
    }

    public void DrawPlayer(double x, double y)
    {
        FillRect((int)x + 20, (int)y, 8, 10, 126, 217, 255);
        FillRect((int)x + 14, (int)y + 10, 20, 22, 67, 164, 255);
        FillRect((int)x + 4, (int)y + 28, 40, 14, 51, 104, 198);
        FillRect((int)x, (int)y + 38, 12, 8, 241, 222, 95);
        FillRect((int)x + 36, (int)y + 38, 12, 8, 241, 222, 95);
        FillRect((int)x + 21, (int)y + 42, 6, 10, 255, 107, 53);
    }

    public void DrawChicken(double x, double y, bool armored)
    {
        var bodyColor = armored ? (Red: (byte)185, Green: (byte)214, Blue: (byte)255) : (Red: (byte)245, Green: (byte)245, Blue: (byte)222);
        FillRect((int)x + 8, (int)y + 10, 34, 24, bodyColor.Red, bodyColor.Green, bodyColor.Blue);
        FillRect((int)x + 15, (int)y + 4, 20, 12, bodyColor.Red, bodyColor.Green, bodyColor.Blue);
        FillRect((int)x + 18, (int)y, 5, 7, 220, 49, 49);
        FillRect((int)x + 25, (int)y, 5, 7, 220, 49, 49);
        FillRect((int)x + 36, (int)y + 17, 10, 7, 255, 182, 66);
        FillRect((int)x + 18, (int)y + 14, 4, 4, 20, 20, 20);
        FillRect((int)x + 8, (int)y + 32, 7, 7, 255, 182, 66);
        FillRect((int)x + 32, (int)y + 32, 7, 7, 255, 182, 66);
    }

    public void DrawBullet(double x, double y)
    {
        FillRect((int)x, (int)y, 8, 18, 120, 232, 156);
        FillRect((int)x + 2, (int)y - 4, 4, 6, 232, 238, 255);
    }

    public void DrawEgg(double x, double y)
    {
        FillRect((int)x + 2, (int)y, 6, 4, 245, 245, 222);
        FillRect((int)x, (int)y + 4, 10, 12, 245, 245, 222);
        FillRect((int)x + 2, (int)y + 16, 6, 3, 222, 205, 163);
    }

    public void DrawPowerUp(double x, double y, PickupType type)
    {
        FillRect((int)x, (int)y, 24, 24, 12, 18, 34);
        FillRect((int)x + 2, (int)y + 2, 20, 20, 67, 164, 255);

        if (type == PickupType.Life)
        {
            FillRect((int)x + 6, (int)y + 7, 4, 4, 255, 107, 107);
            FillRect((int)x + 14, (int)y + 7, 4, 4, 255, 107, 107);
            FillRect((int)x + 4, (int)y + 11, 16, 5, 255, 107, 107);
            FillRect((int)x + 7, (int)y + 16, 10, 4, 255, 107, 107);
            FillRect((int)x + 10, (int)y + 20, 4, 2, 255, 107, 107);
            return;
        }

        FillRect((int)x + 7, (int)y + 6, 4, 13, 120, 232, 156);
        FillRect((int)x + 13, (int)y + 6, 4, 13, 120, 232, 156);
        FillRect((int)x + 8, (int)y + 3, 2, 4, 232, 238, 255);
        FillRect((int)x + 14, (int)y + 3, 2, 4, 232, 238, 255);
    }

    private void DrawTinyShip(int x, int y)
    {
        FillRect(x + 10, y, 8, 21, 67, 164, 255);
        FillRect(x + 2, y + 15, 24, 8, 241, 222, 95);
    }

    private void DrawNumber(int value, int x, int y, int scale, byte red, byte green, byte blue)
    {
        var digits = value.ToString().Select(character => character - '0').ToArray();
        if (digits.Length == 0)
        {
            digits = [0];
        }

        for (var i = 0; i < digits.Length; i++)
        {
            DrawDigit(digits[i], x + i * 18 * scale, y, scale, red, green, blue);
        }
    }

    private void DrawNumberCentered(int value, int y, int scale, byte red, byte green, byte blue)
    {
        var width = Math.Max(1, value.ToString().Length) * 18 * scale;
        DrawNumber(value, _width / 2 - width / 2, y, scale, red, green, blue);
    }

    private void DrawDigit(int digit, int x, int y, int scale, byte red, byte green, byte blue)
    {
        var segments = digit switch
        {
            0 => "abcdef",
            1 => "bc",
            2 => "abged",
            3 => "abgcd",
            4 => "fbgc",
            5 => "afgcd",
            6 => "afgecd",
            7 => "abc",
            8 => "abcdefg",
            9 => "abfgcd",
            _ => ""
        };

        foreach (var segment in segments)
        {
            DrawSegment(segment, x, y, scale, red, green, blue);
        }
    }

    private void DrawSegment(char segment, int x, int y, int scale, byte red, byte green, byte blue)
    {
        var thickness = 2 * scale;
        var length = 10 * scale;
        var (sx, sy, sw, sh) = segment switch
        {
            'a' => (x + thickness, y, length, thickness),
            'b' => (x + length + thickness, y + thickness, thickness, length),
            'c' => (x + length + thickness, y + length + thickness * 2, thickness, length),
            'd' => (x + thickness, y + length * 2 + thickness * 2, length, thickness),
            'e' => (x, y + length + thickness * 2, thickness, length),
            'f' => (x, y + thickness, thickness, length),
            'g' => (x + thickness, y + length + thickness, length, thickness),
            _ => (x, y, 0, 0)
        };

        FillRect(sx, sy, sw, sh, red, green, blue);
    }

    private void DrawPixelTextCentered(string text, int y, int scale, byte red, byte green, byte blue)
    {
        DrawPixelText(text, _width / 2 - MeasurePixelText(text, scale) / 2, y, scale, red, green, blue);
    }

    private void DrawPixelText(string text, int x, int y, int scale, byte red, byte green, byte blue)
    {
        var cursorX = x;
        foreach (var character in text.ToUpperInvariant())
        {
            if (character == ' ')
            {
                cursorX += 4 * scale;
                continue;
            }

            var glyph = GetGlyph(character);
            for (var row = 0; row < glyph.Length; row++)
            {
                for (var column = 0; column < glyph[row].Length; column++)
                {
                    if (glyph[row][column] == '1')
                    {
                        FillRect(cursorX + column * scale, y + row * scale, scale, scale, red, green, blue);
                    }
                }
            }

            cursorX += 6 * scale;
        }
    }

    private static int MeasurePixelText(string text, int scale)
    {
        return text.Sum(character => character == ' ' ? 4 * scale : 6 * scale);
    }

    private static string[] GetGlyph(char character)
    {
        return character switch
        {
            'A' => ["01110", "10001", "10001", "11111", "10001", "10001", "10001"],
            'B' => ["11110", "10001", "10001", "11110", "10001", "10001", "11110"],
            'C' => ["01111", "10000", "10000", "10000", "10000", "10000", "01111"],
            'D' => ["11110", "10001", "10001", "10001", "10001", "10001", "11110"],
            'E' => ["11111", "10000", "10000", "11110", "10000", "10000", "11111"],
            'F' => ["11111", "10000", "10000", "11110", "10000", "10000", "10000"],
            'G' => ["01111", "10000", "10000", "10111", "10001", "10001", "01111"],
            'H' => ["10001", "10001", "10001", "11111", "10001", "10001", "10001"],
            'I' => ["11111", "00100", "00100", "00100", "00100", "00100", "11111"],
            'J' => ["00111", "00010", "00010", "00010", "00010", "10010", "01100"],
            'K' => ["10001", "10010", "10100", "11000", "10100", "10010", "10001"],
            'L' => ["10000", "10000", "10000", "10000", "10000", "10000", "11111"],
            'M' => ["10001", "11011", "10101", "10101", "10001", "10001", "10001"],
            'N' => ["10001", "11001", "10101", "10011", "10001", "10001", "10001"],
            'O' => ["01110", "10001", "10001", "10001", "10001", "10001", "01110"],
            'P' => ["11110", "10001", "10001", "11110", "10000", "10000", "10000"],
            'Q' => ["01110", "10001", "10001", "10001", "10101", "10010", "01101"],
            'R' => ["11110", "10001", "10001", "11110", "10100", "10010", "10001"],
            'S' => ["01111", "10000", "10000", "01110", "00001", "00001", "11110"],
            'T' => ["11111", "00100", "00100", "00100", "00100", "00100", "00100"],
            'U' => ["10001", "10001", "10001", "10001", "10001", "10001", "01110"],
            'V' => ["10001", "10001", "10001", "10001", "10001", "01010", "00100"],
            'W' => ["10001", "10001", "10001", "10101", "10101", "10101", "01010"],
            'X' => ["10001", "10001", "01010", "00100", "01010", "10001", "10001"],
            'Y' => ["10001", "10001", "01010", "00100", "00100", "00100", "00100"],
            'Z' => ["11111", "00001", "00010", "00100", "01000", "10000", "11111"],
            _ => ["11111", "00001", "00110", "00100", "00000", "00100", "00100"]
        };
    }

    private void FillRect(int x, int y, int width, int height, byte red, byte green, byte blue)
    {
        SetColor(red, green, blue);
        FillRect(x, y, width, height);
    }

    private void FillRect(int x, int y, int width, int height)
    {
        var rect = new SdlRectangle(x, y, width, height);
        _sdl.RenderFillRect(_renderer, &rect);
    }

    private void SetColor(byte red, byte green, byte blue)
    {
        _sdl.SetRenderDrawColor(_renderer, red, green, blue, 255);
    }
}
