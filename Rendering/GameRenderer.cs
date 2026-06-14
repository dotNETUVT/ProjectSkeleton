using Silk.NET.Maths;
using Silk.NET.SDL;

namespace TheAdventure.Rendering;
//AI-generated
public sealed class GameRenderer : IRenderer, IDisposable
{
    private readonly Sdl _sdl;
    private readonly nint _renderer;
    private bool _disposed;

    public unsafe GameRenderer(Sdl sdl, nint window)
    {
        _sdl = sdl;

        var renderer = sdl.CreateRenderer((Window*)window, -1,
            (uint)(RendererFlags.Accelerated | RendererFlags.Presentvsync));
        if (renderer == null)
        {
            throw sdl.GetErrorAsException() ?? (Exception)new InvalidOperationException("failed to create SDL renderer.");
        }

        _renderer = (nint)renderer;
    }

    public void Clear(Rgba color)
    {
        SetColor(color);
        unsafe { _sdl.RenderClear((Renderer*)_renderer); }
    }

    public void FillRect(int x, int y, int width, int height, Rgba color)
    {
        SetColor(color);
        var rect = new Rectangle<int>(x, y, width, height);
        unsafe { _sdl.RenderFillRect((Renderer*)_renderer, &rect); }
    }

    public void Present()
    {
        unsafe { _sdl.RenderPresent((Renderer*)_renderer); }
    }

    private void SetColor(Rgba color)
    {
        unsafe { _sdl.SetRenderDrawColor((Renderer*)_renderer, color.R, color.G, color.B, color.A); }
    }

    public void Dispose()
    {
        if (_disposed) return;
        unsafe { _sdl.DestroyRenderer((Renderer*)_renderer); }
        _disposed = true;
    }
}
//end AI-generated