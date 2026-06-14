// AI-generated
using Silk.NET.Maths;
using Silk.NET.SDL;

namespace HarvestRush.Rendering;

/// <summary>SDL2 implementation of <see cref="IRenderer"/>. Wraps all unsafe interop in one place.</summary>
public sealed class SdlRenderer : IRenderer
{
    private readonly Sdl _sdl;
    private readonly IntPtr _renderer;
    private readonly AssetLoader _assets;

    public SdlRenderer(Sdl sdl, IntPtr renderer, AssetLoader assets)
    {
        _sdl = sdl;
        _renderer = renderer;
        _assets = assets;

        unsafe
        {
            _sdl.SetRenderDrawBlendMode((Renderer*)_renderer, BlendMode.Blend);
        }
    }

    public void Clear(Rgba color)
    {
        unsafe
        {
            var renderer = (Renderer*)_renderer;
            _sdl.SetRenderDrawColor(renderer, color.R, color.G, color.B, color.A);
            _sdl.RenderClear(renderer);
        }
    }

    public void Present()
    {
        unsafe
        {
            _sdl.RenderPresent((Renderer*)_renderer);
        }
    }

    public void FillRect(int x, int y, int w, int h, Rgba color)
    {
        unsafe
        {
            var renderer = (Renderer*)_renderer;
            _sdl.SetRenderDrawColor(renderer, color.R, color.G, color.B, color.A);
            var rect = new Rectangle<int>(x, y, w, h);
            _sdl.RenderFillRect(renderer, &rect);
        }
    }

    public void DrawRect(int x, int y, int w, int h, Rgba color, int thickness = 2)
    {
        FillRect(x, y, w, thickness, color);
        FillRect(x, y + h - thickness, w, thickness, color);
        FillRect(x, y, thickness, h, color);
        FillRect(x + w - thickness, y, thickness, h, color);
    }

    public bool TryDrawSprite(string name, int x, int y, int w, int h)
    {
        return TryDrawSprite(name, x, y, w, h, 255);
    }

    public bool TryDrawSprite(string name, int x, int y, int w, int h, byte alpha)
    {
        IntPtr texture = _assets.Get(name);
        if (texture == IntPtr.Zero)
        {
            return false;
        }

        unsafe
        {
            var tex = (Texture*)texture;
            _sdl.SetTextureAlphaMod(tex, alpha);
            var dst = new Rectangle<int>(x, y, w, h);
            _sdl.RenderCopy((Renderer*)_renderer, tex, (Rectangle<int>*)null, &dst);
        }

        return true;
    }

    public void DrawText(string text, int x, int y, int pixelSize, Rgba color)
    {
        int cursor = x;
        foreach (char c in text)
        {
            if (c != ' ')
            {
                string[]? glyph = BitmapFont.Get(c);
                if (glyph != null)
                {
                    for (int row = 0; row < BitmapFont.GlyphHeight; row++)
                    {
                        for (int col = 0; col < BitmapFont.GlyphWidth; col++)
                        {
                            if (glyph[row][col] == '#')
                            {
                                FillRect(cursor + col * pixelSize, y + row * pixelSize, pixelSize, pixelSize, color);
                            }
                        }
                    }
                }
            }

            cursor += BitmapFont.Advance * pixelSize;
        }
    }

    public int MeasureText(string text, int pixelSize)
    {
        return text.Length * BitmapFont.Advance * pixelSize;
    }
}
// end AI-generated
