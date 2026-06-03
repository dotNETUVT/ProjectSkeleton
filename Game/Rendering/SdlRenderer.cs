using System.Runtime.InteropServices;
using Silk.NET.Maths;
using Silk.NET.SDL;

namespace TheAdventure.Game.Rendering;

/// <summary>Wraps SDL renderer — draws rectangles and textures loaded from BMP files. Implements IDisposable.</summary>
public sealed unsafe class SdlRenderer : IDisposable
{
    // AI-assisted: SDL_RWFromFile is not exposed by Silk.NET 2.23, so we P/Invoke it directly.
    // The DllImport attribute, calling convention, and byte* marshalling were written with AI help.
    [DllImport("SDL2", EntryPoint = "SDL_RWFromFile", CallingConvention = CallingConvention.Cdecl)]
    private static extern RWops* RWFromFile(byte* file, byte* mode);

    private readonly Sdl _sdl;
    private readonly Renderer* _renderer;
    private bool _disposed;

    private readonly Dictionary<string, nint> _textures = new();

    public SdlRenderer(Sdl sdl, Renderer* renderer)
    {
        _sdl      = sdl;
        _renderer = renderer;
    }

    public void LoadTextureBmp(string name, string path, bool colorKey = false)
    {
        if (!File.Exists(path)) return;
        try
        {
            var fileBytes = System.Text.Encoding.UTF8.GetBytes(path + '\0');
            var modeBytes = System.Text.Encoding.UTF8.GetBytes("rb\0");
            fixed (byte* fp = fileBytes, mp = modeBytes)
            {
                var rw      = RWFromFile(fp, mp);
                if (rw == null) return;
                var surface = _sdl.LoadBMPRW(rw, 1);
                if (surface == null) return;

                if (colorKey)
                {
                    // Map black (0,0,0) as transparent
                    uint key = _sdl.MapRGB(surface->Format, 0, 0, 0);
                    _sdl.SetColorKey(surface, 1, key);
                }

                var tex = _sdl.CreateTextureFromSurface(_renderer, surface);
                _sdl.FreeSurface(surface);
                if (tex != null)
                    _textures[name] = (nint)tex;
            }
        }
        catch { }
    }

    public void Clear(byte r, byte g, byte b)
    {
        _sdl.SetRenderDrawColor(_renderer, r, g, b, 255);
        _sdl.RenderClear(_renderer);
    }

    public void Present() => _sdl.RenderPresent(_renderer);

    public void FillRect(int x, int y, int w, int h, byte r, byte g, byte b, byte a = 255)
    {
        _sdl.SetRenderDrawColor(_renderer, r, g, b, a);
        var rect = new Rectangle<int>(x, y, w, h);
        _sdl.RenderFillRect(_renderer, in rect);
    }

    public void DrawTexture(string name, int x, int y, int w, int h,
        int srcX = 0, int srcY = 0, int srcW = 0, int srcH = 0)
    {
        if (!_textures.TryGetValue(name, out var texPtr)) return;
        var tex  = (Texture*)texPtr;
        var dest = new Rectangle<int>(x, y, w, h);

        if (srcW > 0 && srcH > 0)
        {
            var src = new Rectangle<int>(srcX, srcY, srcW, srcH);
            _sdl.RenderCopy(_renderer, tex, in src, in dest);
        }
        else
        {
            _sdl.RenderCopy(_renderer, tex, (Rectangle<int>*)null, in dest);
        }
    }

    public bool HasTexture(string name) => _textures.ContainsKey(name);

    /// <summary>Draws a string using the loaded bitmap font atlas.</summary>
    // AI-assisted: the character atlas indexing math (ASCII offset → row/col → srcX/srcY)
    // was written with gpts help. The formula is straightforward but easy to get wrong.
    public void DrawText(string text, int x, int y, byte r, byte g, byte b, float scale = 1f)
    {
        if (!_textures.ContainsKey("font")) return;
        const int charW = 16, charH = 24, cols = 16;
        int sw = (int)(charW * scale);
        int sh = (int)(charH * scale);
        int cx = x;
        foreach (char c in text)
        {
            int idx = c - 32;
            if (idx < 0 || idx >= 95) { cx += sw; continue; }
            int srcX = (idx % cols) * charW;
            int srcY = (idx / cols) * charH;
            DrawTexture("font", cx, y, sw, sh, srcX, srcY, charW, charH);
            cx += sw;
        }
    }

    public int MeasureText(string text, float scale = 1f) =>
        (int)(text.Length * 16 * scale);

    public void Dispose()
    {
        if (_disposed) return;
        foreach (var (_, ptr) in _textures)
            _sdl.DestroyTexture((Texture*)ptr);
        _textures.Clear();
        _disposed = true;
    }
}
