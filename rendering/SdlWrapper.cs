// AI generated

using Silk.NET.SDL;
using Silk.NET.Maths;

namespace TheAdventure;

/// Wraps SDL initialization and the main window/renderer lifecycle.
/// Implements IDisposable so unmanaged resources are always cleaned up.
public sealed unsafe class SdlWrapper : IDisposable
{
    private readonly Sdl _sdl;
    private Window* _window;
    private Renderer* _renderer;
    private bool _disposed;

    public Sdl Sdl => _sdl;
    public Renderer* Renderer => _renderer;
    public int WindowWidth { get; }
    public int WindowHeight { get; }

    public SdlWrapper(string title, int width, int height)
    {
        WindowWidth = width;
        WindowHeight = height;

        _sdl = Sdl.GetApi();
        if (_sdl.Init(Sdl.InitVideo) != 0)
            throw new InvalidOperationException($"SDL init failed: {_sdl.GetErrorS()}");

        _window = _sdl.CreateWindow(
            title,
            (int)Sdl.WindowposCentered,
            (int)Sdl.WindowposCentered,
            width, height,
            (uint)WindowFlags.Shown);

        if (_window == null)
            throw new InvalidOperationException($"SDL window creation failed: {_sdl.GetErrorS()}");

        _renderer = _sdl.CreateRenderer(_window, -1, (uint)RendererFlags.Accelerated);

        if (_renderer == null)
            throw new InvalidOperationException($"SDL renderer creation failed: {_sdl.GetErrorS()}");
    }

    // Clears the screen with the given colour.
    public void Clear(byte r, byte g, byte b)
    {
        _sdl.SetRenderDrawColor(_renderer, r, g, b, 255);
        _sdl.RenderClear(_renderer);
    }

    // Presents the rendered frame to the screen.
    public void Present() => _sdl.RenderPresent(_renderer);

    // Draws a filled rectangle.
    public void FillRect(int x, int y, int w, int h, byte r, byte g, byte b, byte a = 255)
    {
        _sdl.SetRenderDrawColor(_renderer, r, g, b, a);
        Rectangle<int> rect = new(x, y, w, h);
        _sdl.RenderFillRect(_renderer, in rect);
    }

    // Draws a rectangle outline.
    public void DrawRect(int x, int y, int w, int h, byte r, byte g, byte b, byte a = 255)
    {
        _sdl.SetRenderDrawColor(_renderer, r, g, b, a);
        Rectangle<int> rect = new(x, y, w, h);
        _sdl.RenderDrawRect(_renderer, in rect);
    }

    // Polls all pending SDL events. Returns false if the user closed the window.
    public bool PollEvents(out Event sdlEvent)
    {
    sdlEvent = default;
    int result = _sdl.PollEvent(ref sdlEvent);
    return result == 1;
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;

        if (_renderer != null)
        {
            _sdl.DestroyRenderer(_renderer);
            _renderer = null;
        }

        if (_window != null)
        {
            _sdl.DestroyWindow(_window);
            _window = null;
        }

        _sdl.Quit();
        _sdl.Dispose();
    }
}

// end AI generated