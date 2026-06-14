using Silk.NET.Maths;
using Silk.NET.SDL;
using SdlException = TheAdventure.Game.Exceptions.SdlException;

namespace TheAdventure.Game.Rendering;

public sealed unsafe class Renderer : IDisposable
{
    private readonly Sdl _sdl;
    private readonly Window* _window;
    private readonly Silk.NET.SDL.Renderer* _renderer;
    private bool _disposed;

    public int Width { get; }
    public int Height { get; }

    public Renderer(Sdl sdl, string title, int width, int height)
    {
        _sdl = sdl;
        Width = width;
        Height = height;

        _window = sdl.CreateWindow(
            title,
            Sdl.WindowposCentered,
            Sdl.WindowposCentered,
            width,
            height,
            (uint)WindowFlags.Shown);

        if (_window is null)
        {
            throw new SdlException("CreateWindow", sdl.GetErrorS());
        }

        _renderer = sdl.CreateRenderer(_window, -1,
            (uint)(RendererFlags.Accelerated | RendererFlags.Presentvsync));

        if (_renderer is null)
        {
            sdl.DestroyWindow(_window);
            throw new SdlException("CreateRenderer", sdl.GetErrorS());
        }

        sdl.SetRenderDrawBlendMode(_renderer, BlendMode.Blend);
    }

    public void BeginFrame(RgbColor clearColor)
    {
        SetColor(clearColor);
        _sdl.RenderClear(_renderer);
    }

    public void EndFrame()
    {
        _sdl.RenderPresent(_renderer);
    }

    public void FillRect(int x, int y, int w, int h, RgbColor color)
    {
        SetColor(color);
        var rect = new Rectangle<int>(x, y, w, h);
        _sdl.RenderFillRect(_renderer, in rect);
    }

    public void DrawRectOutline(int x, int y, int w, int h, RgbColor color, int thickness = 1)
    {
        SetColor(color);
        for (int i = 0; i < thickness; i++)
        {
            var rect = new Rectangle<int>(x + i, y + i, w - 2 * i, h - 2 * i);
            _sdl.RenderDrawRect(_renderer, in rect);
        }
    }

    private void SetColor(RgbColor color)
    {
        _sdl.SetRenderDrawColor(_renderer, color.R, color.G, color.B, color.A);
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }
        _disposed = true;

        if (_renderer is not null)
        {
            _sdl.DestroyRenderer(_renderer);
        }
        if (_window is not null)
        {
            _sdl.DestroyWindow(_window);
        }
        GC.SuppressFinalize(this);
    }

    ~Renderer()
    {
        Dispose();
    }
}
