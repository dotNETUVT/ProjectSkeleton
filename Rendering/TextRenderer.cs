using Silk.NET.Maths;
using Silk.NET.SDL;
using StbImageSharp;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using static System.Net.Mime.MediaTypeNames;

namespace Snake.Rendering;

// SnowB Bitmap Font classes
// AI-generated
public class SnowBFont
{
    [JsonPropertyName("info")] public required FontInfo Info { get; set; }
    [JsonPropertyName("common")] public required FontCommon Common { get; set; }
    [JsonPropertyName("chars")] public required List<Glyph> Chars { get; set; }
}

public class FontCommon
{
    [JsonPropertyName("lineHeight")] public int LineHeight { get; set; }
}

public class FontInfo
{
    [JsonPropertyName("face")] public required string Face { get; set; }
    [JsonPropertyName("size")] public int Size { get; set; }
}

public class Glyph
{
    [JsonPropertyName("id")] public int Id { get; set; } // ASCII / Unicode value
    [JsonPropertyName("x")] public int X { get; set; }
    [JsonPropertyName("y")] public int Y { get; set; }
    [JsonPropertyName("width")] public int Width { get; set; }
    [JsonPropertyName("height")] public int Height { get; set; }
    [JsonPropertyName("xoffset")] public int XOffset { get; set; }
    [JsonPropertyName("yoffset")] public int YOffset { get; set; }
    [JsonPropertyName("xadvance")] public int XAdvance { get; set; }
}
// end AI-generated

// renderer class
public class TextRenderer
{
    private readonly Sdl sdl;
    private readonly IntPtr renderer;
    private readonly IntPtr fontBitmap;
    private Dictionary<char, Glyph> glyphs = new Dictionary<char, Glyph>();

    public TextRenderer(Sdl sdl, IntPtr renderer)
    {
        this.sdl = sdl;
        this.renderer = renderer;

        // loading the json
        string jsonText = File.ReadAllText("Assets/Ari-W9500-Display.json");
        SnowBFont jsonData = JsonSerializer.Deserialize<SnowBFont>(jsonText) ?? throw new InvalidOperationException("Cannot open font data.");
        foreach (Glyph glyph in jsonData.Chars)
        {
            glyphs[(char)glyph.Id] = glyph;
        }

        // load the texture
        using FileStream stream = File.OpenRead("Assets/Ari-W9500-Display.png");
        ImageResult fontImage = ImageResult.FromStream(stream) ?? throw new InvalidOperationException("Cannot decode font image.");
        unsafe
        {
            fontBitmap = (IntPtr)sdl.CreateTexture((Renderer*)renderer, Sdl.PixelformatRgba8888, (int)TextureAccess.Static, fontImage.Width, fontImage.Height);
            fixed (byte* pixelPtr = fontImage.Data)
            {
                sdl.UpdateTexture((Texture*)fontBitmap, null, pixelPtr, fontImage.Width * 4);
            }
            sdl.SetTextureBlendMode((Texture*)fontBitmap, BlendMode.Blend);
        }
    }

    public void DrawLeftAligned(string text, int x, int y)
    {
        foreach(char c in text)
        {
            // get the glyph
            if(!glyphs.TryGetValue(c, out var g))
            {
                // skip unknown characters
                continue;
            }

            // compute where to crop from
            Rectangle<int> src = Rectangle.FromLTRB(g.X,g.Y,g.X +g.Width,g.Y +g.Height);

            // compute where to paste to
            Rectangle<int> dest = Rectangle.FromLTRB(x + g.XOffset, y + g.YOffset, x + g.XOffset + g.Width, y + g.YOffset + g.Height);

            // paste it
            unsafe {
                sdl.RenderCopy((Renderer*)renderer, (Texture*)fontBitmap, ref src, ref dest);
            }

            // advance
            x += g.XAdvance;
        }
    }

    public void DrawRightAligned(string text, int x, int y)
    {
        // reverse the text
        char[] cArr = text.ToCharArray();
        Array.Reverse(cArr);
        string rText = new string(cArr);

        foreach (char c in rText)
        {
            // get the glyph
            if (!glyphs.TryGetValue(c, out var g))
            {
                // skip unknown characters
                continue;
            }

            // compute where to crop from
            Rectangle<int> src = Rectangle.FromLTRB(g.X, g.Y, g.X + g.Width, g.Y + g.Height);

            // advance in reverse
            x -= g.XAdvance;

            // compute where to paste to
            Rectangle<int> dest = Rectangle.FromLTRB(x + g.XOffset, y + g.YOffset, x + g.XOffset + g.Width, y + g.YOffset + g.Height);

            // paste it
            unsafe
            {
                sdl.RenderCopy((Renderer*)renderer, (Texture*)fontBitmap, ref src, ref dest);
            }
        }
    }

    public void Quit()
    {
        if (fontBitmap != IntPtr.Zero)
        {
            unsafe
            {
                sdl.DestroyTexture((Texture*)fontBitmap);
            }
        }
    }
}

