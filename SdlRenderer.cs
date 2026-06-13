using Silk.NET.SDL;

namespace TheAdventure;

// AI-generated
/// <summary>
/// Type-safe wrapper around the raw SDL renderer and window pointers.
/// Hides unsafe pointer casts behind ordinary method calls and implements
/// IDisposable so downstream code can track its lifetime correctly.
/// Note: this wrapper does NOT own the SDL renderer — it is destroyed by
/// the caller (Program.Main) after the game loop exits.
/// </summary>
public sealed class SdlRenderer : IDisposable
{
    private readonly Sdl _sdl;
    private readonly IntPtr _rendererPtr;
    private readonly IntPtr _windowPtr;
    private bool _disposed;

    public int Width  { get; }
    public int Height { get; }

    public SdlRenderer(Sdl sdl, IntPtr rendererPtr, IntPtr windowPtr, int width, int height)
    {
        _sdl         = sdl;
        _rendererPtr = rendererPtr;
        _windowPtr   = windowPtr;
        Width        = width;
        Height       = height;
    }

    public unsafe void SetDrawColor(byte r, byte g, byte b, byte a = 255)
    {
        ThrowIfDisposed();
        _sdl.SetRenderDrawColor((Renderer*)_rendererPtr, r, g, b, a);
    }

    public unsafe void Clear()
    {
        ThrowIfDisposed();
        _sdl.RenderClear((Renderer*)_rendererPtr);
    }

    /// <summary>
    /// Draws a filled rectangle using horizontal scanlines.
    /// This avoids depending on Silk.NET's SDL_Rect struct binding.
    /// </summary>
    public unsafe void FillRect(int x, int y, int w, int h)
    {
        ThrowIfDisposed();
        var r = (Renderer*)_rendererPtr;
        for (int row = 0; row < h; row++)
            _sdl.RenderDrawLine(r, x, y + row, x + w - 1, y + row);
    }

    /// <summary>Draws the four edges of a rectangle.</summary>
    public unsafe void DrawRect(int x, int y, int w, int h)
    {
        ThrowIfDisposed();
        var r = (Renderer*)_rendererPtr;
        _sdl.RenderDrawLine(r, x,         y,         x + w - 1, y        ); // top
        _sdl.RenderDrawLine(r, x,         y + h - 1, x + w - 1, y + h - 1); // bottom
        _sdl.RenderDrawLine(r, x,         y,         x,         y + h - 1); // left
        _sdl.RenderDrawLine(r, x + w - 1, y,         x + w - 1, y + h - 1); // right
    }

    public unsafe void DrawLine(int x1, int y1, int x2, int y2)
    {
        ThrowIfDisposed();
        _sdl.RenderDrawLine((Renderer*)_rendererPtr, x1, y1, x2, y2);
    }

    public unsafe void SetBlendMode(bool blend)
    {
        ThrowIfDisposed();
        _sdl.SetRenderDrawBlendMode((Renderer*)_rendererPtr,
            blend ? BlendMode.Blend : BlendMode.None);
    }

    public unsafe void Present()
    {
        ThrowIfDisposed();
        _sdl.RenderPresent((Renderer*)_rendererPtr);
    }

    public unsafe void SetWindowTitle(string title)
    {
        ThrowIfDisposed();
        _sdl.SetWindowTitle((Window*)_windowPtr, title);
    }

    private void ThrowIfDisposed() =>
        ObjectDisposedException.ThrowIf(_disposed, this);

    public void Dispose()
    {
        _disposed = true;
        GC.SuppressFinalize(this);
    }
}
// end AI-generated
