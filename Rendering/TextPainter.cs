using Silk.NET.Maths;
using Silk.NET.SDL;
using SixLabors.Fonts;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Drawing.Processing;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;

namespace DungeonSnake.Rendering;

public sealed unsafe class TextPainter : IDisposable
{
    private readonly Sdl _sdl;
    private readonly Renderer* _renderer;
    private readonly Font _font;
    private readonly Dictionary<string, SdlTexture> _cache = [];

    public TextPainter(Sdl sdl, Renderer* renderer, string fontPath, float size)
    {
        _sdl = sdl;
        _renderer = renderer;

        var fonts = new FontCollection();
        var family = fonts.Add(fontPath);
        _font = family.CreateFont(size, FontStyle.Regular);
    }

    public void DrawCentered(string text, int centerX, int y)
    {
        var texture = GetTexture(text);
        var destination = new Rectangle<int>(centerX - texture.Width / 2, y, texture.Width, texture.Height);
        _sdl.RenderCopy(_renderer, texture.Texture, null, ref destination);
    }

    public void Dispose()
    {
        foreach (var texture in _cache.Values)
        {
            texture.Dispose();
        }
    }

    private SdlTexture GetTexture(string text)
    {
        // Score text repeats a lot, so cache each rendered string as a texture.
        if (_cache.TryGetValue(text, out var texture))
        {
            return texture;
        }

        var size = TextMeasurer.MeasureSize(text, new TextOptions(_font));
        var width = Math.Max(1, (int)Math.Ceiling(size.Width));
        var height = Math.Max(1, (int)Math.Ceiling(size.Height));
        using var image = new Image<Rgba32>(width, height);

        image.Mutate(context => context.DrawText(text, _font, SixLabors.ImageSharp.Color.FromRgb(246, 242, 223), new PointF(0, 0)));
        texture = new SdlTexture(_sdl, _renderer, image);
        _cache.Add(text, texture);
        return texture;
    }
}
