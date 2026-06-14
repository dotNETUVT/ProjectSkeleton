// AI-generated
using System;
using System.Collections.Generic;
using Silk.NET.SDL;
using SixLabors.Fonts;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Drawing.Processing;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;

namespace Blackjack.Rendering;

public class TextRenderer : IDisposable
{
    private readonly Sdl _sdl;
    private readonly IntPtr _renderer;
    private readonly FontCollection _fontCollection = new();
    private FontFamily _fontFamily;
    private readonly Dictionary<string, IntPtr> _textCache = new();

    public TextRenderer(Sdl sdl, IntPtr renderer, string fontPath)
    {
        _sdl = sdl;
        _renderer = renderer;
        _fontFamily = _fontCollection.Add(fontPath);
    }

    public IntPtr GetTextTexture(string text, float fontSize, SixLabors.ImageSharp.Color color)
    {
        string key = $"{text}_{fontSize}_{color.ToHex()}";
        if (_textCache.TryGetValue(key, out IntPtr cachedTexture))
        {
            return cachedTexture;
        }

        var font = _fontFamily.CreateFont(fontSize, FontStyle.Regular);
        var textOptions = new TextOptions(font);
        var rect = TextMeasurer.MeasureBounds(text, textOptions);
        int width = (int)Math.Ceiling(rect.X + rect.Width) + 2;
        int height = (int)Math.Ceiling(rect.Y + rect.Height) + 2;

        if (width <= 0 || height <= 0) return IntPtr.Zero;

        using var image = new Image<Rgba32>(width, height);
        image.Mutate(x => x.DrawText(text, font, color, new PointF(0, 0)));

        IntPtr texture = CreateTextureFromImage(image);
        _textCache[key] = texture;
        return texture;
    }

    private unsafe IntPtr CreateTextureFromImage(Image<Rgba32> image)
    {
        uint format = Sdl.PixelformatAbgr8888;
        IntPtr texture = (IntPtr)_sdl.CreateTexture(
            (Renderer*)_renderer, 
            format, 
            (int)TextureAccess.Static, 
            image.Width, 
            image.Height);

        if (texture == IntPtr.Zero) return IntPtr.Zero;

        if (!image.DangerousTryGetSinglePixelMemory(out Memory<Rgba32> memory))
        {
            var span = new Rgba32[image.Width * image.Height];
            image.CopyPixelDataTo(span);
            fixed (void* ptr = span)
            {
                _sdl.UpdateTexture((Texture*)texture, null, ptr, image.Width * 4);
            }
        }
        else
        {
            using var pin = memory.Pin();
            _sdl.UpdateTexture((Texture*)texture, null, pin.Pointer, image.Width * 4);
        }

        _sdl.SetTextureBlendMode((Texture*)texture, BlendMode.Blend);

        return texture;
    }

    public unsafe void Dispose()
    {
        foreach (var texture in _textCache.Values)
        {
            _sdl.DestroyTexture((Texture*)texture);
        }
        _textCache.Clear();
    }
}
// end AI-generated

