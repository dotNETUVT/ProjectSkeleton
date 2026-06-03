using System.Text.Json;

namespace TheAdventure;

internal sealed class BitmapFont
{
    private readonly Dictionary<char, string[]> _glyphs;

    public int GlyphWidth { get; }
    public int GlyphHeight { get; }

    private BitmapFont(Dictionary<char, string[]> glyphs, int glyphWidth, int glyphHeight)
    {
        _glyphs = glyphs;
        GlyphWidth = glyphWidth;
        GlyphHeight = glyphHeight;
    }

    public static BitmapFont Load(string assetPath)
    {
        var json = File.ReadAllText(assetPath);
        var rawGlyphs = JsonSerializer.Deserialize<Dictionary<string, string[]>>(json);
        if (rawGlyphs is null)
        {
            throw new InvalidOperationException($"Font asset at '{assetPath}' is empty or invalid.");
        }

        var dictionary = new Dictionary<char, string[]>();
        var width = -1;
        var height = -1;

        foreach (var (key, rows) in rawGlyphs)
        {
            if (string.IsNullOrEmpty(key) || key.Length != 1)
            {
                throw new InvalidOperationException("Font asset contains an invalid glyph key. Each key must be a single character.");
            }

            if (rows is null || rows.Length == 0)
            {
                throw new InvalidOperationException($"Glyph '{key}' in font asset has no row definitions.");
            }

            if (width == -1)
            {
                width = rows[0].Length;
                height = rows.Length;
            }

            if (rows.Length != height)
            {
                throw new InvalidOperationException($"Glyph '{key}' has inconsistent row height. Expected {height}, got {rows.Length}.");
            }

            foreach (var row in rows)
            {
                if (row.Length != width)
                {
                    throw new InvalidOperationException($"Glyph '{key}' has inconsistent row width. Expected {width}, got {row.Length}.");
                }

                if (row.Any(c => c != '0' && c != '1'))
                {
                    throw new InvalidOperationException($"Glyph '{key}' contains invalid pixel definition. Rows may only contain '0' or '1'.");
                }
            }

            dictionary[key[0]] = rows;
        }

        if (width <= 0 || height <= 0)
        {
            throw new InvalidOperationException($"Font asset at '{assetPath}' could not determine glyph dimensions.");
        }

        return new BitmapFont(dictionary, width, height);
    }

    public static BitmapFont CreateDefault()
    {
        var rawGlyphs = new Dictionary<string, string[]>
        {
            [" "] = new[] { "00000", "00000", "00000", "00000", "00000", "00000", "00000" },
            ["A"] = new[] { "01110", "10001", "10001", "11111", "10001", "10001", "10001" },
            ["B"] = new[] { "11110", "10001", "10001", "11110", "10001", "10001", "11110" },
            ["C"] = new[] { "01110", "10001", "10000", "10000", "10000", "10001", "01110" },
            ["D"] = new[] { "11110", "10001", "10001", "10001", "10001", "10001", "11110" },
            ["E"] = new[] { "11111", "10000", "10000", "11110", "10000", "10000", "11111" },
            ["F"] = new[] { "11111", "10000", "10000", "11110", "10000", "10000", "10000" },
            ["G"] = new[] { "01110", "10000", "10000", "10011", "10001", "10001", "01110" },
            ["H"] = new[] { "10001", "10001", "10001", "11111", "10001", "10001", "10001" },
            ["I"] = new[] { "01110", "00100", "00100", "00100", "00100", "00100", "01110" },
            ["J"] = new[] { "00111", "00010", "00010", "00010", "00010", "10010", "01100" },
            ["K"] = new[] { "10001", "10010", "10100", "11000", "10100", "10010", "10001" },
            ["L"] = new[] { "10000", "10000", "10000", "10000", "10000", "10000", "11111" },
            ["M"] = new[] { "10001", "11011", "10101", "10101", "10001", "10001", "10001" },
            ["N"] = new[] { "10001", "11001", "10101", "10011", "10001", "10001", "10001" },
            ["O"] = new[] { "01110", "10001", "10001", "10001", "10001", "10001", "01110" },
            ["P"] = new[] { "11110", "10001", "10001", "11110", "10000", "10000", "10000" },
            ["Q"] = new[] { "01110", "10001", "10001", "10001", "10101", "10010", "01101" },
            ["R"] = new[] { "11110", "10001", "10001", "11110", "10100", "10010", "10001" },
            ["S"] = new[] { "01111", "10000", "10000", "01110", "00001", "00001", "11110" },
            ["T"] = new[] { "11111", "00100", "00100", "00100", "00100", "00100", "00100" },
            ["U"] = new[] { "10001", "10001", "10001", "10001", "10001", "10001", "01110" },
            ["V"] = new[] { "10001", "10001", "10001", "10001", "10001", "01010", "00100" },
            ["W"] = new[] { "10001", "10001", "10001", "10101", "10101", "10101", "01010" },
            ["X"] = new[] { "10001", "10001", "01010", "00100", "01010", "10001", "10001" },
            ["Y"] = new[] { "10001", "10001", "01010", "00100", "00100", "00100", "00100" },
            ["Z"] = new[] { "11111", "00001", "00010", "00100", "01000", "10000", "11111" },
            ["0"] = new[] { "01110", "10001", "10011", "10101", "11001", "10001", "01110" },
            ["1"] = new[] { "00100", "01100", "00100", "00100", "00100", "00100", "01110" },
            ["2"] = new[] { "01110", "10001", "00001", "00010", "00100", "01000", "11111" },
            ["3"] = new[] { "01110", "10001", "00001", "00110", "00001", "10001", "01110" },
            ["4"] = new[] { "00010", "00110", "01010", "10010", "11111", "00010", "00010" },
            ["5"] = new[] { "11111", "10000", "10000", "11110", "00001", "00001", "11110" },
            ["6"] = new[] { "01110", "10000", "10000", "11110", "10001", "10001", "01110" },
            ["7"] = new[] { "11111", "00001", "00010", "00100", "01000", "01000", "01000" },
            ["8"] = new[] { "01110", "10001", "10001", "01110", "10001", "10001", "01110" },
            ["9"] = new[] { "01110", "10001", "10001", "01111", "00001", "00001", "01110" },
            ["-"] = new[] { "00000", "00000", "00000", "01110", "00000", "00000", "00000" },
            [","] = new[] { "00000", "00000", "00000", "00000", "00000", "00100", "01000" },
            ["."] = new[] { "00000", "00000", "00000", "00000", "00000", "00100", "00100" },
            [":"] = new[] { "00000", "00100", "00100", "00000", "00100", "00100", "00000" },
            ["/"] = new[] { "00001", "00010", "00100", "01000", "10000", "00000", "00000" },
            ["!"] = new[] { "00100", "00100", "00100", "00100", "00100", "00000", "00100" },
            ["?"] = new[] { "01110", "10001", "00001", "00010", "00100", "00000", "00100" }
        };

        var glyphs = rawGlyphs.ToDictionary(pair => char.ToUpperInvariant(pair.Key[0]), pair => pair.Value);
        return new BitmapFont(glyphs, rawGlyphs[" "][0].Length, rawGlyphs[" "].Length);
    }

    public bool TryGetGlyph(char character, out string[] glyphRows)
    {
        glyphRows = null!;
        if (_glyphs.TryGetValue(char.ToUpperInvariant(character), out var rows))
        {
            glyphRows = rows;
            return true;
        }

        return false;
    }
}
