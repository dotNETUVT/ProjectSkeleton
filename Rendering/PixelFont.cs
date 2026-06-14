namespace TheAdventure.Rendering;

/// A tiny 3x5 bitmap font drawn with filled rectangles
public static class PixelFont
{
    private const int GlyphWidth = 3;
    private const int Advance = GlyphWidth + 1; // one empty column between glyphs
// AI-generated
    private static readonly Dictionary<char, string[]> Glyphs = new()
    {
        ['0'] = ["###", "# #", "# #", "# #", "###"],
        ['1'] = [" # ", "## ", " # ", " # ", "###"],
        ['2'] = ["###", "  #", "###", "#  ", "###"],
        ['3'] = ["###", "  #", "###", "  #", "###"],
        ['4'] = ["# #", "# #", "###", "  #", "  #"],
        ['5'] = ["###", "#  ", "###", "  #", "###"],
        ['6'] = ["###", "#  ", "###", "# #", "###"],
        ['7'] = ["###", "  #", "  #", "  #", "  #"],
        ['8'] = ["###", "# #", "###", "# #", "###"],
        ['9'] = ["###", "# #", "###", "  #", "###"],
        ['A'] = ["###", "# #", "###", "# #", "# #"],
        ['C'] = ["###", "#  ", "#  ", "#  ", "###"],
        ['D'] = ["## ", "# #", "# #", "# #", "## "],
        ['E'] = ["###", "#  ", "###", "#  ", "###"],
        ['G'] = ["###", "#  ", "# #", "# #", "###"],
        ['H'] = ["# #", "# #", "###", "# #", "# #"],
        ['I'] = ["###", " # ", " # ", " # ", "###"],
        ['L'] = ["#  ", "#  ", "#  ", "#  ", "###"],
        ['M'] = ["# #", "###", "# #", "# #", "# #"],
        ['N'] = ["# #", "###", "###", "# #", "# #"],
        ['O'] = ["###", "# #", "# #", "# #", "###"],
        ['P'] = ["###", "# #", "###", "#  ", "#  "],
        ['R'] = ["###", "# #", "###", "## ", "# #"],
        ['S'] = ["###", "#  ", "###", "  #", "###"],
        ['T'] = ["###", " # ", " # ", " # ", " # "],
        ['U'] = ["# #", "# #", "# #", "# #", "###"],
        ['V'] = ["# #", "# #", "# #", "# #", " # "],
        ['X'] = ["# #", "# #", " # ", "# #", "# #"],
        [' '] = ["   ", "   ", "   ", "   ", "   "],
    };
// end AI-generated (to ensure that it is correct and no spaces or commas are missing,wrote the first few line and asked it to generate the rest)
    public static void Draw(IRenderer renderer, string text, int x, int y, int scale, Rgba color)
    {
        int cursor = x;
        foreach (char ch in text.ToUpperInvariant())
        {
            if (Glyphs.TryGetValue(ch, out var rows))
            {
                for (int row = 0; row < rows.Length; row++)
                {
                    string line = rows[row];
                    for (int col = 0; col < line.Length; col++)
                    {
                        if (line[col] == '#')
                        {
                            renderer.FillRect(cursor + col * scale, y + row * scale, scale, scale, color);
                        }
                    }
                }
            }
            cursor += Advance * scale;
        }
    }
}
